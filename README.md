# Leave Containers Open 2.1.0 (SPT 4.1.6)

English | [简体中文](README.zh-CN.md)

*Built for SPT 4.1.6 / EFT 0.16.9.5.40743 (Mono). For SPT 5.0.0, see [v2.1.0](https://github.com/SakurabaMio/SPT-LeaveContainersOpen/releases/tag/v2.1.0).*

Ever cleared a hallway in Dorms or Resort, opened five filing cabinets in a row, got distracted by a distant gunshot—and then spent the next 30 seconds re-checking the exact same drawers because your PMC dutifully shut every single one of them behind you?

Or worse: you close your inventory after looting a weapon box or duffle bag, and the sudden *thud* or *zip* of the container automatically closing makes you flinch, masks nearby footsteps, or tricks you into thinking someone is right around the corner.

In vanilla Tarkov, exiting the loot screen automatically triggers a close interaction on the container—even though the game already has a manual **Close** prompt. **Leave Containers Open** stops that automatic close so containers stay visibly open after you loot them, and lets you search open containers directly without needing any companion mod.

## Someone Was Here

You walk into a room. The filing cabinet drawers are pulled out, a duffle bag is unzipped, and the weapon box in the corner is wide open.

You haven't been here before. Someone else has.

Since v2.1.0, AI Scavs and PMCs leave containers open after looting. When you join a raid late as a Scav, those open drawers can tell you where others have already been. This works with native SPT bot interactions and includes support for ORBIT when installed.

## Features

- **Spot looted containers** at a glance, including crates, duffle bags, jackets, and filing cabinets.
- **No More Auto-Close Jump Scares**: Exiting the loot screen stays quiet—your character won't slam lids or zip bags shut behind you when you're trying to listen for movement.
- **Search open containers** directly from the top of the interaction menu. The game runs `OnContainerOpen` while skipping the extra opening animation and sound.
- **Cabinet Looter and Jacket Looter** can rebuild their grouped loot panels when you search an open drawer or jacket. You can switch drawers and still see the whole cabinet.
- **Manual Close Still Works**: Want to cover your tracks and leave a room looking untouched? You can still close any open container manually using the vanilla **Close** interaction option.
- **Airdrop Exclusion & Anti-Stuck Safeguards**:
  - **Exclude Airdrop Crates** (enabled by default): leaves airdrop crates completely vanilla (auto-closes after looting and does not inject **Search** on open airdrops).
  - **Stuck `Interacting` State Recovery**: aiming at a container stuck in `EDoorState.Interacting` for 5 seconds automatically resets it to `EDoorState.Shut` and refreshes the interaction prompt. Closing your inventory never forces a container shut even if its opening animation is still finishing.
- **Trilingual `F12` configuration** supports **English** (default), **中文**, and **Русский**. Settings take effect immediately.

## Installation

1. Close Escape from Tarkov.
2. If you have DrakiaXYZ’s *SearchOpenContainers*, remove `DrakiaXYZ-SearchOpenContainers.dll` from `BepInEx\plugins` to avoid a second **Search** entry.
3. Download `LeaveContainersOpen-2.1.0-SPT4.1.zip` from [Releases](https://github.com/SakurabaMio/SPT-LeaveContainersOpen/releases/tag/v2.1.0-spt4.1) and extract it into your SPT root folder (so `LeaveContainersOpen.dll` lands in `BepInEx\plugins\LeaveContainersOpen.dll`).
4. Launch the game and press `F12` → **Leave Containers Open** to customize settings live.

## Configuration (`F12`)

- **Language (`English` / `中文` / `Русский`)**: Switch the F12 menu language live (defaults to `English`).
- **Enable Leave Containers Open**: Toggle keeping lootable containers open and directly searching already-open containers.
- **Keep Containers Open After Bot Looting** lets AI leave containers open. Enabled by default and respects the airdrop setting.
- **Restore Pose After Looting**: Restore your pre-interaction stance height after exiting the loot screen when looting low containers (on by default to match vanilla behavior).
- **Exclude Airdrop Crates**: Leave airdrop crates completely vanilla (on by default).

## Building from Source

Pass your SPT 4.1.6 root folder to the PowerShell scripts.

```powershell
.\build.ps1 -GamePath 'D:\Games\Client.0.16.9.5.40743'
```

The compiled DLL is output to `artifacts\bin\LeaveContainersOpen.dll`, and `.\package.ps1` produces `artifacts\dist\LeaveContainersOpen-2.1.0-SPT4.1.zip`.

## License

[MIT](LICENSE)
