# Vadi Dostum

![build](../../actions/workflows/build.yml/badge.svg)

A virtual pet game about nature. You choose an egg, clean a polluted valley, and your pet grows while the valley comes back to life.

Final project for CET 301 (Visual Programming Platforms in Education), Boğaziçi University, Fall 2026. Written in C# with .NET MAUI. The game itself is in Turkish.

![The first page, the valley, a mini game and the list of games](docs/screenshots/overview.png)

## What you can learn from it

- Which bin each kind of waste belongs in (paper, plastic, glass, organic)
- What animals need: hedgehogs live under bushes, fish need clean water
- That choices have a price: every morning an event asks for a decision that costs seeds, energy or valley health

## How to play

1. Choose one of three eggs and give it a name. Each character has a different power.
2. Every day has three goals: collect the trash, win one mini game, plant or water something.
3. When all three are done, end the day and your streak grows. If one is missing, the streak starts again.
4. Six animals move in when the valley is ready for them. The album tells you what they need.

The player never ticks a goal as done. The game checks every goal itself.

## Pages

| Page | What it does |
|---|---|
| `CreatePage` | Opens the saved game, or lets you choose an egg |
| `ValleyPage` | The pet, the valley, daily goals, planting, morning event |
| `GamesPage` | The list of mini games |
| `RiverPage` | Tap the trash in the river, not the animals |
| `MemoryPage` | Find the pairs with a limited number of moves |
| `SortPage` | Send waste to the right bin before the time is up |
| `AlbumPage` | The animals that came, and how to meet the others |

## How to run

You need the .NET 10 SDK and the MAUI workload:

```bash
dotnet workload install maui
```

On Windows:

```bash
dotnet run --project VadiDostum -f net10.0-windows10.0.19041.0
```

On an Android phone or emulator:

```bash
dotnet build VadiDostum -t:Run -f net10.0-android
```

You can also open `VadiDostum.sln` in Visual Studio, choose "Windows Machine" and press F5.

Tests:

```bash
dotnet test VadiDostum.Tests
```

## How the code is organised

| Folder | What is in it |
|---|---|
| `Models` | The rules of the game (`Valley`) and the three mini games. No MAUI code, so it can be tested. |
| `Services` | Fixed content (`Catalog`), the open game (`GameSession`), SQLite (`SqliteValleyStore`) |
| `ViewModels` | One for each page. They turn the model into text, pictures and commands. |
| `Pages`, `Controls` | XAML. Code-behind only has things that belong to the screen: animation, menu taps and the timer. |
| `Resources` | Colours, styles, fonts and pictures |

One tap travels like this: `ValleyPage.xaml` → `TapItemCommand` in `ValleyViewModel` → `Valley.CollectTrash` → the page is refreshed → `SqliteValleyStore` saves.

## Known issues

- A game day ends when you press "Günü bitir". It does not follow the real calendar.
- If the app is closed during a mini game, that game is lost and the energy is not given back.
- There is no sound.

## Credits

The drawings were made for this project. Fonts: Baloo 2 and Nunito, SIL Open Font License (see `licenses`).
