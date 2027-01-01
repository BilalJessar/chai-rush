# Chai Rush

Carry three cups of hot chai through a three-lane bazaar. Dodge rickshaws and cows, jump over fruit carts and slide under hanging banners as the street speeds up.

![Chai Rush gameplay showing a lane change, a sugar pickup, a jump and a slide](docs/chai-rush.gif)

Chai Rush is presented solely for **Bilal Ali's portfolio**. Using, copying, modifying, distributing or selling the code requires prior written permission from Bilal Ali. See the [license](LICENSE).

## Windows x64 release

The [v1.0.0 release](https://github.com/BilalJessar/chai-rush/releases/tag/v1.0.0) includes a self-contained Windows x64 build. With permission, download `ChaiRush-win-x64.zip`, extract the entire archive and launch `Game.Desktop.exe` from that folder. Keep the DLLs beside the executable. The .NET runtime is bundled.

## Controls

| Action | Keys |
| --- | --- |
| Select Play or Quit, Retry or Menu | Up or Down arrow |
| Confirm selection | Enter |
| Move one lane left or right | Left or Right arrow, A or D |
| Jump for 0.7 seconds | Up arrow, W or Space |
| Slide for 0.7 seconds | Down arrow or S |
| Pause or resume | Esc |

Move one lane per key press. You can steer while jumping or sliding. Each row has a sugar cube in a clear lane reachable from the previous cube. The runner accelerates from 8 to 18 units per second over 50 seconds.

Each full metre earns 1 point. Collecting a sugar cube adds 10 points. A hit spills one cup and gives 1.5 seconds of protection. The third spill ends the run. The game saves your highest completed score in `%LOCALAPPDATA%\ChaiRush\best-score.json`.

## Build and test with permission

Install [Git for Windows](https://git-scm.com/download/win) and the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). Run these commands in PowerShell.

```powershell
git clone https://github.com/BilalJessar/chai-rush.git
cd chai-rush
dotnet build ChaiRush.slnx -c Release
dotnet test ChaiRush.slnx -c Release --no-build
dotnet run --project Game.Desktop -c Release --no-build
```

The build restores MonoGame DesktopGL and the test packages from NuGet. You can also open the repository in VS Code with C# Dev Kit and press **F5**.

To package the entire Windows build, run the following command from the repository root.

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\scripts\publish-win-x64.ps1
```

The script creates `dist\ChaiRush-win-x64.zip` and checks its contents against the publish directory. [Windows CI](.github/workflows/ci.yml) runs the Release build, xUnit tests and package checks on pull requests to `main` and pushes to `main`.

## Projects

- [Game.Core](Game.Core) manages the run, track, scoring, chai meter, screens and best score.
- [Game.Desktop](Game.Desktop) handles keyboard input, perspective drawing, animation and sound.
- [Game.Tests](Game.Tests) covers the game rules, including three-minute simulations with 32 seeds and best-score persistence across restarts.

## License

Copyright (c) 2027 Bilal Ali. [All rights reserved](LICENSE). Third-party libraries and assets remain subject to their respective licenses, listed in [CREDITS.md](CREDITS.md).
