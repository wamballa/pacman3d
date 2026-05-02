# Project Working Instructions

This Unity project should be handled with a token-light workflow. Prefer narrow,
task-driven inspection over broad repository review.

## Scope

- Treat `Assets/` as the primary working area.
- For code tasks, inspect `Assets/Scripts/` first.
- Inspect relevant scenes, prefabs, materials, animations, textures, or audio only
  when the current task depends on them.
- Treat `Assets/Mini First Person Controller/` as third-party/imported code unless
  the task specifically points there.
- Do not manually edit `.meta` files. Let Unity create and maintain them unless a
  task explicitly requires metadata repair.

## Allowed Context Outside Assets

Only read files outside `Assets/` when Unity needs them for context, especially:

- `Packages/manifest.json`
- `ProjectSettings/ProjectVersion.txt`
- Specific `ProjectSettings/` files if a bug or feature clearly depends on them.

Avoid broad reads of generated or heavy directories/files such as:

- `Library/`
- `Temp/`
- `obj/`
- `Build/`
- `.vs/`
- generated `.csproj` files
- logs, unless the task is explicitly about debugging runtime/editor output.

## Known Project Facts

- Unity version: `6000.0.69f1`
- Render pipeline: URP `17.0.4`
- Main custom game logic appears to live in `Assets/Scripts/`.

## Communication Preferences

- Keep responses concise.
- Summarize inspected context instead of pasting long command output.
- Use targeted file references.
- Before scene or prefab edits, inspect only the specific YAML references needed.
