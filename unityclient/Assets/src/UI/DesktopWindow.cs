#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

namespace ProjectX.UI
{
    // Per-pixel-alpha views of the Unity desktop stage. Never subclass the Unity player or the shell.
    internal sealed class DesktopWindow : IDisposable
    {
        const string User = "user32.dll", Gdi = "gdi32.dll";
        const int ExStyle = -20, Transparent = 0x20, NoActivate = 0x08000000;
        const int LayeredTool = 0x80000 | 0x80 | NoActivate;
        const uint TrayMessage = 0x8001, MouseDown = 0x201, MouseUp = 0x202;
        const uint RightDown = 0x204, RightUp = 0x205, RightDouble = 0x206, ContextMenu = 0x7b, MouseMove = 0x200, Hotkey = 0x312;
        const int HideId = 0x5051, ReturnId = 0x5052, BattleId = 0x5054;
        static readonly IntPtr Top = new IntPtr(-1), Normal = new IntPtr(-2);
        static readonly Dictionary<IntPtr,DesktopWindow> Windows = new Dictionary<IntPtr,DesktopWindow>();
        static readonly WndProc Callback = Dispatch;
        static readonly string ClassName = "ProjectX.Island." + GetCurrentProcessId();
        static ushort atom;
        static uint taskbarCreated;
        delegate IntPtr WndProc(IntPtr hwnd, uint msg, IntPtr w, IntPtr l);
        [StructLayout(LayoutKind.Sequential)] struct Point { public int x,y; public Point(int x,int y){this.x=x;this.y=y;} }
        [StructLayout(LayoutKind.Sequential)] struct Box { public int left,top,right,bottom; }
        [StructLayout(LayoutKind.Sequential)] struct ScreenInfo { public int size; public Box monitor,work; public uint flags; }
        [StructLayout(LayoutKind.Sequential)] struct Blend { public byte op,flags,opacity,format; }
        [StructLayout(LayoutKind.Sequential)] struct BitmapInfo {
            public int size,width,height;
            public ushort planes,bits;
            public int compression,length,xPixels,yPixels,used,important;
        }
        [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)] struct Class {
            public uint style;
            public WndProc proc;
            public int classExtra,windowExtra;
            public IntPtr instance,icon,cursor,background;
            public string menu,name;
        }
        [StructLayout(LayoutKind.Sequential)] struct Message {
            public IntPtr hwnd;
            public uint msg;
            public IntPtr w,l;
            public uint time;
            public Point pt;
            public uint extra;
        }
        [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)] struct Tray {
            public int size;
            public IntPtr hwnd;
            public uint id,flags,message;
            public IntPtr icon;
            [MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)] public string tip;
            public uint state,mask;
            [MarshalAs(UnmanagedType.ByValTStr,SizeConst=256)] public string info;
            public uint version;
            [MarshalAs(UnmanagedType.ByValTStr,SizeConst=64)] public string title;
            public uint infoFlags;
            public Guid guid;
            public IntPtr balloon;
        }
        [DllImport("kernel32.dll")] static extern uint GetCurrentProcessId();
        [DllImport("kernel32.dll", CharSet=CharSet.Unicode)] static extern IntPtr GetModuleHandle(string module);
        [DllImport(User, CharSet=CharSet.Unicode,SetLastError=true)] static extern ushort RegisterClass(ref Class c);
        [DllImport(User, CharSet=CharSet.Unicode)] static extern bool UnregisterClass(string name,IntPtr instance);
        [DllImport(User, CharSet=CharSet.Unicode,SetLastError=true)] static extern IntPtr CreateWindowEx(int ex,string cls,string title,uint style,int x,int y,int w,int h,IntPtr parent,IntPtr menu,IntPtr instance,IntPtr data);
        [DllImport(User, CharSet=CharSet.Unicode)] static extern IntPtr DefWindowProc(IntPtr hwnd,uint m,IntPtr w,IntPtr l);
        [DllImport(User)] static extern bool DestroyWindow(IntPtr hwnd);
        [DllImport(User)] static extern bool ShowWindow(IntPtr hwnd,int command);
        [DllImport(User)] static extern bool SetWindowPos(IntPtr hwnd,IntPtr after,int x,int y,int w,int h,int flags);
        [DllImport(User)] static extern int SetWindowLong(IntPtr hwnd,int index,int value);
        [DllImport(User)] static extern bool SetForegroundWindow(IntPtr hwnd);
        [DllImport(User)] static extern IntPtr GetForegroundWindow();
        [DllImport(User)] static extern uint GetWindowThreadProcessId(IntPtr hwnd,out uint id);
        [DllImport(User)] static extern bool IsWindowVisible(IntPtr hwnd);
        [DllImport(User)] static extern bool IsIconic(IntPtr hwnd);
        [DllImport(User,CharSet=CharSet.Unicode)] static extern IntPtr FindWindowEx(IntPtr parent,IntPtr after,string cls,string title);
        [DllImport(User,CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr hwnd,StringBuilder name,int length);
        [DllImport(User)] static extern bool GetWindowRect(IntPtr hwnd,out Box box);
        [DllImport(User)] static extern IntPtr MonitorFromPoint(Point point,int flags);
        [DllImport(User)] static extern IntPtr MonitorFromWindow(IntPtr hwnd,int flags);
        [DllImport(User,CharSet=CharSet.Unicode)] static extern bool GetMonitorInfo(IntPtr monitor,ref ScreenInfo info);
        [DllImport(User)] static extern bool GetCursorPos(out Point pt);
        [DllImport(User)] static extern IntPtr SetCapture(IntPtr hwnd);
        [DllImport(User)] static extern bool ReleaseCapture();
        [DllImport(User,CharSet=CharSet.Unicode)] static extern IntPtr LoadCursor(IntPtr instance,IntPtr cursor);
        [DllImport(User,CharSet=CharSet.Unicode)] static extern IntPtr LoadIcon(IntPtr instance,IntPtr icon);
        [DllImport(User,CharSet=CharSet.Unicode)] static extern bool PeekMessage(out Message m,IntPtr hwnd,uint min,uint max,uint remove);
        [DllImport(User,CharSet=CharSet.Unicode)] static extern IntPtr DispatchMessage(ref Message msg);
        [DllImport(User,SetLastError=true)] static extern bool UpdateLayeredWindow(IntPtr hwnd,IntPtr target,ref Point location,ref Point size,IntPtr src,ref Point origin,uint key,ref Blend blend,uint flags);
        [DllImport(Gdi)] static extern IntPtr CreateCompatibleDC(IntPtr dc);
        [DllImport(Gdi)] static extern IntPtr CreateDIBSection(IntPtr dc,ref BitmapInfo bi,uint usage,out IntPtr bits,IntPtr section,uint offset);
        [DllImport(Gdi)] static extern IntPtr SelectObject(IntPtr dc,IntPtr obj);
        [DllImport(Gdi)] static extern bool DeleteObject(IntPtr obj);
        [DllImport(Gdi)] static extern bool DeleteDC(IntPtr dc);
        [DllImport(User)] static extern bool RegisterHotKey(IntPtr hwnd,int id,uint mod,uint vk);
        [DllImport(User)] static extern bool UnregisterHotKey(IntPtr hwnd,int id);
        [DllImport(User)] static extern short GetAsyncKeyState(int key);
        [DllImport(User,CharSet=CharSet.Unicode)] static extern uint RegisterWindowMessage(string name);
        [DllImport(User)] static extern bool SetWindowDisplayAffinity(IntPtr hwnd,uint affinity);
        [DllImport("shell32.dll",CharSet=CharSet.Unicode)] static extern bool Shell_NotifyIcon(uint action,ref Tray data);

        [DllImport(User,EntryPoint="GetClassLongPtrW")] static extern IntPtr GetClassLongPtr(IntPtr h,int index);
        [DllImport(User)] static extern bool GetClientRect(IntPtr hwnd, out Box rect);
        [DllImport(User)] static extern bool ClientToScreen(IntPtr hwnd, ref Point pt);
        [DllImport(User)] static extern int GetWindowRgn(IntPtr hwnd, IntPtr region);
        [DllImport(User)] static extern int SetWindowRgn(IntPtr hwnd, IntPtr region, bool redraw);
        [DllImport(Gdi)] static extern IntPtr CreateRectRgn(int left, int top, int right, int bottom);
        [DllImport(Gdi)] static extern IntPtr CreatePolygonRgn([In] Point[] points, int count, int mode);

#if UNITY_EDITOR_WIN
        // Only the project's undocked GameView popup, never the editor's main window.
        public static IntPtr FindPagePopup(Rect bounds, float dpi)
        {
            IntPtr result = IntPtr.Zero, h = IntPtr.Zero;
            while ((h = FindWindowEx(IntPtr.Zero, h, "UnityPopupWndClass", null)) != IntPtr.Zero)
            {
                GetWindowThreadProcessId(h, out uint pid);
                if (pid != GetCurrentProcessId() || !IsWindowVisible(h) || !GetWindowRect(h, out Box b)) continue;
                if (Math.Abs(b.left - bounds.xMin * dpi) > 2 || Math.Abs(b.top - bounds.yMin * dpi) > 2 ||
                    Math.Abs(b.right - bounds.xMax * dpi) > 2 || Math.Abs(b.bottom - bounds.yMax * dpi) > 2) continue;
                if (result != IntPtr.Zero) return IntPtr.Zero;
                result = h;
            }
            return result;
        }
#endif

        // Use the native window region rather than a colour key: black pixels within
        // the artwork stay opaque, and the exposed desktop receives pointer input.
        internal sealed class PageClip : IDisposable
        {
            IntPtr handle, original;
            int width, height, left, top;
            public bool Applied => handle != IntPtr.Zero;

            public void Fit(IntPtr target, DesktopWindowOutline outline)
            {
                if (!outline || outline.Vertices == null || outline.Vertices.Length < 3) return;
                if (Applied) target = handle;
                if (target == IntPtr.Zero || IsIconic(target)) return;
                GetWindowThreadProcessId(target, out uint pid);
                var origin = new Point();
                if (pid != GetCurrentProcessId() || !GetWindowRect(target, out Box b) ||
                    !GetClientRect(target, out Box client) || !ClientToScreen(target, ref origin)) return;
                int x = origin.x - b.left, y = origin.y - b.top;
                int w = client.right, h = client.bottom;
                if (w <= 0 || h <= 0 || (Applied && width == w && height == h && left == x && top == y)) return;
                var size = outline.Size;
                if (size.x <= 0 || size.y <= 0) return;
                float scale = Mathf.Min(w / size.x, h / size.y);
                float dx = x + (w - size.x * scale) * .5f;
                float dy = y + (h - size.y * scale) * .5f;
                var points = new Point[outline.Vertices.Length];
                for (int i = 0; i < points.Length; i++)
                {
                    var v = outline.Vertices[i];
                    points[i] = new Point(Mathf.RoundToInt(dx + v.x * scale), Mathf.RoundToInt(dy + v.y * scale));
                }
                var region = CreatePolygonRgn(points, points.Length, 2);
                if (region == IntPtr.Zero) return;
                if (!Applied)
                {
                    original = CreateRectRgn(0, 0, 0, 0);
                    if (original == IntPtr.Zero) { DeleteObject(region); return; }
                    if (GetWindowRgn(target, original) == 0)
                    {
                        DeleteObject(original);
                        original = IntPtr.Zero;
                    }
                }
                // Successful SetWindowRgn transfers ownership to Windows.
                if (SetWindowRgn(target, region, true) == 0)
                {
                    DeleteObject(region);
                    if (!Applied) Dispose();
                    return;
                }
                handle = target;
                width = w; height = h; left = x; top = y;
            }

            public void Dispose()
            {
                if (Applied)
                {
                    GetWindowThreadProcessId(handle, out uint pid);
                    if (pid == GetCurrentProcessId() && SetWindowRgn(handle, original, true) != 0)
                        original = IntPtr.Zero;
                }
                if (original != IntPtr.Zero) DeleteObject(original);
                handle = original = IntPtr.Zero;
            }
        }

        // Keep the Unity product ID stable so Steam updates keep the same saves and PlayerPrefs.
        [DllImport(User, CharSet = CharSet.Unicode, SetLastError = true)]
        static extern bool SetWindowText(IntPtr hwnd, string title);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void SetPlayerTitle()
        {
            if (Application.isEditor || Application.isBatchMode) return;
            IntPtr window = FindPlayerWindow();
            if (window == IntPtr.Zero || !SetWindowText(window, "封神！我收圣人为徒"))
                Debug.LogWarning("无法设置游戏窗口标题。");
        }

        public static IntPtr Player()
        {
            if(Application.isEditor) return IntPtr.Zero;
            IntPtr window = FindPlayerWindow();
            if (window == IntPtr.Zero) throw new InvalidOperationException("没有找到本游戏窗口");
            return window;
        }

        static IntPtr FindPlayerWindow()
        {
            IntPtr h=IntPtr.Zero;
            while((h=FindWindowEx(IntPtr.Zero,h,"UnityWndClass",null))!=IntPtr.Zero)
            {
                GetWindowThreadProcessId(h,out uint id);
                if(id==GetCurrentProcessId() && IsWindowVisible(h)) return h;
            }
            return IntPtr.Zero;
        }

        public static void SetPlayerVisible(IntPtr target,bool visible)
        {
            if(target==IntPtr.Zero) return;
            GetWindowThreadProcessId(target,out uint id);
            if(id!=GetCurrentProcessId()) return;
            ShowWindow(target,visible?5:0);
            if(visible) SetForegroundWindow(target);
        }

        public enum Command { None, TrayClick, Restore, Hide, ToggleBattle, Click, DoubleClick, ZoomIn, ZoomOut }
        readonly Queue<Command> pending = new Queue<Command>();
        readonly string key;
        public enum View { Realm, World, QuickPanel, Terrain }
        readonly View view;
        bool right => view==View.Realm;
        bool panel => view==View.QuickPanel;
        bool battle => view==View.World;
        RectInt work;
        int lift;
        readonly Queue<Point> taps=new Queue<Point>();
        IntPtr hwnd,dc,bitmap,original,bits;
        int width,height,x,y;
        int[] pixels;
        Point down,initial;
        // Keep the saved role anchor independent of the temporary menu bounds.
        Point collapsed;
        bool expanded;
        bool pressed,dragged,shown,hasTray,moveSaved;
        Tray tray;
        public bool HideShortcut {get;private set;}
        public bool RestoreShortcut {get;private set;}
        public bool BattleShortcut {get;private set;}
        public bool HasTray => hasTray;
        public bool Recovery => hasTray || RestoreShortcut;
        public bool Shown => shown;
        public int X=>x;
        public int Y=>y;
        public int Width=>width;
        public int Height=>height;
        public IntPtr Handle=>hwnd;

        public DesktopWindow(View view,IntPtr player)
        {
            this.view=view;
            key=DesktopSession.Prefix+view;
            var module=GetModuleHandle(null);
            if(atom==0)
            {
                var c=new Class{style=8,proc=Callback,instance=module,name=ClassName,cursor=LoadCursor(IntPtr.Zero,(IntPtr)32512)};
                atom=RegisterClass(ref c);
                if(atom==0) throw new Win32Exception(Marshal.GetLastWin32Error());
                taskbarCreated=RegisterWindowMessage("TaskbarCreated");
            }
            hwnd=CreateWindowEx(LayeredTool,ClassName,key,0x80000000,0,0,1,1,IntPtr.Zero,IntPtr.Zero,module,IntPtr.Zero);
            if(hwnd==IntPtr.Zero)throw new Win32Exception(Marshal.GetLastWin32Error());
            Windows.Add(hwnd,this);
            try
            {
                var screen=Info(MonitorFromWindow(player,2)).work;
                x=PlayerPrefs.GetInt(key+".x",right?screen.right-12:screen.left+12);
                y=PlayerPrefs.GetInt(key+".y",screen.bottom-12);
                moveSaved=PlayerPrefs.HasKey(key+".x");
                if(right)
                {
                    HideShortcut=RegisterHotKey(hwnd,HideId,0x4003,0x78);
                    RestoreShortcut=RegisterHotKey(hwnd,ReturnId,0x4003,0x79);
                    BattleShortcut=RegisterHotKey(hwnd,BattleId,0x4003,0x77);
                    tray=new Tray{size=Marshal.SizeOf<Tray>(),hwnd=hwnd,id=1,flags=7,message=TrayMessage,
                        icon=player==IntPtr.Zero?IntPtr.Zero:GetClassLongPtr(player,-14),tip="桌面仙境  ·  左键返回游戏，穿透时左键打开桌面设置"};
                    if(tray.icon==IntPtr.Zero)tray.icon=LoadIcon(IntPtr.Zero,(IntPtr)32512);
                    hasTray=Shell_NotifyIcon(0,ref tray);
                    if(!Recovery) throw new InvalidOperationException("系统托盘和返回快捷键均不可用");
                }
            }
            catch {Dispose();throw;}
        }

        static ScreenInfo Info(IntPtr monitor)
        {
            var info=new ScreenInfo{size=Marshal.SizeOf<ScreenInfo>()};
            if(!GetMonitorInfo(monitor,ref info)) throw new InvalidOperationException("无法读取显示区域");
            return info;
        }

        public void ResetPosition()
        {
            GetCursorPos(out Point pointer);
            var area=Info(MonitorFromPoint(pointer,2)).work;
            x=right?area.right-width-12:area.left+12;
            y=area.bottom-height-12;
            ClampPosition();
            SavePosition();
        }

        public RectInt WorkArea()
        {
            var area=Info(MonitorFromPoint(new Point(x+width/2,y+height/2),2)).work;
            return new RectInt(area.left,area.top,area.right-area.left,area.bottom-area.top);
        }

        public void Dock(RectInt area,int inset)
        {
            work=area;
            lift=inset;
            if(view==View.Terrain)x=work.xMin;
            else x=SlideX(x,work,width);
            y=work.yMax-height-lift;
        }

        internal static int SlideX(int desired,RectInt area,int span) =>
            Math.Max(area.xMin,Math.Min(desired,area.xMax-span));

        public void Behind(DesktopWindow actors) =>
            SetWindowPos(hwnd,actors.Handle,0,0,0,0,0x13);

        void ClampPosition()
        {
            if(battle || view==View.Terrain){Dock(WorkArea(),lift);return;}
            var area=Info(MonitorFromPoint(new Point(x+width/2,y+height/2),2)).work;
            x=Math.Max(area.left,Math.Min(x,area.right-width));
            y=Math.Max(area.top,Math.Min(y,area.bottom-height));
        }

        void SavePosition()
        {
            PlayerPrefs.SetInt(key+".x",expanded?collapsed.x:x);
            PlayerPrefs.SetInt(key+".y",expanded?collapsed.y:y);
            moveSaved=true;
        }

        public bool CoveredByFullscreen()
        {
            var fg=GetForegroundWindow();
            if(fg==IntPtr.Zero || Windows.ContainsKey(fg) || IsIconic(fg) || !GetWindowRect(fg,out Box r)) return false;
            GetWindowThreadProcessId(fg,out uint owner);
            if(owner==GetCurrentProcessId()) return false;
            var monitor=MonitorFromWindow(fg,2);
            if(monitor!=MonitorFromPoint(new Point(x+width/2,y+height/2),2))return false;
            var m=Info(monitor).monitor;
            if(r.left>m.left||r.top>m.top||r.right<m.right||r.bottom<m.bottom)return false;
            var s=new StringBuilder(128);
            GetClassName(fg,s,s.Capacity);
            string cls=s.ToString();
            return cls!="Progman" && cls!="WorkerW" && cls!="Shell_TrayWnd";
        }

        public bool Configure(bool locked,bool pin,bool privacy)
        {
            SetWindowLong(hwnd,ExStyle,LayeredTool|(locked?Transparent:0));
            SetWindowPos(hwnd,pin?Top:Normal,0,0,0,0,0x33);
            return SetWindowDisplayAffinity(hwnd,privacy?0x11u:0u);
        }

        public void Visible(bool value)
        {
            if(shown==value) return;
            ShowWindow(hwnd,value?8:0);
            shown=value;
        }

        public void Present(Texture2D frame,byte alpha,bool withEntries=false)
        {
            if(frame.width!=width || frame.height!=height)
            {
                ReleaseBitmap();
                if(battle)
                {
                    if(width>0)x+=(width-frame.width)/2;
                    else if(!moveSaved)x=work.xMin+(work.width-frame.width)/2;
                }
                else if(right && withEntries!=expanded)
                {
                    if(withEntries)
                    {
                        collapsed=new Point(x,y);
                        x+=(width-frame.width)/2;
                        y+=height-frame.height;
                    }
                    else {x=collapsed.x;y=collapsed.y;}
                    expanded=withEntries;
                }
                else if(!panel && view!=View.Terrain)
                {
                    if(right && (width>0 || !moveSaved)) x+=width-frame.width;
                    if(height>0 || !moveSaved) y+=height-frame.height;
                }
                width=frame.width; height=frame.height;
                if(battle || view==View.Terrain)Dock(work,lift);
                else ClampPosition();
                dc=CreateCompatibleDC(IntPtr.Zero);
                var bi=new BitmapInfo{size=40,width=width,height=height,planes=1,bits=32};
                bitmap=CreateDIBSection(dc,ref bi,0,out bits,IntPtr.Zero,0);
                if(dc==IntPtr.Zero || bitmap==IntPtr.Zero || bits==IntPtr.Zero) throw new InvalidOperationException("创建桌面画布失败");
                original=SelectObject(dc,bitmap);
                pixels=new int[width*height];
            }
            // Unity and our positive-height DIB both store bottom row first.
            var raw=frame.GetRawTextureData<Color32>();
            for(int i=0;i<pixels.Length;i++)
            {
                var p=raw[i];
                int a=p.a;
                pixels[i]=a<10 ? 0 : (a<<24)|(Math.Min(a,p.r)<<16)|(Math.Min(a,p.g)<<8)|Math.Min(a,p.b);
            }
            Marshal.Copy(pixels,0,bits,pixels.Length);
            var at=new Point(x,y);var size=new Point(width,height);var zero=new Point();
            var blend=new Blend{opacity=alpha,format=1};
            if(!UpdateLayeredWindow(hwnd,IntPtr.Zero,ref at,ref size,dc,ref zero,0,ref blend,2))
                throw new Win32Exception(Marshal.GetLastWin32Error());
        }

        public void ClearInput()
        {
            pending.Clear();
            taps.Clear();
        }

        public Command Poll()
        {
            for(int i=0;i<64 && PeekMessage(out var msg,hwnd,0,0,1);i++)
            {
                if(msg.msg==0x12) { PostQuitMessage((int)msg.w); break; }
                DispatchMessage(ref msg);
            }
            return pending.Count==0?Command.None:pending.Dequeue();
        }
        [DllImport(User)] static extern void PostQuitMessage(int code);

        // The panel is a non-activating projection like the role. It never takes keyboard focus.
        public void PlaceByPointer(int w,int h)
        {
            GetCursorPos(out var pt);
            var area=Info(MonitorFromPoint(pt,2)).work;
            x=pt.x+12+w<=area.right?pt.x+12:pt.x-w-12;
            y=pt.y-h-8>=area.top?pt.y-h-8:pt.y+8;
            x=Math.Max(area.left,Math.Min(x,area.right-w));
            y=Math.Max(area.top,Math.Min(y,area.bottom-h));
            ClearInput();
        }

        public Vector2 Pointer(out bool clickedOutside)
        {
            GetCursorPos(out var pt);
            int dx=pt.x-x,dy=pt.y-y;
            clickedOutside=(dx<0 || dy<0 || dx>=width || dy>=height) && (GetAsyncKeyState(1)&0x8000)!=0;
            return new Vector2(dx,height-1-dy);
        }

        public Vector2 TakeTap()
        {
            var pt=taps.Dequeue();
            return new Vector2(pt.x,height-1-pt.y);
        }

        [AOT.MonoPInvokeCallback(typeof(WndProc))]
        static IntPtr Dispatch(IntPtr h,uint msg,IntPtr w,IntPtr l)
        {
            if(!Windows.TryGetValue(h,out var self)) return DefWindowProc(h,msg,w,l);
            try {return self.Receive(msg,w,l);}
            catch {self.pending.Enqueue(Command.Restore);return IntPtr.Zero;}
        }

        // Signed client coordinates belong to the message, even if the cursor has moved since.
        Point ScreenPoint(IntPtr value) => new Point(x+(short)(long)value,y+(short)((long)value>>16));

        IntPtr Receive(uint msg,IntPtr w,IntPtr l)
        {
            if(msg==TrayMessage)
            {
                if((int)l==MouseUp)pending.Enqueue(Command.TrayClick);
            }
            else if(msg==taskbarCreated && taskbarCreated!=0 && right) hasTray=Shell_NotifyIcon(0,ref tray);
            else if(msg==Hotkey)
            {
                if((int)w==HideId && HideShortcut)pending.Enqueue(Command.Hide);
                else if((int)w==ReturnId && RestoreShortcut)pending.Enqueue(Command.Restore);
                else if((int)w==BattleId && BattleShortcut)pending.Enqueue(Command.ToggleBattle);
            }
            else if(msg==0x10)pending.Enqueue(Command.Restore);
            else if(msg==0x7e || msg==0x1a)ClampPosition();
            else if(msg==0x21)return (IntPtr)3; // MA_NOACTIVATE
            else if(msg==RightDown || msg==RightUp || msg==RightDouble || msg==ContextMenu)return IntPtr.Zero;
            else if(msg==0x203){if(!panel)pending.Enqueue(Command.DoubleClick);}
            else if(msg==MouseDown && view!=View.Terrain)
            {
                down=ScreenPoint(l);initial=new Point(x,y);pressed=true;dragged=false;
                SetCapture(hwnd);
            }
            else if(msg==MouseMove && pressed)
            {
                var pt=ScreenPoint(l);
                int dx=pt.x-down.x,dy=pt.y-down.y;
                if(Math.Abs(dx)+Math.Abs(dy)>4) dragged=true;
                if(dragged && !panel)
                {
                    if(battle)x=SlideX(initial.x+dx,work,width);
                    else {x=initial.x+dx;y=initial.y+dy;}
                    SetWindowPos(hwnd,IntPtr.Zero,x,y,0,0,0x15);
                }
            }
            else if(msg==MouseUp && pressed)
            {
                pressed=false;
                ReleaseCapture();
                if(dragged)
                {
                    if(!panel)
                    {
                        ClampPosition();
                        if(expanded)
                        {
                            collapsed.x+=x-initial.x;
                            collapsed.y+=y-initial.y;
                        }
                        SavePosition();
                    }
                }
                else
                {
                    // Use the message coordinates even if the pointer moved before the next frame.
                    if(panel||right)taps.Enqueue(new Point((short)(long)l,(short)((long)l>>16)));
                    pending.Enqueue(Command.Click);
                }
            }
            else if(msg==0x215)pressed=false;
            else if(msg==0x20a)pending.Enqueue(unchecked((short)((long)w>>16))>0?Command.ZoomIn:Command.ZoomOut);
            else return DefWindowProc(hwnd,msg,w,l);
            return IntPtr.Zero;
        }

        void ReleaseBitmap()
        {
            if(original!=IntPtr.Zero)SelectObject(dc,original);
            if(bitmap!=IntPtr.Zero)DeleteObject(bitmap);
            if(dc!=IntPtr.Zero)DeleteDC(dc);
            original=bitmap=dc=bits=IntPtr.Zero;
        }

        public void Dispose()
        {
            if(hwnd==IntPtr.Zero)return;
            if(hasTray)Shell_NotifyIcon(2,ref tray);
            if(HideShortcut)UnregisterHotKey(hwnd,HideId);
            if(RestoreShortcut)UnregisterHotKey(hwnd,ReturnId);
            if(BattleShortcut)UnregisterHotKey(hwnd,BattleId);
            if(pressed)ReleaseCapture();
            Windows.Remove(hwnd);
            DestroyWindow(hwnd);
            hwnd=IntPtr.Zero;
            ReleaseBitmap();
            if(Windows.Count==0 && atom!=0)
            {
                UnregisterClass(ClassName,GetModuleHandle(null));
                atom=0;
            }
        }
    }
}
#endif
