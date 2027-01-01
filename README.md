# Chai Rush

Carry a tray of hot chai through a three-lane bazaar. Chai Rush is a Windows game built with C#, .NET 10 and MonoGame DesktopGL.

![The chai runner in the middle lane between two rows of market stalls](docs/chai-rush.png)

**Milestone 1** is a playable movement prototype. The scene stays still while you switch lanes, jump and slide. Endless scrolling, obstacles, scoring and menus are planned for later milestones.

## Run on Windows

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

Start in the middle lane. Tap a direction twice to check that the runner stops at the edge. Jump or slide, then change lanes before landing or standing up. Holding a key triggers its action only once.

## Tests

Run the movement tests from the repository root.

```powershell
dotnet test
```

The xUnit tests cover lane boundaries, held keys, action timing and steering during jumps and slides.

## Projects

- [Game.Core](Game.Core) contains the player movement rules and input interface.
- [Game.Desktop](Game.Desktop) runs the MonoGame window, reads keyboard input and draws the bazaar.
- [Game.Tests](Game.Tests) tests the movement rules without opening a game window.

## License

Chai Rush uses the [MIT License](LICENSE). See [CREDITS.md](CREDITS.md) for third-party licenses.
