# Pacman 3D Backlog

Status values: `Open`, `In Progress`, `Done`, `Blocked`

## To Do

| ID | Status | Priority | Area | Task |
| --- | --- | --- | --- | --- |
| PAC-013 | Open | P1 | Ghost home behavior | Add a shared `GhostHome` marker so ghosts start from home and frightened ghosts target home until scared mode ends or they reset. |
| PAC-014 | Open | P2 | Ghost release timing | Add staggered ghost release from home after game start, with Blinky leaving first and the others following on simple timers or score thresholds. |
| PAC-015 | Open | P2 | Frightened mode readability | Improve scared-mode feedback with clearer visuals/audio, optional timeout blinking, and readable return-home behavior. |
| PAC-016 | Open | P3 | HUD polish | Improve gameplay window readability by aligning score/lives, reducing rear-view text overlap, and polishing minimap/rear-view frames. |
| PAC-017 | Open | P3 | Gameplay juice | Add polish moments such as pellet pickup variation, ghost-eaten score popup, death pause, and start-round countdown. |
| PAC-009 | Open | P3 | Unity 6000 / URP | Investigate the Render Graph compatibility mode warning and disable compatibility mode only after confirming the scene renders correctly. |
| PAC-007 | Open | P3 | Git line endings | Add a Unity-focused `.gitattributes` file if line-ending churn continues to appear in asset diffs. |
| PAC-011 | Open | P3 | C# warnings | Clean up full rebuild warnings from hidden inherited members, unreachable `break` statements, and unused fields. |

## WIP

| ID | Status | Priority | Area | Task |
| --- | --- | --- | --- | --- |

## Done

| ID | Status | Priority | Area | Task |
| --- | --- | --- | --- | --- |
| PAC-001 | Done | P1 | `Assets/Scripts/Ghost.cs` | Fix invalid `Vector3` null checks for Pinky/Inky chase targets. |
| PAC-002 | Done | P1 | `Assets/Scripts/PlayerController.cs` | Remove runtime dependency on `UnityEditor`. |
| PAC-003 | Done | P2 | `Assets/Scripts/EatPill.cs` | Make win/completion check include power pills and avoid scanning every frame. |
| PAC-004 | Done | P3 | `Assets/Scripts/PlayerController.cs` | Fix footstep audio cycling so the final clip can play and empty arrays are safe. |
| PAC-005 | Done | P2 | Git / Unity project hygiene | Review the existing dirty working tree and decide what to keep, ignore, or discard before feature work piles up. |
| PAC-006 | Done | P2 | Unity upgrade/project files | Review the remaining Unity 2022 to Unity 6000 project changes and decide whether to commit them as an upgrade or revert them. |
| PAC-008 | Done | P2 | `Assets/Scripts/Ghost.cs` | Extract ghost target selection from `Ghost.Update` and isolate the movement update loop. |
| PAC-010 | Done | P2 | `Assets/Scripts/Ghost.cs` | Extract maze navigation and turn-resolution logic from `Ghost` into `GhostTurnResolver`. |

## Notes

- IDs are stable references for future work together.
- Keep new task IDs sequential using the `PAC-###` format.
- After each completed backlog story, create a Git commit with a meaningful message that references the task ID.
- `PAC-005` stopped tracking local `.plastic/` and `UserSettings/` metadata, and added ignore rules so new local files there stay out of Git.
- `PAC-006` commits the Unity 6000 / URP 17 upgrade baseline. `PAC-009` remains open for the Render Graph compatibility warning.
- `PAC-011` was reopened after the `PAC-010` rebuild showed existing warning noise from generated Unity project files.
- `PAC-013` should use a single shared ghost-home marker. Scene/prefab assignment can happen in Unity, while code should expose clear serialized fields.
