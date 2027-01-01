# Chai Rush

This project is presented solely for Bilal Ali's portfolio. Using, copying, modifying, distributing or selling the code requires prior written permission from Bilal Ali.

Carry a tray of hot chai through a three-lane bazaar. Chai Rush is a Windows game built with C#, .NET 10 and MonoGame DesktopGL.

![The chai runner approaching a cow and a hanging banner in the bazaar](docs/chai-rush.png)

**Milestone 2** adds an endless track. The runner starts at 8 units per second and reaches 18 after 50 seconds. Each row leaves a clear lane within one step of the previous safe lane.

## Run on Windows with permission

Install [Git for Windows](https://git-scm.com/download/win) and the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). Run these commands in PowerShell.

```powershell
git clone https://github.com/BilalJessar/chai-rush.git
cd chai-rush
dotnet build
dotnet run --project Game.Desktop
```

The build restores MonoGame and the test packages from NuGet. You can also open the repository folder in VS Code with C# Dev Kit and press **F5** to launch **Chai Rush**.

## Controls

| Action | Keys |
| --- | --- |
| Move one lane left | Left arrow or A |
| Move one lane right | Right arrow or D |
| Jump for 0.7 seconds | Up arrow, W or Space |
| Slide for 0.7 seconds | Down arrow or S |
| Close the window | Alt + F4 |

Change lanes to avoid rickshaws and cows, jump over fruit carts and slide under banners. You can steer while jumping or sliding. A missed obstacle flashes red as it passes. Scoring and chai loss are planned for the next milestone.

## Tests

Run the tests from the repository root.

```powershell
dotnet test
```

The xUnit suite covers movement, speed, collisions and obstacle reuse. It simulates three minutes of play with each of 32 seeds to verify that the track stays passable and uses a fixed pool of six obstacles.

[GitHub Actions](.github/workflows/ci.yml) builds the solution in Release mode on Windows and runs the tests for pull requests targeting `main` and pushes to `main`. Download the `windows-test-results` artifact from a workflow run to inspect the TRX report. Reports are kept for seven days.

## Projects

- [Game.Core](Game.Core) contains the movement rules, input interface and obstacle spawner.
- [Game.Desktop](Game.Desktop) runs the MonoGame window, reads keyboard input and draws the bazaar.
- [Game.Tests](Game.Tests) tests the game rules without opening a game window.

## License

Copyright (c) 2027 Bilal Ali. [All rights reserved](LICENSE). Third-party libraries and assets remain subject to their own licenses, listed in [CREDITS.md](CREDITS.md).
