
## Lesson 08 — Goblins (v3.8.0)

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| AGB-FR-018 | Room.Goblins, PlaceGoblin, Workshop Goblin | GoblinTests: placement, registration and visibility tests passed. | PARTIAL | Goblin storage and placement implemented. Broader creature variety remains. |
| AGB-FR-019 | Goblin.GuardedDirection, Room.FindGuard | Registered, unplaced, remote and unguarded cases tested successfully. | PARTIAL | Goblin and Grue encounters remain distinct. |
| AGB-FR-020 | Player.ReceiveGoblinAttack, Goblin.TryBlockPassage | First attack wounds the player; second attack defeats the player. Automated tests passed. | PARTIAL | Health transitions implemented. Weapon compatibility preserved. |
| AGB-FR-003–004 | Player.TryMove | Blocked movement and wounded retreat tests passed. | IMPLEMENTED—VERIFIED | Failed movement preserves CurrentRoom and ReturnDirection. |
| AGB-FR-024 | PlayerHealth, Player.Defeat, Player.IsDefeated, Program | Fatal Goblin encounter and inherited Grue regression tests passed. | IMPLEMENTED—VERIFIED | Both fatal encounters terminate the game. |
| AGB-FR-005–006; AGB-NFR-006 | Program.ShowRoom, Program.HasLight, Grue command interruption | Dark-room visibility and Grue regression tests passed. | IMPLEMENTED—VERIFIED | Creatures and room contents remain concealed in darkness. |
| AGB-RULE-003; AGB-NFR-002–003 | PlayerHealth, encounter messages and command validation | Wounded retreat and malformed-command regression tests passed. | PARTIAL | Persistent health and clear encounter messages implemented. |
| AGB-NFR-005 | Source project, xUnit test project and execution instructions | dotnet build and dotnet test passed. | PARTIAL | Final repository delivery remains a course-end requirement. |

### Verification Evidence

- dotnet build: PASSED.
- dotnet test: PASSED.
- Previous lesson functionality preserved.
- PlayerHealth replaces PlayerCondition.
- Fatal encounters use a unified defeat state.
- Weapon, Potion and Treasure functionality preserved.

### Lesson Status

Lesson 08 implementation completed.
Automated verification passed.
