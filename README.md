# Faster Special Card Reward

Mod for Slay the Spire II.

Makes special card reward animations play immediately instead of after a delayed wait. Affects the Thieving Hopper fight and The Lantern Key event.

## Build & Install

### Prerequisites

- .NET SDK 9.0
- Slay the Spire 2 installed via Steam

### Setup

Copy `Directory.Build.props.example` to `Directory.Build.props` and set `GodotPath` to your local Godot 4.5.1 mono executable.

### Building

Build the solution using your IDE or from the command line:
```
dotnet build
```
This will:
1. Compile the C# project
2. Auto-copy the `.dll` and `FasterSpecialCardReward.json` manifest to:
   ```
   C:\Program Files (x86)\Steam\steamapps\common\Slay the Spire 2\mods\FasterSpecialCardReward\
   ```

**IMPORTANT — Never build from within Godot:**
Opening `project.godot` in the Godot editor is fine for scene editing, but building/running from Godot will corrupt the `.csproj`. Always build using `dotnet build` from the project directory.

### Dependencies

- **Godot.NET.Sdk/4.5.1** - Godot SDK for .NET (must match the game's MegaDot version)
- **sts2.dll** - Main game assembly (auto-discovered via `Sts2PathDiscovery.props`)
- **0Harmony.dll** - Runtime patching library (auto-discovered via `Sts2PathDiscovery.props`)
- **.NET 9.0** - Target framework

## Testing

1. Build the solution (`dotnet build`)
2. Launch Slay the Spire 2
3. Enable FasterSpecialCardReward mod in settings (running any active mods creates a separate save file)
4. Fight the Thieving Hopper (use console command to do it quickly), win and click the stolen card reward. It should immediately animate back into the deck instead of waiting. Also testable via The Lantern Key event — choose to keep the key, then win the fight.

## Viewing Logs

Logs are located at:
```
C:\Users\[YourUsername]\AppData\Roaming\SlayTheSpire2\logs\godot.log
```

## Tips
If you like the mod and want to support me, you can leave a tip on [my Ko-fi page](https://www.ko-fi.com/shlowpoke)

## Credits/References
- Developed using assistance from Claude AI.
- [ModTemplate-StS2](https://github.com/Alchyr/ModTemplate-StS2) — Alchyr community template project. Used as a base for convenience when building to game's mod folder.
