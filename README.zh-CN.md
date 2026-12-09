# Leave Containers Open 1.1.0 (SPT 4.1.6)

[English](README.md) | 简体中文

适用于 SPT 4.1.6（EFT build 40743）的客户端 BepInEx 模组，用于阻止在搜刮完容器、关闭背包界面时自动把容器关上。

在宿舍楼或疗养院连搜好几个文件柜，被远处一声枪响打断后，经常因为角色自动把抽屉全推回去了而重新摸一遍；或者刚按 `Tab` 退出搜索，箱盖突然“哐当”一声自动合上，既吓一跳又遮蔽了周围的脚步声。本模组会阻止退出背包界面时的自动关箱动作，让搜过的容器保持打开状态作为直观标记。

## 主要特性

- **避免重复搜箱浪费时间**：一眼就能看出哪些武器箱、旅行包、文件柜或衣服已经被搜刮过。
- **消除自动关盖噪音干扰**：退出搜刮界面时不再自动发出合盖/拉链声，方便专注听声辨位。
- **保留手动关闭**：原版交互菜单中的“关闭”按钮依然正常可用，需要掩盖行踪时随时可以手动关上。
- **与 SearchOpenContainers 完美互补**：不会冲突，推荐搭配 DrakiaXYZ 的 `SearchOpenContainers` 使用，对保持打开的容器可直接再次按“搜索”而无需先关盖子。
- **支持 Fika 联机与防卡死保护**：
  - 拦截发生在 `FikaPlayer` 的关闭回调（`LootableContainerInteractionHandler.Handle`）执行前，客户端既不会本地关箱，也不会向主机/队友发送 `ContainerInteractionPacket(Close)` 同步包，联机全员视角都会看到容器保持打开。
  - **排除空投箱**（默认开启）：不对空投箱阻止自动关闭，避免联机或未装 `SearchOpenContainers` 时空投交互异常。
  - **`Interacting` 状态卡死自愈**：关闭背包时若发现容器仍处于 `EDoorState.Interacting`，自动回退原版关闭回调同步复位；准星对准卡在 `Interacting` 状态超过 5 秒的容器时，自动复位为 `EDoorState.Shut` 并刷新交互菜单。
- **F12 三语菜单**：支持 **English**（默认）、**中文**、**Русский** 实时切换，提供模组总开关、**搜刮结束后恢复姿态**开关与**排除空投箱**开关。

## 安装方法

1. 关闭游戏。
2. 从 [Releases](https://github.com/SakurabaMio/SPT-LeaveContainersOpen/releases) 下载 `LeaveContainersOpen-1.1.0.zip`，直接解压到游戏根目录（使 `LeaveContainersOpen.dll` 位于 `BepInEx\plugins\LeaveContainersOpen.dll`）。
3. 启动游戏后按 `F12` 即可在 **Leave Containers Open** 分类中调整配置。

## 构建方法

在 PowerShell 中运行：

```powershell
.\build.ps1
```

编译产物位于 `artifacts\bin\LeaveContainersOpen.dll`，运行 `.\package.ps1` 会生成 `artifacts\dist\LeaveContainersOpen-1.1.0.zip`。

## 开源协议

[MIT](LICENSE)
