# Adventure Game — Requirements Traceability Matrix (RTM)

Document: RTM

Revision: 4.1 — Lesson 04 command refactoring implemented; verification pending

Updated: 2026-12-02

Project: COMP2400 — Adventure Game

## 1. Purpose and scope

This document consolidates the requirement contributions and
verification evidence that can be traced to the Adventure Game lesson
materials currently available:

- Lesson 01 — Dungeon and Player (v2.0.1)
- Lesson 02 — Items, Take, Drop, and Inventory (v3.1.2)
- Lesson 03 — State, Darkness, and the Grue (v4.4.2)
- Lesson 04 — Command Refactoring (v3.2.0)
- Lesson 07 — Levers and World-State (v3.5.0)
- Lesson 08 — Goblins (v3.8.0)
- Lesson 09 — Potions and Weapons (v1.7.1)

Source coverage limitation: Lessons 01–04, 07–09 are available and mapped
to the extent supported by their documents and the cumulative source
project. Lessons 05–06 remain unavailable, so their requirement mappings
are not inferred or fabricated. This is a consolidated working RTM, not a
claim that every GDD requirement has been assessed.

## 2. Status definitions

| Status                 | Meaning                                                                                                                                             |
|:-----------------------|:----------------------------------------------------------------------------------------------------------------------------------------------------|
| IMPLEMENTED—VERIFIED   | The implementation is described and the RTM records completed verification evidence, such as tests passing.                                         |
| IMPLEMENTED—UNVERIFIED | The implementation and verification scenarios are specified, but the available lesson evidence does not record those checks as executed and passed. |
| PARTIAL                | Only part of the requirement’s scope is implemented, or broader game/course coverage remains outstanding.                                           |

Evidence rule: An expected test result or a prescribed command is not
treated as an observed pass. Lesson 09 explicitly says its tests and
transcripts are expected and that compilation, automated tests, and
gameplay observations were not claimed as executed in that lesson.

## 3. Consolidated requirements traceability matrix

| Requirement / Reference | Required behavior / constraint                                                                                                                                   | Implementation / Artifact                                                                                                                                             | Verification / Evidence                                                                                                                                                                                                                                                                                                                       | Status                 | Notes                                                                                                                                                                           |
|:------------------------|:-----------------------------------------------------------------------------------------------------------------------------------------------------------------|:----------------------------------------------------------------------------------------------------------------------------------------------------------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|:-----------------------|:--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| AGB-FR-001              | The dungeon contains multiple interconnected rooms.                                                                                                              | Lesson 01: Room objects and reciprocal Connect graph. Lesson 07: Workshop and Lever-enabled Storage–Workshop connection.                                              | Lesson 01: RoomTests and RoomConnectionTests are identified. Lesson 07: initial-null, reciprocal-identity, before/after movement checks are specified as expected.                                                                                                                                                                            | IMPLEMENTED—UNVERIFIED | Three-room foundation expanded by later rooms and a persistent, dynamically enabled passage. Lesson 07 evidence remains expected rather than observed.                          |
| AGB-FR-002              | Describe a visible room when entered or inspected.                                                                                                               | Program.ShowRoom, room descriptions on movement and LOOK, and Player-aware room display. Later lessons add visible room contents such as Levers, Items and creatures. | Lesson 01 manual LOOK and movement scenarios; Lesson 07 visible Storage / dark Archive checks are specified.                                                                                                                                                                                                                                  | PARTIAL                | The introductory room-description slice is present; the available evidence does not establish the complete visibility/display scope as fully verified.                          |
| AGB-FR-003              | Move through an available exit with GO <direction>.                                                                                                              | Player.TryMove, GoCommand, reciprocal Room connections; Door- and Goblin-aware movement; movement after Weapon defeats the Goblin.                                    | Original RTM records blocked movement and wounded-retreat tests as passed. Lesson 09 post-defeat traversal scenario is specified as expected.                                                                                                                                                                                                 | IMPLEMENTED—VERIFIED   | Verified movement behavior is recorded in the original RTM; the new Lesson 09 end-to-end sequence remains unverified.                                                           |
| AGB-FR-004              | Reject unavailable movement and retain the current room.                                                                                                         | Player.TryMove; missing-neighbor and invalid-direction handling; guarded movement preserves CurrentRoom and ReturnDirection.                                          | Original RTM records blocked movement and wounded-retreat tests as passed. Lesson 01 also specifies accepted/rejected movement tests.                                                                                                                                                                                                         | IMPLEMENTED—VERIFIED   | Preserve the distinction between an absent exit and a present exit blocked by a Door or Goblin.                                                                                 |
| AGB-FR-005 | An unlit dark room conceals its normal description and contents. | Room.IsLit; Archive is constructed normally dark; Program.HasLight and Program.ShowRoom return before printing normal room details when no light source is active. Later Lamp behavior can illuminate the same Room without changing its identity or contents. | DarknessStateTests.RoomLighting_PreservesDefaultAndAllowsDarkArchive; LampTests.ActiveLamp_IlluminatesArchiveAfterDropAndCanBeRecovered; Lesson03DarknessGrueTests.DarkArchive_HidesItsDescriptionAndContentsOnEntry passed in the 98/98 xUnit run (2026-12-02). Manual run: GO EAST, GO NORTH displayed only “It is dark. You cannot see the room or its contents.” | IMPLEMENTED—VERIFIED | Dark Archive concealment was confirmed by automated tests and the manual console run. |
| AGB-FR-006 | Recognized, well-formed gameplay attempts begun in unlit darkness cause Grue defeat even if they would fail; actual retreat and QUIT remain safe. | Program.Main validates the command verb and argument shape, then applies one central hazard check before ICommand.Execute. Player.ReturnDirection identifies the actual return direction after successful movement. Later Lamp reactivation is an additional safe exception. | Lesson03DarknessGrueTests cover well-formed GO, TAKE, DROP, LOOK and INVENTORY attempts, malformed/unknown input (including missing arguments and QUIT EXTRA), safe retreat and QUIT/EOF; existing GrueCommandTests cover later USE, OPEN and INTERACT commands. All passed in the 98/98 xUnit run (2026-12-02). Manual runs confirmed safe GO SOUTH, fatal LOOK in darkness, and syntax rejection for LOOK EXTRA before the hazard. | IMPLEMENTED—VERIFIED | Syntax validation precedes the darkness hazard; the actual return direction remains safe; recognized well-formed attempts in darkness trigger the Grue. |
| AGB-FR-007              | A carried Lamp controls illumination.                                                                                                                            | Lamp behavior and Program.HasLight; Lamp-specific TryUse override and safe illumination reactivation behavior.                                                        | Lesson 09 specifies Lamp toggle, possession, multiple-light and darkness regression tests as expected.                                                                                                                                                                                                                                        | IMPLEMENTED—UNVERIFIED | The implementation is described; the available Lesson 09 document does not record its new tests as executed.                                                                    |
| AGB-FR-008              | A room may contain zero or more collectible items.                                                                                                               | Room.Items, PlaceItem, FindItem, RemoveItem, and Program.ShowRoom.                                                                                                    | ItemTests room membership, identity, duplicate-placement and read-only-view checks passed within the 88/88 xUnit run (2026-12-02); console output showed the Gallery and Archive contents.                                                                                                                                                    | IMPLEMENTED—VERIFIED   | Room item collections are encapsulated and displayed; Archive visibility in the manual run was provided by the carried, illuminated Lamp.                                       |
| AGB-FR-009              | The player can take an item from the current room.                                                                                                               | Player.TryTake and TakeCommand.                                                                                                                                       | TakeTests multi-room transfer, first matching reference and rejected TAKE checks passed within the 88/88 xUnit run (2026-12-02); manual TAKE succeeded for Old Coin, Copper Ring, Lamp and Brass Token.                                                                                                                                       | IMPLEMENTED—VERIFIED   | The first case-insensitive name match in CurrentRoom is transferred by reference.                                                                                               |
| AGB-FR-010              | The player can carry multiple items and view inventory.                                                                                                          | Player.Inventory, InventoryCommand, and Program.ShowInventory.                                                                                                        | Multi-item transfer and retained read-only-view tests passed within the 88/88 xUnit run (2026-12-02); manual INVENTORY showed an initially empty inventory and four carried items in take order.                                                                                                                                              | IMPLEMENTED—VERIFIED   | Inventory preserves take order and exposes a live read-only view.                                                                                                               |
| AGB-FR-011              | The player can drop a carried item into the current room.                                                                                                        | Player.TryDrop and DropCommand.                                                                                                                                       | TakeTests drop/travel/retake and rejected DROP checks passed within the 88/88 xUnit run (2026-12-02); manual output showed Old Coin in Archive after DROP, still present after leaving and returning, then successfully retaken.                                                                                                              | IMPLEMENTED—VERIFIED   | DROP places the original reference in the current room and removes that inventory entry.                                                                                        |
| AGB-FR-012              | A player may use carried Items that support USE.                                                                                                                 | Item.TryUse, UseCommand.Execute, and Player inventory selection.                                                                                                      | Lesson 09 virtual-use and command scenarios are specified as expected.                                                                                                                                                                                                                                                                        | IMPLEMENTED—UNVERIFIED | A well-formed USE delegates to the selected carried Item.                                                                                                                       |
| AGB-FR-013              | Lamp toggles, Potion heals only when Wounded and is consumed on success, and Weapon defeats a local Goblin.                                                      | Lamp, Potion and Weapon overrides; Player recovery; local Goblin defeat.                                                                                              | Lesson 09 specifies Lamp, healthy/wounded Potion, Weapon, repeat-use and unavailable-target tests as expected.                                                                                                                                                                                                                                | IMPLEMENTED—UNVERIFIED | Successful Potion use consumes the Potion; unnecessary or unavailable use leaves it unchanged; Weapon use removes the targeted local Goblin. Tests still need observed results. |
| AGB-FR-017              | INTERACT activates supported objects; the Lever enables a passage; repeated interaction has no additional effect.                                                | Lever, Room.PlaceLever, InteractCommand, guarded activation and derived activation status.                                                                            | Lesson 07 specifies direct state tests and console activation/repetition scenarios as expected.                                                                                                                                                                                                                                               | IMPLEMENTED—UNVERIFIED | The Lever is noncollectible and enables a previously unavailable reciprocal passage.                                                                                            |
| AGB-FR-018              | Rooms can contain zero or more creatures.                                                                                                                        | Room.Goblins, PlaceGoblin, and the Workshop Goblin.                                                                                                                   | Original RTM records Goblin placement, registration and visibility tests as passed.                                                                                                                                                                                                                                                           | PARTIAL                | Goblin storage and placement are implemented; broader creature variety remains outside the demonstrated slice.                                                                  |
| AGB-FR-019              | The baseline Goblin guards one designated exit until defeated; creatures can behave differently.                                                                 | Goblin.GuardedDirection, Room.FindGuard, registered Goblin placement, and the distinct Grue hazard.                                                                   | Lesson 08 specifies registered, unplaced, remote and unguarded cases. Lesson 09 adds Weapon defeat and removal, with its tests marked expected.                                                                                                                                                                                               | PARTIAL                | The baseline Goblin guard behavior is implemented, but the available lesson evidence does not establish the full creature scope and Weapon-removal regression as verified.      |
| AGB-FR-020              | A Healthy player attempting the guarded exit becomes Wounded without moving; an already Wounded player is defeated; a defeated Goblin no longer guards the exit. | Player.ReceiveGoblinAttack, Goblin.TryBlockPassage, Goblin.TryDefeat, Weapon use and removal from the Room creature collection.                                       | Original RTM records the build/test run as passed and the health transitions as implemented. Lesson 09 specifies local defeat, remote/unplaced rejection and post-defeat movement tests as expected.                                                                                                                                          | IMPLEMENTED—UNVERIFIED | Wounding/defeat and Weapon removal are described across Lessons 08–09. The complete combined behavior should be re-run and recorded before marking VERIFIED.                    |
| AGB-FR-024 | Death caused by a Goblin or the Grue ends play in defeat. | PlayerHealth, Player.Defeat, Player.IsDefeated, and Program post-command termination after a fatal encounter. | Fatal Goblin and Grue regression tests passed in the current 98/98 xUnit run (2026-12-02); the manual Grue scenario printed the defeat message and terminated the game loop. | IMPLEMENTED—VERIFIED | Current automated regression evidence and the manual Grue defeat scenario confirm termination after defeat. |
| AGB-FR-025 | QUIT ends play voluntarily. | Program.Main handles QUIT before the darkness hazard; NormalizeInput(null) maps end-of-input to QUIT. | Lesson03DarknessGrueTests.QuitAndEndOfInput_AreSafeInDarkness passed in the current 98/98 xUnit run (2026-12-02). Manual run also confirmed QUIT exits normally after the safe retreat. | IMPLEMENTED—VERIFIED | Automated tests cover QUIT and EOF in darkness; the manual console run confirmed voluntary exit. |
| AGB-NFR-001–004         | Provide a text interface, clear feedback, robust input handling, and understandable outcomes for accepted, rejected and interrupted actions.                     | Console command loop and input guards; command feedback; USE success/failure responses; Grue interruption.                                                            | Lesson 01 identifies InputTests, grammar and EOF scenarios. Lesson 09 specifies normal, rejected and interrupted USE outcomes as expected.                                                                                                                                                                                                    | PARTIAL                | The core interface and feedback mechanisms are present, but the full course-level scenarios (including Treasure and Victory) and new Lesson 09 checks remain outstanding.       |
| AGB-NFR-005 | Maintain a buildable, testable cumulative source project and provide execution instructions. | Cumulative source project, xUnit test project, dotnet build, dotnet test and dotnet run instructions. | Original RTM records dotnet build and dotnet test as PASSED for its Lesson 08 evidence. Current cumulative project build passed and dotnet test passed with 98/98 tests (2026-12-02). | PARTIAL | The current cumulative solution builds and passes its 98 automated tests; the complete course-level scope and Lessons 04–06 remain outstanding. |
| AGB-NFR-006 | Provide context-sensitive feedback for representative Grue encounters. | ICommand.DescribeInterruptedAttempt is implemented by each command type; Program invokes the selected command’s description only after the hazard decision. | Lesson03DarknessGrueTests command-specific GO, TAKE, DROP, LOOK and INVENTORY narration passed in the current 98/98 xUnit run (2026-12-02). Manual LOOK interruption displayed the heavy-movement message followed by the Grue defeat message. | IMPLEMENTED—VERIFIED | Narration describes the interrupted attempt and does not claim that the normal action succeeded. |
| AGB-RULE-001            | Every physical item occupies a valid game location.                                                                                                              | Initial dungeon placement plus Room.PlaceItem and Player.TryTake/TryDrop.                                                                                             | Lesson 02 explicitly notes PlaceItem rejects a duplicate reference within one Room but does not enforce uniqueness across different Room instances. The 88/88 passing test run confirms supported TAKE/DROP transfers maintain source/destination membership; it does not establish a global guard against direct cross-room duplicate setup. | PARTIAL                | Supported TAKE/DROP transfers maintain the intended location, but direct setup code can place the same reference in different rooms.                                            |
| AGB-RULE-002            | Taking and dropping transfer items between room and inventory.                                                                                                   | Player.TryTake and Player.TryDrop move the original Item reference; TryDrop removes the selected inventory index.                                                     | TakeTests identity, source/destination membership, rejection and persistence checks passed within the 88/88 xUnit run (2026-12-02); manual DROP/travel/retake sequence also passed.                                                                                                                                                           | IMPLEMENTED—VERIFIED   | No Item is cloned during a successful transfer.                                                                                                                                 |
| AGB-RULE-003            | World state persists until an action changes it.                                                                                                                 | Persistent Player location, reciprocal Room connections, Lever activation, Player health, and persistent Item/Goblin state transitions.                               | Lesson 02 item persistence is verified by TakeTests and the manual Old Coin drop/travel/retake sequence (2026-12-02); broader state persistence across Lessons 07–09 remains outside this verification run.                                                                                                                                   | PARTIAL                | Item-location persistence is verified for Lesson 02; the full cross-feature world-state rule remains broader and is not fully verified.                                         |
| AGB-RULE-004            | Unsupported actions receive normal explanatory feedback when execution is reached; malformed input is rejected safely.                                           | Command syntax validation, target lookup, and base Item.TryUse fallback.                                                                                              | Lesson 07 specifies malformed INTERACT and unsupported-target checks; Lesson 09 specifies unsupported Item and unavailable target scenarios as expected.                                                                                                                                                                                      | PARTIAL                | The behavior is represented in the command and Item design; full regression evidence is not yet recorded.                                                                       |
| AGB-RULE-005            | Different Items can have different effects and state transitions.                                                                                                | Virtual Item.TryUse with Lamp, Potion and Weapon overrides and a base fallback.                                                                                       | Lesson 09 specifies polymorphic dispatch, repeat-use and state-transition tests as expected.                                                                                                                                                                                                                                                  | IMPLEMENTED—UNVERIFIED | The polymorphic implementation is described; run the new tests before upgrading the status.                                                                                     |

## 4. Lesson coverage and outstanding source review

| Lesson                                         | Source available for this update? | Contribution represented in this RTM                                                                          | Follow-up                                                                                                                                                                                                                                                                          |
|:-----------------------------------------------|:----------------------------------|:--------------------------------------------------------------------------------------------------------------|:-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| 01 — Dungeon and Player                        | Yes                               | Room graph, Player location and movement, LOOK, command/input handling.                                       | Preserve partial statuses where the lesson itself describes an introductory slice.                                                                                                                                                                                                 |
| 02 — Items, Take, Drop, and Inventory (v3.1.2) | Yes                               | AGB-FR-008–011 and AGB-RULE-001–003; Item identity, Room.Items, Player.Inventory, TAKE, DROP and persistence. | Corrective package verified on 2026-12-02: build passed; 88/88 tests passed; all five prescribed Lesson 02 manual scenarios passed, including positive transfers, DROP/travel/retake, case-insensitive multiword names, and rejected/malformed commands with unchanged room state. |
| 03 — State, Darkness, and the Grue (v4.4.2) | Yes | AGB-FR-005, AGB-FR-006, AGB-FR-024–025 and AGB-NFR-006; Room.IsLit, dark-room concealment, Player.ReturnDirection, syntax-before-hazard ordering, command-specific Grue narration, safe retreat, QUIT and EOF. | Lesson 03 implementation and targeted regression tests verified on 2026-12-02: dotnet build passed, 98/98 xUnit tests passed, and manual dark-room concealment, safe retreat, fatal Grue interruption, and syntax-before-hazard rejection passed. |
| 04 — Command Refactoring (v3.2.0)             | Yes                               | AGB-FR-001–006, AGB-FR-008–011, AGB-FR-024–025, AGB-NFR-001–003, AGB-NFR-005–006 and AGB-RULE-001–003; ICommand contract, five gameplay command objects, interface lookup/dispatch, command-specific interruption narration, centralized Grue rule and Program-owned QUIT. | Implementation and focused regression tests added on 2026-12-02. Build, automated tests and manual scenarios remain pending execution in a .NET 10 environment; no pass is claimed for this lesson. |
| 05                                             | No                                | Not mapped.                                                                                                   | Add its GDD references, implementation and evidence when the lesson source is available.                                                                                                                                                                                           |
| 06                                             | No                                | Not mapped. Lesson 07 identifies Lesson 06 v3.2.0 as its inherited baseline and describes the Iron Door.      | Add the original Lesson 06 traceability details and evidence when the lesson source is available.                                                                                                                                                                                  |
| 07 — Levers and World-State                    | Yes                               | Lever, INTERACT, dynamic reciprocal passage, visibility and Grue integration.                                 | Execute the lesson’s expected tests and manual scenarios; record observed outcomes.                                                                                                                                                                                                |
| 08 — Goblins                                   | Yes                               | Goblin placement/guarding, Player health transitions, fatal encounter, darkness and Grue behavior.            | Retain the existing RTM’s recorded dotnet build and dotnet test pass evidence; complete any remaining partial requirements.                                                                                                                                                        |
| 09 — Potions and Weapons                       | Yes                               | Polymorphic USE, Lamp/Potion/Weapon effects, Potion consumption, Goblin removal.                              | Execute dotnet build, dotnet test and manual scenarios; update UNVERIFIED statuses only from observed results.                                                                                                                                                                     |

## 5. Lesson 02 review, correction, and verification record (2026-12-02)

The uploaded cumulative Lesson 10 project was compared with Lesson 02
v3.1.2. The following source-level corrections and tests are included in
the corrected project package (source package first reviewed under RTM
revision 2.2; this revision 2.3 records the completed manual
verification):

- `Item` rejects null, empty, and whitespace-only names with
  `ArgumentException`.
- `Player.TryDrop` selects the first case-insensitive name match, places
  that exact object in the current room, and removes the matching
  inventory index with `RemoveAt`.
- `Room.Cs` was renamed to the standard `Room.cs` filename.
- `ItemTests` now covers invalid names, case-insensitive lookup, and
  read-only collection removal attempts.
- `TakeTests.cs` was added with the lesson’s multi-room TAKE,
  duplicate-name identity, DROP/travel/retake, rejected-request, and
  retained-read-only-view scenarios.
- The existing cumulative Lesson 07–10 implementation and command
  architecture were otherwise preserved.

Verification evidence supplied by the user on 2026-12-02 (corrected
project root, .NET 10.0.11):

- `dotnet build`: PASSED. Both `AdventureGame` and `AdventureGame.Tests`
  built successfully for `net10.0`.
- `dotnet test`: PASSED. xUnit summary: 88 total, 88 succeeded, 0
  failed, 0 skipped.
- `dotnet run --project src/AdventureGame`: the manual positive-flow
  transcript showed an initially empty inventory; Gallery items;
  successful lower-case, multiword TAKE commands; four carried items in
  inventory order; DROP of Old Coin into Archive; persistence after
  travelling SOUTH and NORTH; and successful retake with Old Coin
  appended to the inventory. The carried Lamp kept the Archive visible.
- Manual positive-flow scenario PASSED: a fresh game began with an empty
  inventory; the player moved to Gallery, collected Old Coin, Copper
  Ring and Lamp using lower-case multiword commands, used the Lamp,
  moved to Archive, collected Brass Token, and viewed all four carried
  items in take order. The player dropped Old Coin in Archive, travelled
  SOUTH and NORTH, confirmed the coin remained in Archive, retook it,
  and confirmed it was appended to the inventory.
- Manual rejected/malformed-command scenario PASSED in a fresh game:
  `TAKE Old Coin` (not present in Entrance), `DROP Old Coin` (not
  carried), `TAKE`, `DROP`, `INVENTORY NOW`, `GO UP`, and `LOOK NOW`
  were all rejected with explanatory feedback. A final `LOOK` showed
  Entrance still empty, confirming the rejected attempts did not change
  its item state.
- These transcripts collectively cover all five Lesson 02 manual
  scenarios: empty/visible contents; carrying multiple items;
  drop/travel/retake; rejected item and malformed command requests; and
  case-insensitive multiword item names.
- Accordingly, AGB-FR-008–011 and AGB-RULE-002 remain
  `IMPLEMENTED—VERIFIED`; AGB-RULE-001 and AGB-RULE-003 remain `PARTIAL`
  for the scope limitations recorded in the matrix. Lesson 02
  verification is complete within the documented lesson scope; this does
  not certify all cumulative lessons.

## 6. Verification record carried forward from the original RTM

The original RTM.MD supplied with the project records the following
Lesson 08 evidence:

- dotnet build: PASSED.
- dotnet test: PASSED.
- Previous lesson functionality preserved.
- PlayerHealth replaces PlayerCondition.
- Fatal encounters use a unified defeat state.
- Weapon, Potion and Treasure functionality preserved.

These are retained as evidence already recorded in the source RTM. They
are not treated as proof that Lesson 09’s newly specified tests or
manual scenarios have been executed.

## 7. Next verification actions

1.  Lesson 02 manual verification is complete: all five prescribed
    scenarios passed on 2026-12-02.
2.  Lesson 03 verification is complete: `dotnet build` passed;
    `dotnet test` passed (98/98); manual dark-room concealment, safe
    `GO SOUTH` retreat, fatal `LOOK`/Grue encounter, and `LOOK EXTRA`
    syntax rejection passed on 2026-12-02.
3.  Run Lesson 07’s Lever activation, repeated interaction, reciprocal
    traversal and Grue-precedence scenarios.
4.  Run Lesson 08’s Goblin placement, first/repeated guarded movement,
    retreat and fatal encounter scenarios.
5.  Run Lesson 09’s Lamp, healthy/wounded Potion, Weapon defeat,
    unavailable target, repeat-use and Grue-precedence scenarios.
6.  Run Lesson 04's `dotnet build`, `dotnet test`, and prescribed
    manual scenarios on the new `lesson-04` branch. Record observed
    results before changing its verification status.
7.  Obtain Lessons 05–06 and add their explicit GDD mappings without
    guessing.
8.  Update each status only when its complete requirement scope has
    supporting evidence; keep PARTIAL where broader game/course
    requirements remain unfinished.

## 8. Lesson 03 source review and verification record (2026-12-02)

The official Lesson 03 — State, Darkness, and the Grue v4.4.2 source is
now available. The cumulative Lesson 10 project already contains the
Lesson 03 behavior, evolved by later lessons:

- `Room.IsLit` is immutable per Room instance. The two-argument
  constructor delegates to the three-argument overload with `isLit=true`;
  Archive is created with `isLit=false`.
- `Program.ShowRoom` checks `Program.HasLight` before printing the room
  description, exits, items, mechanisms, creatures or container. This
  preserves the same Room and Item instances while concealing their
  display when no light is active. Later Lamp behavior intentionally
  extends the original no-Lamp darkness rule.
- `Player.ReturnDirection` is privately set and updated only after a
  successful movement transition. Failed directions, missing exits,
  closed doors and blocked passages do not overwrite it.
- The later `ICommand` architecture preserves the lesson’s three phases:
  `FindCommand`/`HasValidArguments` performs syntax validation;
  `Program.Main` applies the command-start Grue hazard;
  `ICommand.Execute` performs the normal operation only if the attempt
  was not interrupted. `QUIT` is handled before the hazard, and EOF is
  normalized to `QUIT`.
- Command-specific Grue narration is supplied by
  `ICommand.DescribeInterruptedAttempt` implementations rather than a
  single Program helper. This is a later architectural refactoring of
  the lesson’s narrative responsibility, not a loss of the behavior.
- `Lesson03DarknessGrueTests.cs` adds direct console-level coverage for
  dark-room concealment, fatal well-formed core commands, syntax
  rejection before the hazard (including incomplete TAKE/DROP and QUIT
  with an extra argument), safe return through the actual entry exit,
  QUIT and EOF. The existing cumulative project also contains
  `DarknessStateTests` and `GrueCommandTests` for state, Lamp and later
  command integration.

Verification evidence supplied by the user on 2026-12-02 from the
cumulative project root (`AdventureGame1-lesson-10`, .NET 10.0.11):

- `dotnet build`: PASSED. Both `AdventureGame` and
  `AdventureGame.Tests` built successfully for `net10.0`.
- `dotnet test`: PASSED. xUnit summary: 98 total, 98 succeeded,
  0 failed, 0 skipped.
- Manual dark-room concealment and safe retreat PASSED: `GO EAST`,
  `GO NORTH` entered Archive and displayed only “It is dark. You cannot
  see the room or its contents.”; `GO SOUTH` returned safely to Gallery.
- Manual Grue defeat PASSED in a fresh run: after `GO EAST`, `GO NORTH`,
  `LOOK`, the game displayed “A heavy movement in the darkness
  interrupts your thoughts.” and “A Grue devours you. You have been
  defeated.”, then ended the game loop.
- Manual syntax-before-hazard check PASSED in a fresh run: after entering
  Archive, `LOOK EXTRA` displayed “LOOK takes no arguments.” and returned
  to the prompt without triggering the Grue.
- Manual `QUIT` after the safe retreat exited normally. The 98/98
  automated run includes the targeted test for QUIT and EOF in darkness,
  as well as the broader GO, TAKE, DROP, LOOK and INVENTORY Grue scenarios.
- Accordingly, AGB-FR-005, AGB-FR-006, AGB-FR-024, AGB-FR-025 and
  AGB-NFR-006 are now `IMPLEMENTED—VERIFIED` based on the current
  automated run and the manual observations above. This verification is
  scoped to the mapped Lesson 03 requirements; it does not certify the
  unverified Lesson 07 or Lesson 09 requirements.
- The uploaded project archive contains no `.git` directory or remote
  configuration. The source project was tested locally; the integration
  into the existing GitHub repository is recorded in its own commit.


## 9. Lesson 04 source review and implementation record (2026-12-02)

The uploaded Lesson 04 — Command Refactoring v3.2.0 was compared with
the cumulative GitHub baseline. The baseline already contained the five
gameplay command classes, the `ICommand` contract, interface-based
lookup and dispatch, and command-specific interrupted-attempt narration.
The integration aligns the existing architecture with the lesson rather
than duplicating or replacing later command functionality.

Changes committed on the new `lesson-04` branch:

- `ICommand` retains the shared gameplay-command contract and owns the
  GO, LOOK, TAKE, DROP and INVENTORY constants. `QUIT` remains a
  session-level constant owned by `Program`.
- `Program` uses its existing static imports of `ICommand` and
  `Room` for gameplay verbs and cardinal directions. Duplicate
  Program-level constants for those five verbs and four directions
  have been removed.
- The existing `IReadOnlyList<ICommand>`, `FindCommand`, per-command
  syntax validation, central Grue decision, safe-retreat rule,
  Lamp-reactivation exception, defeat handling, victory handling and
  normal `selected.Execute` dispatch remain intact.
- The later USE, OPEN and INTERACT command implementations remain in
  the command collection. Door, Lever, Goblin, Potion, Weapon and
  Treasure functionality has not been replaced.
- `CommandDispatchTests` now imports interface and Room constants
  directly. Tests that used Program's duplicated direction constants
  now refer to `Room` constants.
- `GrueCommandTests` adds the Lesson 04 narration/suppressed-effects
  test for GO, INVENTORY and TAKE, and the unknown-verb-in-darkness
  rejection followed by safe retreat.
- Existing Lesson 02 and Lesson 03 verification records and the prior
  98/98 test evidence are preserved as historical evidence for those
  earlier updates; they are not presented as a current Lesson 04 run.

Verification limitation:

- The current execution environment does not have the .NET SDK
  installed. Consequently, `dotnet build`, `dotnet test`, and the
  Lesson 04 manual console scenarios have not been executed here.
- No build or test pass is claimed for this Lesson 04 commit.
- Lesson 04 verification remains pending. Run the commands and
  scenarios in the lesson guide from the repository root before treating
  this lesson's changes as verified.

The Lesson 04 acceptance scope is behavior-preserving command
refactoring: five gameplay commands implement `ICommand`; command
lookup and normal execution use interface references; command-specific
Grue narration is polymorphic; `Program` retains centralized hazard
coordination and voluntary `QUIT`; and Player/Room continue to own
domain state and invariants.

Document note: This revision preserves all earlier lesson records,
adds the Lesson 04 source mapping and compatibility-preserving
refactoring record, and explicitly leaves Lesson 04 verification
pending until an actual .NET 10 build, test run and manual review are
recorded.
