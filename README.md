# AdventureGame

AdventureGame es un videojuego de aventura que se ejecuta en la consola y está desarrollado en C# con .NET 10. Explora la mazmorra, recoge y utiliza objetos, supera obstáculos, derrota al Goblin y recupera el Tesoro.

**Autor:** Bryan Nieves De Jesus  
**Curso:** COMP2400 — Adventure Game

## Requisitos

- .NET 10 SDK
- Git (para clonar el repositorio)

Para comprobar que el SDK de .NET está instalado, ejecuta:

```bash
dotnet --version
```

Se requiere el SDK de .NET 10 para compilar y ejecutar este proyecto.

## Obtener el proyecto

Clona la rama `lesson-10` y entra en la carpeta del proyecto:

```bash
git clone -b lesson-10 https://github.com/bryannievesdejesus680-cmyk/AdventureGame1.git
cd AdventureGame1
```

Si ya clonaste el repositorio, actualiza tu rama local `lesson-10`:

```bash
git switch lesson-10
git pull --ff-only origin lesson-10
```

## Restaurar las dependencias

Desde la carpeta principal del repositorio, ejecuta:

```bash
dotnet restore
```

Este comando restaura las dependencias que necesitan el juego y el proyecto de pruebas xUnit. Los comandos de compilación y pruebas también restauran las dependencias automáticamente cuando es necesario.

## Compilar el proyecto

Desde la carpeta principal del repositorio, ejecuta:

```bash
dotnet build
```

Si la compilación termina correctamente, se habrán compilado tanto la aplicación AdventureGame como el proyecto AdventureGame.Tests.

## Ejecutar las pruebas automatizadas

Para ejecutar toda la colección de pruebas desde la carpeta principal del repositorio, utiliza:

```bash
dotnet test
```

Las pruebas utilizan xUnit. Al finalizar, el resultado muestra el total de pruebas y cuántas fueron aprobadas, fallidas o ignoradas.

Para ejecutar solamente el proyecto de pruebas:

```bash
dotnet test tests/AdventureGame.Tests/AdventureGame.Tests.csproj
```

## Ejecutar el juego

Para iniciar el juego en la consola desde la carpeta principal del repositorio, ejecuta:

```bash
dotnet run --project src/AdventureGame
```

El juego comienza en la habitación Entrance y muestra los comandos disponibles.

## Comandos disponibles

| Comando | Función |
|---|---|
| `GO <direction>` | Moverse en una dirección: NORTH, SOUTH, EAST o WEST. |
| `LOOK` | Mostrar la habitación actual y su contenido visible. |
| `TAKE <item name>` | Recoger un objeto que se encuentre en la habitación actual. |
| `DROP <item name>` | Dejar en la habitación actual un objeto que el jugador lleva consigo. |
| `USE <item name>` | Utilizar un objeto del inventario. Algunos objetos permiten indicar un objetivo; por ejemplo, `USE WEAPON ON GOBLIN`. |
| `OPEN <object name>` | Abrir una puerta o un contenedor cuando se cumplen los requisitos necesarios. |
| `INTERACT <object name>` | Interactuar con un mecanismo, como una palanca (Lever). |
| `INVENTORY` | Mostrar los objetos que lleva el jugador. |
| `QUIT` | Salir del juego. |

Los comandos no distinguen entre mayúsculas y minúsculas. Sigue los mensajes que muestra el juego cuando una acción no está disponible, un objeto está cerrado con llave o falta algún argumento.

## Estructura del proyecto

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

- `src/AdventureGame`: contiene la aplicación del juego y las clases que implementan sus mecánicas.
- `tests/AdventureGame.Tests`: contiene las pruebas automatizadas desarrolladas con xUnit.
- `RTM.MD`: contiene la matriz de trazabilidad de requisitos (Requirements Traceability Matrix) y los registros de verificación.
