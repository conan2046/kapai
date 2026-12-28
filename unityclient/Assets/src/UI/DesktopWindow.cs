#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

namespace ProjectX.UI
{
    // A pair of small per-pixel-alpha windows. Never subclass the Unity player or the shell.
    internal sealed class DesktopWindow : IDisposable
    {
        const string User = "user32.dll", Gdi = "gdi32.dll";
        const int ExStyle = -20, Transparent = 0x20, NoActivate = 0x08000000;
        const int LayeredTool = 0x80000 | 0x80 | NoActivate;
        const uint TrayMessage = 0x8001, MouseDown = 0x201, MouseUp = 0x202;
        const uint RightUp = 0x205, MouseMove = 0x200, Hotkey = 0x312;
        const int HideId = 0x5051, ReturnId = 0x5052, IslandId = 0x5053, BattleId = 0x5054;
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
        [DllImport(User,CharSet=CharSet.Unicode)] static extern bool PostMessage(IntPtr hwnd,uint msg,IntPtr w,IntPtr l);
        [DllImport(User,SetLastError=true)] static extern bool UpdateLayeredWindow(IntPtr hwnd,IntPtr target,ref Point location,ref Point size,IntPtr src,ref Point origin,uint key,ref Blend blend,uint flags);
        [DllImport(Gdi)] static extern IntPtr CreateCompatibleDC(IntPtr dc);
        [DllImport(Gdi)] static extern IntPtr CreateDIBSection(IntPtr dc,ref BitmapInfo bi,uint usage,out IntPtr bits,IntPtr section,uint offset);
        [DllImport(Gdi)] static extern IntPtr SelectObject(IntPtr dc,IntPtr obj);
        [DllImport(Gdi)] static extern bool DeleteObject(IntPtr obj);
        [DllImport(Gdi)] static extern bool DeleteDC(IntPtr dc);
        [DllImport(User)] static extern bool RegisterHotKey(IntPtr hwnd,int id,uint mod,uint vk);
        [DllImport(User)] static extern bool UnregisterHotKey(IntPtr hwnd,int id);
        [DllImport(User)] static extern IntPtr CreatePopupMenu();
        [DllImport(User,CharSet=CharSet.Unicode)] static extern bool AppendMenu(IntPtr menu,uint flags,UIntPtr id,string label);
        [DllImport(User)] static extern int TrackPopupMenu(IntPtr menu,uint flags,int x,int y,int reserved,IntPtr owner,IntPtr box);
        [DllImport(User)] static extern bool DestroyMenu(IntPtr menu);
        [DllImport(User,CharSet=CharSet.Unicode)] static extern uint RegisterWindowMessage(string name);
        [DllImport(User)] static extern bool SetWindowDisplayAffinity(IntPtr hwnd,uint affinity);
        [DllImport("shell32.dll",CharSet=CharSet.Unicode)] static extern bool Shell_NotifyIcon(uint action,ref Tray data);

        [DllImport(User,EntryPoint="GetClassLongPtrW")] static extern IntPtr GetClassLongPtr(IntPtr h,int index);
        public static IntPtr Player()
        {
            if(Application.isEditor) return IntPtr.Zero;
            IntPtr h=IntPtr.Zero;
            while((h=FindWindowEx(IntPtr.Zero,h,"UnityWndClass",null))!=IntPtr.Zero)
            {
                GetWindowThreadProcessId(h,out uint id);
                if(id==GetCurrentProcessId() && IsWindowVisible(h)) return h;
            }
            throw new InvalidOperationException("没有找到本游戏窗口");
        }

        public static void SetPlayerVisible(IntPtr target,bool visible)
        {
            if(target==IntPtr.Zero) return;
            GetWindowThreadProcessId(target,out uint id);
            if(id!=GetCurrentProcessId()) return;
            ShowWindow(target,visible?5:0);
            if(visible) SetForegroundWindow(target);
        }

        public enum Command { None, Menu, Restore, Hide, ToggleIsland, ToggleBattle, Click, ZoomIn, ZoomOut }
        readonly Queue<Command> pending = new Queue<Command>();
        readonly string key;
        readonly bool right;
        IntPtr hwnd,dc,bitmap,original,bits;
        int width,height,x,y;
        int[] pixels;
        Point down,initial;
        bool pressed,dragged,shown,hasTray,moveSaved;
        Tray tray;
        public bool HideShortcut {get;private set;}
        public bool RestoreShortcut {get;private set;}
        public bool IslandShortcut {get;private set;}
        public bool BattleShortcut {get;private set;}
        public bool HasTray => hasTray;
        public bool Recovery => hasTray || RestoreShortcut;
        public bool Shown => shown;
        public int X=>x;
        public int Y=>y;
        public int Width=>width;
        public int Height=>height;
        public IntPtr Handle=>hwnd;

        public DesktopWindow(string name,bool right,IntPtr player)
        {
            key=DesktopSession.Prefix+name;
            this.right=right;
            var module=GetModuleHandle(null);
            if(atom==0)
            {
                var c=new Class{proc=Callback,instance=module,name=ClassName,cursor=LoadCursor(IntPtr.Zero,(IntPtr)32512)};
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
                    IslandShortcut=RegisterHotKey(hwnd,IslandId,0x4003,0x76);
                    BattleShortcut=RegisterHotKey(hwnd,BattleId,0x4003,0x77);
                    tray=new Tray{size=Marshal.SizeOf<Tray>(),hwnd=hwnd,id=1,flags=7,message=TrayMessage,
                        icon=player==IntPtr.Zero?IntPtr.Zero:GetClassLongPtr(player,-14),tip="桌面仙境  ·  左键返回游戏，右键设置"};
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

        void ClampPosition()
        {
            var area=Info(MonitorFromPoint(new Point(x+width/2,y+height/2),2)).work;
            x=Math.Max(area.left,Math.Min(x,area.right-width));
            y=Math.Max(area.top,Math.Min(y,area.bottom-height));
        }

        void SavePosition()
        {
            PlayerPrefs.SetInt(key+".x",x);
            PlayerPrefs.SetInt(key+".y",y);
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

        public void Present(Texture2D frame,byte alpha)
        {
            if(frame.width!=width || frame.height!=height)
            {
                ReleaseBitmap();
                if(right && (width>0 || !moveSaved)) x+=width-frame.width;
                if(height>0 || !moveSaved) y+=height-frame.height;
                width=frame.width; height=frame.height;
                ClampPosition();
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

        public int Menu(List<string> labels)
        {
            GetCursorPos(out Point pt);
            IntPtr m=CreatePopupMenu();
            try
            {
                for(int i=0;i<labels.Count;i++)
                {
                    string s=labels[i];
                    uint flags=string.IsNullOrEmpty(s)?0x800u:s.StartsWith("+")?8u:s.StartsWith("#")?3u:0u;
                    AppendMenu(m,flags,(UIntPtr)(uint)(i+1),s?.TrimStart('+','#')??"");
                }
                // Only an explicit user request for the menu may activate this owner.
                var previous=GetForegroundWindow();
                SetForegroundWindow(hwnd);
                int item=TrackPopupMenu(m,0x102,pt.x,pt.y,0,hwnd,IntPtr.Zero);
                PostMessage(hwnd,0,IntPtr.Zero,IntPtr.Zero);
                if(previous!=IntPtr.Zero && !Windows.ContainsKey(previous) && GetForegroundWindow()==hwnd && IsWindowVisible(previous))
                    SetForegroundWindow(previous);
                return item-1;
            }
            finally {DestroyMenu(m);}
        }

        [AOT.MonoPInvokeCallback(typeof(WndProc))]
        static IntPtr Dispatch(IntPtr h,uint msg,IntPtr w,IntPtr l)
        {
            if(!Windows.TryGetValue(h,out var self)) return DefWindowProc(h,msg,w,l);
            try {return self.Receive(msg,w,l);}
            catch {self.pending.Enqueue(Command.Restore);return IntPtr.Zero;}
        }

        IntPtr Receive(uint msg,IntPtr w,IntPtr l)
        {
            if(msg==TrayMessage)
            {
                if((int)l==MouseUp)pending.Enqueue(Command.Restore);
                if((int)l==RightUp)pending.Enqueue(Command.Menu);
            }
            else if(msg==taskbarCreated && taskbarCreated!=0 && right) hasTray=Shell_NotifyIcon(0,ref tray);
            else if(msg==Hotkey)
            {
                if((int)w==HideId && HideShortcut)pending.Enqueue(Command.Hide);
                else if((int)w==ReturnId && RestoreShortcut)pending.Enqueue(Command.Restore);
                else if((int)w==IslandId && IslandShortcut)pending.Enqueue(Command.ToggleIsland);
                else if((int)w==BattleId && BattleShortcut)pending.Enqueue(Command.ToggleBattle);
            }
            else if(msg==0x10)pending.Enqueue(Command.Restore);
            else if(msg==0x7e || msg==0x1a)ClampPosition();
            else if(msg==0x21)return (IntPtr)3; // MA_NOACTIVATE
            else if(msg==RightUp)pending.Enqueue(Command.Menu);
            else if(msg==0x203)pending.Enqueue(Command.Restore);
            else if(msg==MouseDown)
            {
                GetCursorPos(out down);initial=new Point(x,y);pressed=true;dragged=false;
                SetCapture(hwnd);
            }
            else if(msg==MouseMove && pressed)
            {
                GetCursorPos(out Point pt);
                int dx=pt.x-down.x,dy=pt.y-down.y;
                if(Math.Abs(dx)+Math.Abs(dy)>4) dragged=true;
                if(dragged)
                {
                    x=initial.x+dx;y=initial.y+dy;
                    SetWindowPos(hwnd,IntPtr.Zero,x,y,0,0,0x15);
                }
            }
            else if(msg==MouseUp && pressed)
            {
                pressed=false;
                ReleaseCapture();
                if(dragged){ClampPosition();SavePosition();}
                else pending.Enqueue(Command.Click);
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
            if(IslandShortcut)UnregisterHotKey(hwnd,IslandId);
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
