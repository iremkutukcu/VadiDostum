# Vadi Dostum

![build](../../actions/workflows/build.yml/badge.svg)

A virtual pet game about nature. You choose an egg, clean a polluted valley, and your pet grows while the valley comes back to life.

Final project for CET 301 (Visual Programming Platforms in Education), Boğaziçi University, Fall 2026. Written in C# with .NET MAUI. The game itself is in Turkish.

![The first page, the valley, a decision, the cottage, a mini game and the character](docs/screenshots/overview.png)

## What you can learn from it

- Which bin each kind of waste belongs in (paper, plastic, glass, organic)
- What animals need: hedgehogs live under bushes, fish need clean water
- That choices have a price: events ask for decisions that cost seeds, energy or valley health, and some results only come days later

## How to play

1. Choose one of three eggs and give it a name. Each character has a different power.
2. Every day has three goals: collect the trash, win one mini game, plant or water something.
3. When all three are done, end the day and your streak grows. If one is missing, the streak starts again.
4. Six animals move in as neighbours when the valley is ready for them. The album tells you what they need.
5. Every plant gives one tea ingredient each morning. Tap the house to enter the cottage, brew tea by recipe and buy furniture with your seeds.
6. A neighbour with a "!" has a request: a tea, water for a plant, or a won game. Help, then tap the neighbour again to get seeds and a friendship heart.
7. Every morning, and after your first won game of the day, something happens in the valley and you decide what to do. You see the price and the risk, not the result. Some decisions come back days later. Your decisions make the pet kind, brave or clever, and a brave pet has a lower risk. Its diary keeps the whole story.

The player never ticks a goal as done. The game checks every goal itself.

The game always opens in its light pastel theme. A button at the bottom of the character page switches to the dark theme and back.

## Pages

| Page | What it does |
|---|---|
| `CreatePage` | Opens the saved game, or lets you choose an egg |
| `ValleyPage` | The pet, the valley, daily goals, planting, events and decisions |
| `CottagePage` | Brew tea from the plants of the valley, buy furniture for the room |
| `GamesPage` | The list of mini games |
| `RiverPage` | Tap the trash that floats down the river, not the animals |
| `MemoryPage` | Find the pairs with a limited number of moves |
| `SortPage` | Send waste to the right bin before it reaches the end of the belt |
| `AlbumPage` | The neighbours, their friendship hearts, and how to meet the others |
| `CharacterPage` | Details, nature and growth of the pet, its colour and accessory, starting again |
| `DiaryPage` | The life of the pet: decisions, growing up, new neighbours |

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
| `Models` | The rules of the game (`Valley`, in four files) and the three mini games. No MAUI code, so it can be tested. |
| `Services` | Fixed content (`Catalog`, `EventCatalog`), the open game (`GameSession`), SQLite (`SqliteValleyStore`) |
| `ViewModels` | One for each page. They turn the model into text, pictures and commands. |
| `Pages`, `Controls` | XAML. Code-behind only has things that belong to the screen: animation, menu taps and the timer. |
| `Resources` | Colours, styles, fonts and pictures |

One tap travels like this: `ValleyPage.xaml` → `TapItemCommand` in `ValleyViewModel` → `Valley.CollectTrash` → the page is refreshed → `SqliteValleyStore` saves.

## Known issues

- A game day ends when you press "Günü bitir". It does not follow the real calendar.
- If the app is closed during a mini game, that game is lost and the energy is not given back.
- There is no sound.

## Credits

The pixel art was made for this project. Font: VT323, SIL Open Font License (see `licenses`).
