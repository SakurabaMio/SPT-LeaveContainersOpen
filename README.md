# Leave Containers Open 1.1.0 (SPT 4.1.6)

English | [简体中文](README.zh-CN.md)

Ever cleared a hallway in Dorms or Resort, opened five filing cabinets in a row, got distracted by a distant gunshot—and then spent the next 30 seconds re-checking the exact same drawers because your PMC dutifully shut every single one of them behind you?

Or worse: you close your inventory after looting a weapon box or duffle bag, and the sudden *thud* or *zip* of the container automatically closing makes you flinch, masks nearby footsteps, or tricks you into thinking someone is right around the corner.

In vanilla Tarkov, exiting the loot screen automatically triggers a close interaction on the container—even though the game already has a manual **Close** prompt. **Leave Containers Open** stops that automatic close so containers stay visibly open after you loot them.

## Features

- **No More Wasted Time Double-Checking Containers**: Instantly see at a glance which crates, duffle bags, jackets, and filing cabinets you (or your squad) have already searched.
- **No More Auto-Close Jump Scares**: Exiting the loot screen stays quiet—your character won't slam lids or zip bags shut behind you when you're trying to listen for movement.
- **Manual Close Still Works**: Want to cover your tracks and leave a room looking untouched? You can still close any open container manually using the vanilla **Close** interaction option.
- **Pairs Great with *SearchOpenContainers***: Since open containers stay open, installing DrakiaXYZ's *SearchOpenContainers* alongside this mod lets you re-search any open container directly without having to close it first.
- **Fika Co-op Compatible & Anti-Stuck Safeguards**:
  - Intercepts `InteractionContextHelper.OnContainerOpen` before `FikaPlayer`'s close callback (`LootableContainerInteractionHandler.Handle`), preventing both local closing and broadcasting `ContainerInteractionPacket(Close)` to other players.
  - **Exclude Airdrop Crates** (enabled by default): keeps vanilla auto-close on airdrop crates to avoid co-op/interaction issues.
  - **Stuck `Interacting` State Recovery**: if a container is still stuck in `EDoorState.Interacting` on inventory exit, falls back to the vanilla close callback; if you aim at a container stuck in `EDoorState.Interacting` for 5 seconds, automatically resets it to `EDoorState.Shut` and refreshes the interaction prompt.
- **Trilingual `F12` Configuration Menu**: Supports **English** (default), **中文**, and **Русский**, with live enable/disable, **Restore Pose After Looting**, and **Exclude Airdrop Crates** toggles.

## Installation

1. Close Escape from Tarkov.
2. Download `LeaveContainersOpen-1.1.0.zip` from [Releases](https://github.com/SakurabaMio/SPT-LeaveContainersOpen/releases) and extract it into your SPT root folder (so `LeaveContainersOpen.dll` lands in `BepInEx\plugins\LeaveContainersOpen.dll`).
3. Launch the game and press `F12` → **Leave Containers Open** to customize settings live.

## Configuration (`F12`)

- **Language (`English` / `中文` / `Русский`)**: Switch the F12 menu language live (defaults to `English`).
- **Enable Leave Containers Open**: Toggle keeping lootable containers open when closing the inventory screen.
- **Restore Pose After Looting**: Restore your pre-interaction stance height after exiting the loot screen when looting low containers (on by default to match vanilla behavior).
- **Exclude Airdrop Crates**: Keep vanilla auto-close behavior for airdrop crates instead of leaving them open (on by default).

## Building from Source

Run in Windows PowerShell:

```powershell
.\build.ps1
```

The compiled DLL is output to `artifacts\bin\LeaveContainersOpen.dll`, and `.\package.ps1` produces `artifacts\dist\LeaveContainersOpen-1.1.0.zip`.

## License

[MIT](LICENSE)
