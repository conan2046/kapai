# Codex 项目规则

本仓库保留 Cocos2d-x/Lua 客户端与旧 C++ 服务端；当前 Unity/Steam 版本由 `unityclient`、`unitydata`、`unityserver` 独立维护。全局协作、隐私和负载规则沿用全局 AGENTS，本文件维护工程边界与按需入口。

## 1. 工作目录与运行数据

- 以用户本轮最新明确工程为准；未指定时核对当前聊天工作目录和 Git 根，不把历史 E/C 盘路径当作后续任务默认目标。跨 checkout 不复制用户未授权的修改。
- 用户可同时打开2～3个 Unity 工程；不能依据窗口焦点、工程同名、默认连接或“唯一在线”推断目标，不关闭或操作其他工程来配合本项目。
- 本项目当前正式 Unity 目录为 `E:\neiwang_kapai\Game\unityclient`；只有用户本轮明确更改目标后才能更换，当前聊天 worktree 不自动成为运行目标。
- 会话首次操作、目标切换或断线/域重载重连后，先核对 Unity 进程 PID/`-projectPath` 与 MCP 实例清单，显式锁定唯一匹配实例，再回读 `projectRoot`/`Application.dataPath` 与 Editor PID；身份一致后才执行后续操作。
- 本项目的测试、修改和新增（代码、配置/正式数据、资源、Prefab、场景及项目文档）统一通过已核验的本项目 Unity MCP 执行；纯只读文件检索、进程与路径预检可用外部工具，不能据此写入或运行测试。
- MCP未连接、断线、路径不符、实例无法唯一确认或所需能力不可用时，停止相关修改/新增/测试，直接通知用户目标工程及连接问题；不自行启停或修复连接，不改配置、不借用其他工程，不用外部 Shell/CLI、BatchMode、Computer Use 等方式绕过。纯审计/策划不主动启动 Unity、服务端或 MySQL。
- Unity 源码在 `unityclient/Assets/src`；独立服务端源码、脚本及配置分别在 `unityserver/src`、`unityserver/script`、`unityserver/config`。Editor 与 Steam 构建入口按此链工作，打包后的配置路径按实际发布树核对。
- 旧 Cocos 链使用 `client/ProjectX`、`server/src`、`server/script`、`server/config` 和 workspace-local MySQL；仅处理明确属于旧链的任务时使用，不替代 Unity 运行链。
- 普通 Unity 单机数据位于 `Application.persistentDataPath/Saves/SlotNN/projectx.db`；外部服务/固定账号可能使用 `LocalServer/projectx.db` 或显式隔离 Slot。修改夹具前以启动参数确认实际数据库与身份，禁止用 MySQL 替代 Unity 用户数据。

## 2. 按任务选择流程

- 审计、策划、数值梳理和文档任务：只读取当前问题需要的正式表、源码及文档，不启动运行时、不调用迁移门禁。
- Unity 新功能或已迁功能的定向 Bug 修复：追真实来源、实施最小修改，按影响完成编译与必要定向回归；不自动重开 G0-G6，不改历史门禁、控件矩阵或迁移完成率。
- 只有用户明确启动 Cocos → Unity 迁移/重新验收时，才执行 `docs/unityclient/MIGRATION_GUIDE.md` 的 G0-G6；上一门禁未通过不得进入下一门禁或切模块，跳过须记录阻塞并取得明确批准。
- Steam 范围变更或功能开发先核对 `docs/unityclient/STEAM_SCOPE.md` 与 Manifest；`steam-excluded` 不开发、不补入口或验证，不因旧源码/配置存在就重新开放。
- 当前产品任务读取目标模块最新文档和 HANDOFF；`UNITYCLIENT_STATUS.md` 仅作为迁移状态、顺序与完成率入口。来源过期或冲突时先披露并核对当前代码/正式数据，不创建平行状态表。
- 按当前问题定点读取；不默认扫描全部 history、模块、Ledger、Manifest 或日志。模块事实归 `docs/unityclient/modules/`，日期流水归 `docs/unityclient/history/`，机器控件归 `docs/unityclient/matrices/`。

## 3. 正式数据维护

- Unity 数据归属与导出先读 `unitydata/README.md`，按 `unitydata/tools/unity-owned-tables.json` 和对应导出器定位维护源；不再从 `concept/data/excel`、旧客户端或旧服务端补输入、反向覆盖。
- 改表前区分正式 Excel、权威 JSON 覆盖、中间产物、客户端和服务端运行配置；仍有覆盖的表不得假定改 Excel 就会生效，不直接手改生成 JSON/Lua/CSV 代替维护源修改。
- 声称“数据驱动/投放生效”须证明维护源 → 类型校验/导出 → 当前运行加载 → 实际业务结果；说明性配置和静态检查不能代替真实结算。
- 不伪造账号、奖励、概率、资源或业务数据；模拟与测试夹具必须隔离、标明，不能当作正式投放。进入保留的 P2 商业化模块前先满足 `docs/unityclient/modules/PAYMENT.md` 的前置合同，不误报已实现。

## 4. 用户资产与 UI

- 保留无关脏文件、用户手调 Prefab、`.meta`、SpineAnchor/角色挂点和 `unityclient/Captures/`；修改限于本轮明确节点与绑定，不能用旧生成器覆盖最新 Prefab。
- 固定布局的位置、尺寸、层级、字号、字体和资源引用在 Prefab 维护；运行代码主要刷新数据、显隐、交互和动画。用户已删除的节点不得自动重建或保留死引用。
- 资产新增、移动、合并、重绑、图集或场景维护前，必须按需读取 `docs/unityclient/ASSET_MAINTENANCE.md`；普通逻辑/文档任务不预读整套资产规则。根目录运行时也由此入口显式读取。
- 新增图片资源按功能归入对应的 SpriteAtlas V2 图集，优先复用已有功能图集。保持大背景、动画整图和运行时切图等既有排除规则。维护图集索引并验证打包结果和运行时纹理绑定，避免同组图标逐张加载。
- 生成图片前先核对设计分辨率下控件的实际显示尺寸，按实际使用尺寸生成源图。多处复用按最大实际显示尺寸制作，保留透明边缘、枢轴和九宫格边框。不得仅靠 Importer 限制或缩小控件来适配过大的源图。
- 保留 GUID；去重同时检查字节、Importer、Sprite 切片/边框/枢轴/网格和消费者 GUID/fileID，不以同名或同像素就判定语义等价。缺资源追正式配置与生成链，不用占位资源冒充完成。

## 5. 验证与恢复

- 静态检查、编译、自动回归、真实入口和用户最终画面验收分别报告；截图/Console无错不等于功能完成。只重验受影响或未覆盖路线，失败先留复现再诊断，禁止盲跑 Full。
- Unity 功能验收通过 Unity MCP，从实际入口使用 EventSystem/Raycast、协议/SQLite、节点状态和 Console 取证；不直接调用 Presenter、`.onClick.Invoke()` 或内部完成方法绕过真实输入，最终画面由用户确认。
- 同批验证优先复用当前 Play、登录和夹具，连续完成未覆盖路线；只有真实 Bug 修复或当前状态无法继续时重启，并记录检查点、已完成与剩余路线。
- Unity 修改完成后如需编译，自动退出本项目当前 Play，等待编译完成并检查 Console，无需用户手动操作或再次确认；记录必要检查点，保留未保存修改，不操作其他工程。
- 需要改变数据的验证先登记身份、需求、快照与恢复合同，使用隔离存档；有现成预检时先执行。生命周期遵守 `Setup → AssertSetup → 操作 → Restore → AssertRestored → Relogin/AssertReloginHash → Cleanup → AssertCleanup`，禁止重复 Setup。
- 运行验证失败保留原错误并追加本模块既有 operation-ledger，解决时关联唯一 recordId、根因及已存在证据；迁移的 G6 仍遵守指南中的失败收口要求。
- 当前 Unity 定向开发/修复不要求补 Cocos 对照图；迁移的同账号/同步骤/同分辨率双端证据及已批准 W6 例外，仅在对应迁移范围按指南执行，不扩散为所有任务默认流程。

## 6. 命令与提交

- 使用 PowerShell 7、UTF-8 和 `rg`；字面检索用 `rg -F`，文件筛选用 `-g`，不把通配符当 Windows 路径参数。默认忽略 `.svn/`、`Library/`、`Temp/`、`Logs/`、`build/`、`.local/`、`tools/local/vcpkg/`。
- `for/foreach/while` 输出先用 `@()` 收集再接管道；变量后接冒号使用 `${name}` 或 `-f`。数组脚本参数用同进程 hashtable splatting，不通过嵌套 `pwsh -File` 转发；台账 recordId 使用 `-PassThru`，不解析 Write-Host。
- 本项目文本补丁也经已核验的 Unity MCP 执行，不在外部终端用 `apply_patch` 或文件写入作为绕过；`git diff --check` 沿用仓库 EOL 配置，不临时关闭 `core.autocrlf`。Git 使用明确文件清单，不 `git add -A`；仅用户明确要求后提交或推送。
- 提交说明包含模块、根因、修复、配置/数据库影响、验证和已知限制；不把本地日志、截图、测试存档与无关改动混入提交。
- 本轮仅调度已锁定目标工程的必要客户端/服务端；重任务串行只约束本轮自动化，不要求关闭用户其他工程。结束时只恢复本轮配置、清理本轮自启且不再需要的进程并核对相关端口/SQLite锁，保留用户原有 Editor、MCP连接、Play/Prefab Stage及其他工程状态，除非当前授权操作确需改变。

## 7. 按需文档入口

- Unity 正式数据与导出：`unitydata/README.md`；资源与图集：`docs/unityclient/ASSET_MAINTENANCE.md`；UI 合并/返回与共享页：`docs/unityclient/UI_MERGE_GUIDE.md`。
- Cocos → Unity 迁移：`docs/unityclient/MIGRATION_GUIDE.md`；范围：`docs/unityclient/STEAM_SCOPE.md`；模块定位：`docs/unityclient/modules/README.md`；复用既有 Runner、预检和工具链，不另建同用途 SOP/脚本。
- 启动/构建/本地链排障按需读 `LOCAL_RUN.md`、`LOCAL_DEBUG.md` 和目标链脚本；旧 Cocos 登录/创角、Lua绑定和 schema 问题只查旧 `server`，Unity 同类问题查 `unityserver`，不猜正式数据库结构。
