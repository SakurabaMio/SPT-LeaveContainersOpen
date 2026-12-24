# Leave Containers Open 2.0.0 (SPT 5.0.0)

English | [简体中文](README.zh-CN.md)

*(Looking for SPT 4.1.x? See the [`spt-4.1`](https://github.com/SakurabaMio/SPT-LeaveContainersOpen/tree/spt-4.1) branch or `v1.1.0` release.)*

Ever cleared a hallway in Dorms or Resort, opened five filing cabinets in a row, got distracted by a distant gunshot—and then spent the next 30 seconds re-checking the exact same drawers because your PMC dutifully shut every single one of them behind you?

Or worse: you close your inventory after looting a weapon box or duffle bag, and the sudden *thud* or *zip* of the container automatically closing makes you flinch, masks nearby footsteps, or tricks you into thinking someone is right around the corner.

In vanilla Tarkov, exiting the loot screen automatically triggers a close interaction on the container—even though the game already has a manual **Close** prompt. **Leave Containers Open** stops that automatic close so containers stay visibly open after you loot them, and lets you search open containers directly without needing any companion mod.

## Features

- **No More Wasted Time Double-Checking Containers**: Instantly see at a glance which crates, duffle bags, jackets, and filing cabinets you have already searched.
- **No More Auto-Close Jump Scares**: Exiting the loot screen stays quiet—your character won't slam lids or zip bags shut behind you when you're trying to listen for movement.
- **Built-In Direct Search on Open Containers**: Automatically adds **Search** to the top of the interaction prompt on open containers so you can look back inside immediately without closing them first—no external mod required. Opens the loot UI directly without re-running `ExecuteInteraction(Open)`, avoiding the vanilla `ProgressTime` bug that can leave containers stuck in `Interacting`, redundant animations/sounds, or extra packets.
- **Manual Close Still Works**: Want to cover your tracks and leave a room looking untouched? You can still close any open container manually using the vanilla **Close** interaction option.
- **Airdrop Exclusion & Anti-Stuck Safeguards**:
  - **Exclude Airdrop Crates** (enabled by default): leaves airdrop crates completely vanilla (auto-closes after looting and does not inject **Search** on open airdrops).
  - **Stuck `Interacting` State Recovery**: aiming at a container stuck in `EDoorState.Interacting` for 5 seconds automatically resets it to `EDoorState.Shut` and refreshes the interaction prompt. Closing your inventory never forces a container shut even if its opening animation is still finishing.
- **Trilingual `F12` Configuration Menu**: Supports **English** (default), **中文**, and **Русский**, with live toggles for enabling the mod, **Restore Pose After Looting**, and **Exclude Airdrop Crates**.

## Installation

1. Close Escape from Tarkov.
2. Download `LeaveContainersOpen-2.0.0.zip` from [Releases](https://github.com/SakurabaMio/SPT-LeaveContainersOpen/releases) and extract it into your SPT root folder (so `LeaveContainersOpen.dll` and `LeaveContainersOpen.pdb` land in `BepInEx\plugins\LeaveContainersOpen\`).
3. Launch the game and press `F12` → **Leave Containers Open** to customize settings live.

## Configuration (`F12`)

- **Language (`English` / `中文` / `Русский`)**: Switch the F12 menu language live (defaults to `English`).
- **Enable Leave Containers Open**: Toggle keeping lootable containers open and directly searching already-open containers.
- **Restore Pose After Looting**: Restore your pre-interaction stance height after exiting the loot screen when looting low containers (on by default to match vanilla behavior).
- **Exclude Airdrop Crates**: Leave airdrop crates completely vanilla (on by default).

## Building from Source

Requires the **.NET 10 SDK**. Run in PowerShell:

```powershell
.\build.ps1
```

The compiled DLL is output to `artifacts\bin\LeaveContainersOpen.dll`, and `.\package.ps1` produces `artifacts\dist\LeaveContainersOpen-2.0.0.zip`.

## License

[MIT](LICENSE)
