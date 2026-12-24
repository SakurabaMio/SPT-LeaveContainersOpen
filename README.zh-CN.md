# Leave Containers Open 2.0.0 (SPT 5.0.0)

[English](README.md) | 简体中文

*（需要 SPT 4.1.x 版本？请前往 [`spt-4.1`](https://github.com/SakurabaMio/SPT-LeaveContainersOpen/tree/spt-4.1) 分支或 `v1.1.0` Release。）*

适用于 SPT 5.0.0（EFT `1.3.5.1.48982` / BepInEx 6 IL2CPP）的客户端模组，用于阻止在搜刮完容器、关闭背包界面时自动把容器关上，并内置了**直接搜索已打开容器**的功能。

在宿舍楼或疗养院连搜好几个文件柜，被远处一声枪响打断后，经常因为角色自动把抽屉全推回去了而重新摸一遍；或者刚按 `Tab` 退出搜索，箱盖突然“哐当”一声自动合上，既吓一跳又遮蔽了周围的脚步声。本模组会阻止退出背包界面时的自动关箱动作，让搜过的容器保持打开状态作为直观标记，并可直接再次搜索而无需先关闭。

## 主要特性

- **避免重复搜箱浪费时间**：一眼就能看出哪些武器箱、旅行包、文件柜或衣服已经被搜刮过。
- **消除自动关盖噪音干扰**：退出搜刮界面时不再自动发出合盖/拉链声，方便专注听声辨位。
- **内置“直接搜索已打开容器”**：对处于 `Open` 状态的容器自动在交互菜单顶部加入“搜索”选项，无需再额外安装其他前置/配套模组。点击后直接打开搜刮界面，不调用 `ExecuteInteraction(Open)`，彻底绕开原版 `ProgressTime` Bug 导致的 `Interacting` 卡死以及多余的开盖动画/音效。
- **保留手动关闭**：原版交互菜单中的“关闭”按钮依然正常可用，需要掩盖行踪时随时可以手动关上。
- **空投豁免与防卡死保护**：
  - **排除空投箱**（默认开启）：不对空投箱进行干预（保持原版搜完自动关闭，也不对已打开的空投注入“搜索”选项）。
  - **`Interacting` 状态卡死自愈**：关闭背包时不再因动画未完成而回退强制关箱；若容器因异常长时间卡在 `EDoorState.Interacting`，准星对准后满 5 秒会自动复位为 `EDoorState.Shut` 并刷新交互菜单。
- **F12 三语菜单**：支持 **English**（默认）、**中文**、**Русский** 实时切换，提供模组总开关、**搜刮结束后恢复姿态**开关与**排除空投箱**开关。

## 安装方法

1. 关闭游戏。
2. 从 [Releases](https://github.com/SakurabaMio/SPT-LeaveContainersOpen/releases) 下载 `LeaveContainersOpen-2.0.0.zip`，直接解压到游戏根目录（使 `LeaveContainersOpen.dll` 与 `LeaveContainersOpen.pdb` 位于 `BepInEx\plugins\LeaveContainersOpen\`）。
3. 启动游戏后按 `F12` 即可在 **Leave Containers Open** 分类中调整配置。

## 构建方法

需要 **.NET 10 SDK**。在 PowerShell 中运行：

```powershell
.\build.ps1
```

编译产物位于 `artifacts\bin\LeaveContainersOpen.dll`，运行 `.\package.ps1` 会生成 `artifacts\dist\LeaveContainersOpen-2.0.0.zip`。

## 开源协议

[MIT](LICENSE)
