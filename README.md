# 任务跳过 · TaskMan

打开《逃离鸭科夫》的任务日志或 NPC 任务面板，选中已接取的任务，点击详情底部的 **跳过**。任务会立即进入历史记录，并计入后续任务的解锁条件。

跳过会保留子目标的实际进度，无需补交物品或金钱。游戏设为自动领取的奖励会立即结算，手动奖励可到对应 NPC 的任务历史中领取。完成状态随游戏正常存档。

## 安装

1. 将 `dist/TaskMan` 整个文件夹复制到游戏的 `Duckov_Data/Mods/` 目录下，使 DLL 位于 `Duckov_Data/Mods/TaskMan/TaskMan.dll`。
2. 在游戏主菜单打开 **Mods**，启用 **任务跳过**。

模组使用游戏自带的加载器和“跳过”按钮译文。当前构建对应 Windows 游戏版本 2.3.30。

## 从源码构建

安装 .NET SDK，在项目目录运行以下 PowerShell 命令。将 `$game` 改为本机游戏目录。

```powershell
$game = 'D:\SteamLibrary\steamapps\common\Escape from Duckov'
dotnet build -c Release "-p:DuckovPath=$game"
```

构建直接引用该游戏目录中的程序集，成品输出到 `dist/TaskMan/`。
