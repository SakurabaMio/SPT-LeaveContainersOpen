# Leave Containers Open 2.1.0 (SPT 4.1.6)

[English](README.md) | 简体中文

*SPT 5.0.0 用户请下载 [v2.1.0](https://github.com/SakurabaMio/SPT-LeaveContainersOpen/releases/tag/v2.1.0)。*

适用于 SPT 4.1.6（EFT `0.16.9.5.40743` / Mono）的客户端模组，用于阻止在搜刮完容器、关闭背包界面时自动把容器关上，并内置了**直接搜索已打开容器**的功能。

在宿舍楼或疗养院连搜好几个文件柜，被远处一声枪响打断后，经常因为角色自动把抽屉全推回去了而重新摸一遍；或者刚按 `Tab` 退出搜索，箱盖突然“哐当”一声自动合上，既吓一跳又遮蔽了周围的脚步声。本模组会阻止退出背包界面时的自动关箱动作，让搜过的容器保持打开状态作为直观标记，并可直接再次搜索而无需先关闭。

## 有人来过这里

你走进一间屋子。文件柜的抽屉被拉开，旅行包的拉链敞着，角落里的武器箱也开着。

你明明是第一次来。有人比你先到了一步。

从 v2.1.0 开始，AI Scav 和 AI PMC 搜完容器也会让它们保持打开。扮演 Scav 中途进场时，你可以从这些痕迹判断哪些地方已经有人搜过。此功能支持 SPT 原生 AI 容器交互，也兼容可选模组 ORBIT。

## 主要特性

- **避免重复搜箱浪费时间**：一眼就能看出哪些武器箱、旅行包、文件柜或衣服已经被搜刮过。
- **消除自动关盖噪音干扰**：退出搜刮界面时不再自动发出合盖/拉链声，方便专注听声辨位。
- **直接搜索已打开的容器**。选择交互菜单顶部的“搜索”即可通过游戏原生的 `OnContainerOpen` 打开搜刮界面，跳过重复开盖的动画和音效。
- **兼容 Cabinet Looter 和 Jacket Looter**。再次搜索已打开的抽屉或夹克时，会重新显示同组容器。换一个抽屉也能看到整柜物品。
- **保留手动关闭**：原版交互菜单中的“关闭”按钮依然正常可用，需要掩盖行踪时随时可以手动关上。
- **空投豁免与防卡死保护**：
  - **排除空投箱**（默认开启）：不对空投箱进行干预（保持原版搜完自动关闭，也不对已打开的空投注入“搜索”选项）。
  - **`Interacting` 状态卡死自愈**：关闭背包时不再因动画未完成而回退强制关箱；若容器因异常长时间卡在 `EDoorState.Interacting`，准星对准后满 5 秒会自动复位为 `EDoorState.Shut` 并刷新交互菜单。
- **人机搜刮后保持容器打开**。默认开启，遵循“排除空投箱”设置，可在 F12 中单独关闭。
- **F12 三语菜单**支持 **English**（默认）、**中文**、**Русский** 实时切换，可调整模组总开关和搜刮后恢复姿态等选项。

## 安装方法

1. 关闭游戏。
2. 如已安装 DrakiaXYZ 的 *SearchOpenContainers*，请从 `BepInEx\plugins` 移除 `DrakiaXYZ-SearchOpenContainers.dll`，避免出现两项“搜索”。
3. 从 [Releases](https://github.com/SakurabaMio/SPT-LeaveContainersOpen/releases/tag/v2.1.0-spt4.1) 下载 `LeaveContainersOpen-2.1.0-SPT4.1.zip`，直接解压到游戏根目录（使 `LeaveContainersOpen.dll` 位于 `BepInEx\plugins\LeaveContainersOpen.dll`）。
4. 启动游戏后按 `F12` 即可在 **Leave Containers Open** 分类中调整配置。

## 构建方法

在 PowerShell 中运行：

```powershell
.\build.ps1 -GamePath 'D:\Games\Client.0.16.9.5.40743'
```

编译产物位于 `artifacts\bin\LeaveContainersOpen.dll`，运行 `.\package.ps1` 会生成 `artifacts\dist\LeaveContainersOpen-2.1.0-SPT4.1.zip`。

## 开源协议

[MIT](LICENSE)
