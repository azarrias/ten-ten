# 1010! — Godot 4.7.2 + C# (.NET 9)

## Environment
- Engine: Godot 4.7.2 (.NET). Do not use Godot 3 APIs or literal GDScript method names.
- Language: C# (.NET 9), `PascalCase` for methods/properties, `camelCase` (no leading `_`) for private fields, signals as `[Signal] delegate void MyEventHandler(...)`.
- Use `var` when the type is obvious from the right-hand side; use explicit types for numeric literals/variables (`float` vs `double`) and non-obvious return values.
- Reserve leading `_` on methods strictly for Godot `override` callbacks (`_Ready`, `_ExitTree`, `_Input`, `_Draw`); never invent custom `_` methods.
- IDE: Rider. Do not reformat unrelated files.
- Keep code and identifiers in English. Keep player-facing UI text in Spanish.
- Reply in Spanish.

## Architecture and scenes
- Keep `src/Core/` pure C# with no `using Godot;`.
- Put Godot glue in `src/Game/`.
- Do not create or edit `.tscn` or `.tres` unless explicitly asked.
- When asked to create a "scene", build the node hierarchy in C# under an existing root node and keep direct field references.
- Compute board and tray rectangles from `GetViewportRect().Size` in one layout helper; share it between input hit-testing and `_Draw()`.
- Do not hardcode `720x1280` positions; fill the full viewport background so `stretch/aspect = expand` never shows empty edges.
- Prefer `_Draw()` over deep `Control` container trees.
- Never invent `res://` asset paths; check existing files first.

## Frozen game rules
- 10x10 grid; pieces do not rotate.
- Clear full rows and columns simultaneously based on the board state right after placement.
- Input: press a tray slot to drag; lift piece above pointer, snap target cell from piece center, place on release.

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
- If `dotnet build` fails twice in a row on a Godot API, stop your turn immediately and ask for the exact signature.
- Do not inspect DLLs, NuGet caches, or write temp scripts to probe Godot APIs; I will check them in Rider.

