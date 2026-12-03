# AdventureGame

A text-based console adventure game built with C# and .NET 10. Explore the dungeon, collect and use items, solve obstacles, defeat the Goblin, and recover the Treasure.

**Author:** Bryan Nieves De Jesus  
**Course:** COMP2400 — Adventure Game

## Requirements

- .NET 10 SDK
- Git (to clone the repository)

To confirm that the .NET SDK is installed, run:

```bash
dotnet --version
```

The installed SDK should report version 10.0 or later within the .NET 10 SDK feature band.

## Get the project

Clone the `lesson-10` branch and enter the project directory:

```bash
git clone -b lesson-10 https://github.com/bryannievesdejesus680-cmyk/AdventureGame1.git
cd AdventureGame1
```

If you already cloned the repository, update your local `lesson-10` branch:

```bash
git switch lesson-10
git pull --ff-only origin lesson-10
```

## Restore dependencies

From the repository root, run:

```bash
dotnet restore
```

This restores the dependencies required by the game and its xUnit test project. The build and test commands also restore dependencies automatically when needed.

## Build the project

From the repository root:

```bash
dotnet build
```

A successful build compiles both the AdventureGame application and the AdventureGame.Tests project.

## Run the automated tests

Run the complete test suite from the repository root:

```bash
dotnet test
```

The tests use xUnit. A successful run reports the total number of tests and the number that passed, failed, or were skipped.

To run only the test project:

```bash
dotnet test tests/AdventureGame.Tests/AdventureGame.Tests.csproj
```

## Run the game

Start the console game from the repository root:

```bash
dotnet run --project src/AdventureGame
```

The game starts in the Entrance room and displays the available commands.

## Available commands

| Command | Purpose |
|---|---|
| `GO <direction>` | Move in a direction: NORTH, SOUTH, EAST, or WEST. |
| `LOOK` | Display the current room and its visible contents. |
| `TAKE <item name>` | Pick up an item in the current room. |
| `DROP <item name>` | Drop a carried item in the current room. |
| `USE <item name>` | Use a carried item. Some items support a target, for example `USE WEAPON ON GOBLIN`. |
| `OPEN <object name>` | Open a door or container when its requirements are met. |
| `INTERACT <object name>` | Interact with a mechanism such as a Lever. |
| `INVENTORY` | List the items currently carried by the player. |
| `QUIT` | Exit the game. |

Commands are not case-sensitive. Follow the feedback displayed by the game when an action is unavailable, an object is locked, or an argument is missing.

## Project structure

```text
AdventureGame1/
├── Proyecto.slnx
├── README.md
├── RTM.MD
├── src/
│   └── AdventureGame/
│       ├── AdventureGame.csproj
│       └── ...
└── tests/
    └── AdventureGame.Tests/
        ├── AdventureGame.Tests.csproj
        └── ...
```

- `src/AdventureGame` contains the game application and gameplay classes.
- `tests/AdventureGame.Tests` contains the automated xUnit tests.
- `RTM.MD` contains the Requirements Traceability Matrix and verification records.
