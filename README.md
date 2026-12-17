# Pipi

blackappleD 自用的 Dalamud（卫月国服）小功能合集插件。

## 功能

### 停靠折叠

ImGui 无法折叠已停靠的窗口。Pipi 让浮动停靠组可以收起到只剩标签栏：

- 双击浮动停靠组**顶部标签栏的空白处**（不是标签本身）或**右下角的缩放手柄**折叠，再次双击恢复原高度。
  双击缩放手柄时会取代 ImGui 原本的"自适应大小"行为，宽度保持不变。
- 展开高度会被记住，重启游戏后仍然有效。
- `/pipi fold` 切换所有浮动停靠组（有展开的就全部折叠，否则全部展开）。
- `/pipi fold on` 全部折叠，`/pipi fold off` 全部展开。
- 把指令写进用户宏并放上热键栏，即可当快捷键使用。

已知限制：

- 若 ImGui 的窗口最小高度大于标签栏高度，折叠后会保留一条窄边。
- 主视口上的停靠空间不支持；只含一个窗口的浮动节点使用原生标题栏折叠。
- 依赖 ImGui 内部接口，Dalamud 升级后可能需要适配。

### 市场布告板（移植自 Daily Routines）

移植自 [Daily Routines](https://github.com/Dalamud-DailyRoutines/DailyRoutines.ModulesPublic) 的「更好的市场布告板」模块，原作者 Fragile / AtmoOmen。

- `/pipi market` 开关窗口，`/pipi market <物品名/ID>` 直接查看指定物品；背包、聊天物品链接、制作笔记的右键菜单中有「查看市场数据」。
- 不在市场布告板前也能查看、购买本服挂单（支持多选后批量购买）；对比 Universalis 上各服价格、成交记录与价格走势。
- 价格监控：本服挂单低于设定价时提醒，可选自动购买。
- 可在道具说明末尾追加市场数据（设置中可关闭）。
- 「前往该服务器」和「NPC 商店」按钮需要同时安装 Daily Routines 才会生效。

注意：远程查询和购买会向服务器发送平时只在市场布告板前才会发送的请求，请自行评估风险；自动购买无需确认，请设置合理的监控价和上限。

### 游戏多开（移植自 Daily Routines）

移植自 Daily Routines 的「自动解除游戏多开限制」模块，原作者 Fragile。

- 游戏启动时会占用名为 `6AA83AB5-…_ffxiv_game00` / `_ffxiv_game01` 的互斥体，两个都被占用时新客户端拒绝启动，所以默认最多同时开两个。
- 在设置中开启「自动解除游戏多开限制」后，Pipi 每次加载时关闭本客户端持有的这些互斥体，本客户端不再占名额；开启时也会立即执行一次，设置里还有「立即解除」按钮。
- 已在运行的客户端都装了 Pipi 并开启此项，就能继续开新的客户端。

## 安装

在 Dalamud 中添加自定义插件仓库：

```text
https://raw.githubusercontent.com/blackappleD/DalamudPlugins/main/repo.json
```

然后在插件安装器中搜索 `Pipi` 安装。

## 开发

```powershell
dotnet build Pipi.slnx
dotnet test Pipi.Tests/Pipi.Tests.csproj
```

`Dalamud.CN.NET.Sdk` 从 `%AppData%\XIVLauncherCN\addon\Hooks\dev\` 解析 Dalamud 程序集，设置了环境变量 `DALAMUD_HOME` 时改用该目录。
本地调试时在 Dalamud 设置 → 实验性 → 开发插件目录中添加 `Pipi/bin/Debug/Pipi.dll`。

推送到 `main` 和 PR 会触发 GitHub Actions 构建（`.github/workflows/build.yml`），CI 从国服 Dalamud 发行源下载最新版本用于编译。

## 发布

版本号以 `Pipi/Pipi.csproj` 的 `Version` 为准（四段数字，严格递增）。

1. 修改 `Version`，提交并推送到 `main`。
2. 推送同名 tag：`git tag v<版本>`，`git push origin v<版本>`。

tag 会触发 `.github/workflows/release.yml`：校验 tag 与 `Version` 一致，测试、构建，创建带 `Pipi.zip` 的 GitHub Release，
再更新 [blackappleD/DalamudPlugins](https://github.com/blackappleD/DalamudPlugins) 的 `repo.json`。
更新插件库需要在本仓库的 Actions secrets 中配置 `PLUGIN_REPO_TOKEN`（对 DalamudPlugins 有 Contents 读写权限的 fine-grained PAT），
未配置时会跳过这一步并给出警告，需手动更新 `repo.json`。发布失败时可在 Actions 页面手动运行 Release 并填入 tag 重试。

## 许可证

Pipi 以 [GNU AGPL v3](LICENSE) 授权。

`Pipi/Features/BetterMarketBoard/` 下的模块源码移植自 Daily Routines（AGPL-3.0），每个文件头都注明了来源与修改内容：
- `BetterMarketBoard*.cs`：来自 [DailyRoutines.ModulesPublic](https://github.com/Dalamud-DailyRoutines/DailyRoutines.ModulesPublic) `7569a18`。
- `Compat/Common/`：来自 [DailyRoutines.Common](https://github.com/Dalamud-DailyRoutines/DailyRoutines.Common) `2d1b52e`。
- `Compat/` 其余文件为 Pipi 编写的兼容层（替代 Daily Routines 框架与 OmenTools 的相关接口；Universalis 客户端按其公开 API 实现，界面文本由 Pipi 撰写）。

`Pipi/Features/MultipleGames/MultipleGamesUnlocker.cs` 移植自 Daily Routines 的 `AutoAllowMultipleGames` 模块（原作者 Fragile，AGPL-3.0），文件头注明了修改内容。
