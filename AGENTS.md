# 1010! — Godot 4.7.2 + C# (.NET 9)

## Environment
- Engine: Godot 4.7.2 (.NET). Do not use Godot 3 APIs or literal GDScript method names.
- Language: C# (.NET 9), `PascalCase` for methods/properties, signals as `[Signal] delegate void MyEventHandler(...)`.
- IDE: Rider. Do not reformat unrelated files.
- Keep code and identifiers in English. Keep player-facing UI text in Spanish.
- Reply in Spanish.

## Architecture and scenes
- Keep `src/Core/` pure C# with no `using Godot;`.
- Put Godot glue in `src/Game/`.
- Do not create or edit `.tscn` or `.tres` unless explicitly asked.
- When asked to create a "scene", build the node hierarchy in C# under an existing root node and keep direct field references.
- Prefer `_Draw()` over deep `Control` container trees.
- Never invent `res://` asset paths; check existing files first.

## Frozen game rules
- 10x10 grid; pieces do not rotate.
- Clear full rows and columns simultaneously based on the board state right after placement.
- Input v1: click a tray piece, then click target origin cell (no drag-and-drop yet).

## Failure semantics
- Treat missing required `[Export]` refs and scene nodes as bugs: fail fast in `_Ready()` (e.g. `GetNode<T>()` or `ArgumentNullException.ThrowIfNull()`).
- Do not add defensive null checks or early `return`s that hide broken wiring.
- Use `GetNodeOrNull<T>()` or nullable `[Export]` only when absence is a valid state.
- Unsubscribe from external C# events in `_ExitTree()`.

## Workflow
- Read the full `.cs` file before editing, plus `.csproj` if changing references.
- Keep diffs small; do not rewrite whole systems unprompted.
- Run `dotnet build` after `.cs` edits.
- Run `./scripts/smoke.sh` after changing startup, autoloads, or the main scene.
- If `dotnet build` fails twice in a row on a Godot API, stop and report the missing symbol instead of guessing.
