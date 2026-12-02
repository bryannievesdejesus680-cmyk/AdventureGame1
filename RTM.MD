Adventure Game — Requirements Traceability Matrix (RTM)
Document: RTM
Revision: 2.0 — Consolidated working update
Updated: 2026-12-02
Project: COMP2400 — Adventure Game
1. Purpose and scope
This document consolidates the requirement contributions and verification evidence that can be traced to the Adventure Game lesson materials currently available:
- Lesson 01 — Dungeon and Player (v2.0.1)
- Lesson 07 — Levers and World-State (v3.5.0)
- Lesson 08 — Goblins (v3.8.0)
- Lesson 09 — Potions and Weapons (v1.7.1)
Source coverage limitation: Lesson documents 02–06 were not present among the files available for this update. Their requirement mappings are therefore not inferred or fabricated. The requirements below are the ones explicitly referenced by the available lesson materials and the original RTM. This is a consolidated working RTM, not yet a claim that every GDD requirement has been assessed.
2. Status definitions
Status	Meaning
IMPLEMENTED—VERIFIED	The implementation is described and the RTM records completed verification evidence, such as tests passing.
IMPLEMENTED—UNVERIFIED	The implementation and verification scenarios are specified, but the available lesson evidence does not record those checks as executed and passed.
PARTIAL	Only part of the requirement's scope is implemented, or broader game/course coverage remains outstanding.


Evidence rule: An expected test result or a prescribed command is not treated as an observed pass. Lesson 09 explicitly says its tests and transcripts are expected and that compilation, automated tests, and gameplay observations were not claimed as executed in that lesson.
3. Consolidated requirements traceability matrix
Requirement / Reference	Required behavior / constraint	Implementation / Artifact	Verification / Evidence	Status	Notes
AGB-FR-001	The dungeon contains multiple interconnected rooms.	Lesson 01: Room objects and reciprocal Connect graph. Lesson 07: Workshop and Lever-enabled Storage–Workshop connection.	Lesson 01: RoomTests and RoomConnectionTests are identified. Lesson 07: initial-null, reciprocal-identity, before/after movement checks are specified as expected.	IMPLEMENTED—UNVERIFIED	Three-room foundation expanded by later rooms and a persistent, dynamically enabled passage. Lesson 07 evidence remains expected rather than observed.
AGB-FR-002	Describe a visible room when entered or inspected.	Program.ShowRoom, room descriptions on movement and LOOK, and Player-aware room display. Later lessons add visible room contents such as Levers, Items and creatures.	Lesson 01 manual LOOK and movement scenarios; Lesson 07 visible Storage / dark Archive checks are specified.	PARTIAL	The introductory room-description slice is present; the available evidence does not establish the complete visibility/display scope as fully verified.
AGB-FR-003	Move through an available exit with GO <direction>.	Player.TryMove, GoCommand, reciprocal Room connections; Door- and Goblin-aware movement; movement after Weapon defeats the Goblin.	Original RTM records blocked movement and wounded-retreat tests as passed. Lesson 09 post-defeat traversal scenario is specified as expected.	IMPLEMENTED—VERIFIED	Verified movement behavior is recorded in the original RTM; the new Lesson 09 end-to-end sequence remains unverified.
AGB-FR-004	Reject unavailable movement and retain the current room.	Player.TryMove; missing-neighbor and invalid-direction handling; guarded movement preserves CurrentRoom and ReturnDirection.	Original RTM records blocked movement and wounded-retreat tests as passed. Lesson 01 also specifies accepted/rejected movement tests.	IMPLEMENTED—VERIFIED	Preserve the distinction between an absent exit and a present exit blocked by a Door or Goblin.
AGB-FR-005	Conceal room descriptions and contents when the room is not visible.	Player-aware Program.ShowRoom and illumination checks; dark-room contents remain concealed.	Original RTM records dark-room visibility tests as passed; Lesson 08 identifies dark-room visibility regression tests.	IMPLEMENTED—VERIFIED	The recorded evidence covers concealment of room contents in darkness.
AGB-FR-006	Apply the Grue hazard to well-formed unsafe commands before normal command execution.	Central command-start Grue check; command syntax validation precedes the hazard; normal command execution follows only when safe.	Original RTM records Grue regression tests as passed. Lesson 09 specifies unsafe USE and Lamp exception scenarios, but does not claim those new tests were executed.	IMPLEMENTED—VERIFIED	Existing Grue behavior is recorded as verified. Lesson 09's additional USE regression scenarios still need execution evidence.
AGB-FR-007	A carried Lamp controls illumination.	Lamp behavior and Program.HasLight; Lamp-specific TryUse override and safe illumination reactivation behavior.	Lesson 09 specifies Lamp toggle, possession, multiple-light and darkness regression tests as expected.	IMPLEMENTED—UNVERIFIED	The implementation is described; the available Lesson 09 document does not record its new tests as executed.
AGB-FR-009–011	Support Item placement, taking, carrying and dropping through Room and Player inventory.	Room Item placement; Player inventory and TAKE/DROP behavior; Potion consumption removes the exact Potion reference while ordinary Items remain carried.	Lesson 09 specifies Item transfer, Potion identity/consumption and Weapon retention assertions as expected.	IMPLEMENTED—UNVERIFIED	Keep these references grouped as in Lesson 09; the new verification cases remain unexecuted in the available evidence.
AGB-FR-012	A player may use carried Items that support USE.	Item.TryUse, UseCommand.Execute, and Player inventory selection.	Lesson 09 virtual-use and command scenarios are specified as expected.	IMPLEMENTED—UNVERIFIED	A well-formed USE delegates to the selected carried Item.
AGB-FR-013	Lamp toggles, Potion heals only when Wounded and is consumed on success, and Weapon defeats a local Goblin.	Lamp, Potion and Weapon overrides; Player recovery; local Goblin defeat.	Lesson 09 specifies Lamp, healthy/wounded Potion, Weapon, repeat-use and unavailable-target tests as expected.	IMPLEMENTED—UNVERIFIED	Successful Potion use consumes the Potion; unnecessary or unavailable use leaves it unchanged; Weapon use removes the targeted local Goblin. Tests still need observed results.
AGB-FR-017	INTERACT activates supported objects; the Lever enables a passage; repeated interaction has no additional effect.	Lever, Room.PlaceLever, InteractCommand, guarded activation and derived activation status.	Lesson 07 specifies direct state tests and console activation/repetition scenarios as expected.	IMPLEMENTED—UNVERIFIED	The Lever is noncollectible and enables a previously unavailable reciprocal passage.
AGB-FR-018	Rooms can contain zero or more creatures.	Room.Goblins, PlaceGoblin, and the Workshop Goblin.	Original RTM records Goblin placement, registration and visibility tests as passed.	PARTIAL	Goblin storage and placement are implemented; broader creature variety remains outside the demonstrated slice.
AGB-FR-019	The baseline Goblin guards one designated exit until defeated; creatures can behave differently.	Goblin.GuardedDirection, Room.FindGuard, registered Goblin placement, and the distinct Grue hazard.	Lesson 08 specifies registered, unplaced, remote and unguarded cases. Lesson 09 adds Weapon defeat and removal, with its tests marked expected.	PARTIAL	The baseline Goblin guard behavior is implemented, but the available lesson evidence does not establish the full creature scope and Weapon-removal regression as verified.
AGB-FR-020	A Healthy player attempting the guarded exit becomes Wounded without moving; an already Wounded player is defeated; a defeated Goblin no longer guards the exit.	Player.ReceiveGoblinAttack, Goblin.TryBlockPassage, Goblin.TryDefeat, Weapon use and removal from the Room creature collection.	Original RTM records the build/test run as passed and the health transitions as implemented. Lesson 09 specifies local defeat, remote/unplaced rejection and post-defeat movement tests as expected.	IMPLEMENTED—UNVERIFIED	Wounding/defeat and Weapon removal are described across Lessons 08–09. The complete combined behavior should be re-run and recorded before marking VERIFIED.
AGB-FR-024	Death caused by a Goblin or the Grue ends play in defeat.	PlayerHealth, Player.Defeat, Player.IsDefeated, and Program post-command termination.	Original RTM records fatal Goblin and inherited Grue regression tests as passed.	IMPLEMENTED—VERIFIED	Retain the recorded fatal-encounter verification.
AGB-NFR-001–004	Provide a text interface, clear feedback, robust input handling, and understandable outcomes for accepted, rejected and interrupted actions.	Console command loop and input guards; command feedback; USE success/failure responses; Grue interruption.	Lesson 01 identifies InputTests, grammar and EOF scenarios. Lesson 09 specifies normal, rejected and interrupted USE outcomes as expected.	PARTIAL	The core interface and feedback mechanisms are present, but the full course-level scenarios (including Treasure and Victory) and new Lesson 09 checks remain outstanding.
AGB-NFR-005	Maintain a buildable, testable cumulative source project and provide execution instructions.	Cumulative source project, xUnit test project, dotnet build, dotnet test and dotnet run instructions.	Original RTM records dotnet build and dotnet test as PASSED for its Lesson 08 evidence. Lesson 09 says its prescribed build/test commands were not executed in that lesson.	PARTIAL	A prior passing build/test record is retained, but final repository delivery and a current cumulative verification remain course-end work.
AGB-NFR-006	Provide suitable feedback for the darkness / Grue interruption behavior.	Central Grue interruption and related command feedback.	Original RTM records dark-room visibility and Grue regression tests as passed; Lessons 07–08 specify the interruption scenarios.	IMPLEMENTED—VERIFIED	Keep separate from the broader command-feedback requirements.
AGB-RULE-001–002	Keep physical object placement and Item transfers coherent across Room and Player inventory.	Guarded Room placement; Lever placement; TAKE/DROP and exact-reference Potion consumption.	Lesson 07 specifies placement and duplicate-name checks; Lesson 09 specifies Item identity and transfer assertions. These new checks are expected, not reported as executed.	IMPLEMENTED—UNVERIFIED	Object placement and transfer behavior are described; the consolidated regression evidence still needs to be recorded.
AGB-RULE-003	World state persists until an action changes it.	Persistent Player location, reciprocal Room connections, Lever activation, Player health, and persistent Item/Goblin state transitions.	Lesson 01 specifies room-identity tests; Lesson 07 specifies persistent connection and repeated-interaction checks; Lesson 08 records state tests; Lesson 09 specifies Potion/Goblin state tests.	PARTIAL	The individual state mechanisms exist, but the broad rule spans the complete game and not all cumulative evidence is verified.
AGB-RULE-004	Unsupported actions receive normal explanatory feedback when execution is reached; malformed input is rejected safely.	Command syntax validation, target lookup, and base Item.TryUse fallback.	Lesson 07 specifies malformed INTERACT and unsupported-target checks; Lesson 09 specifies unsupported Item and unavailable target scenarios as expected.	PARTIAL	The behavior is represented in the command and Item design; full regression evidence is not yet recorded.
AGB-RULE-005	Different Items can have different effects and state transitions.	Virtual Item.TryUse with Lamp, Potion and Weapon overrides and a base fallback.	Lesson 09 specifies polymorphic dispatch, repeat-use and state-transition tests as expected.	IMPLEMENTED—UNVERIFIED	The polymorphic implementation is described; run the new tests before upgrading the status.


4. Lesson coverage and outstanding source review
Lesson	Source available for this update?	Contribution represented in this RTM	Follow-up
01 — Dungeon and Player	Yes	Room graph, Player location and movement, LOOK, command/input handling.	Preserve partial statuses where the lesson itself describes an introductory slice.
02	No	Not mapped.	Add its GDD references, implementation and evidence when the lesson source is available.
03	No	Not mapped.	Add its GDD references, implementation and evidence when the lesson source is available.
04	No	Not mapped.	Add its GDD references, implementation and evidence when the lesson source is available.
05	No	Not mapped.	Add its GDD references, implementation and evidence when the lesson source is available.
06	No	Not mapped. Lesson 07 identifies Lesson 06 v3.2.0 as its inherited baseline and describes the Iron Door.	Add the original Lesson 06 traceability details and evidence when the lesson source is available.
07 — Levers and World-State	Yes	Lever, INTERACT, dynamic reciprocal passage, visibility and Grue integration.	Execute the lesson's expected tests and manual scenarios; record observed outcomes.
08 — Goblins	Yes	Goblin placement/guarding, Player health transitions, fatal encounter, darkness and Grue behavior.	Retain the existing RTM's recorded dotnet build and dotnet test pass evidence; complete any remaining partial requirements.
09 — Potions and Weapons	Yes	Polymorphic USE, Lamp/Potion/Weapon effects, Potion consumption, Goblin removal.	Execute dotnet build, dotnet test and manual scenarios; update UNVERIFIED statuses only from observed results.


5. Verification record carried forward from the original RTM
The original RTM.MD supplied with the project records the following Lesson 08 evidence:
- dotnet build: PASSED.
- dotnet test: PASSED.
- Previous lesson functionality preserved.
- PlayerHealth replaces PlayerCondition.
- Fatal encounters use a unified defeat state.
- Weapon, Potion and Treasure functionality preserved.
These are retained as evidence already recorded in the source RTM. They are not treated as proof that Lesson 09's newly specified tests or manual scenarios have been executed.
6. Next verification actions
1. Obtain Lessons 02–06 and add their explicit GDD mappings without guessing.
2. Run dotnet build from the current cumulative solution root and record the actual result and date.
3. Run dotnet test and record the actual result, including any failing test names.
4. Run Lesson 07's Lever activation, repeated interaction, reciprocal traversal and Grue-precedence scenarios.
5. Run Lesson 08's Goblin placement, first/repeated guarded movement, retreat and fatal encounter scenarios.
6. Run Lesson 09's Lamp, healthy/wounded Potion, Weapon defeat, unavailable target, repeat-use and Grue-precedence scenarios.
7. Update each status only when its complete requirement scope has supporting evidence; keep PARTIAL where broader game/course requirements remain unfinished.
Document note: This revision preserves the original Lesson 08 verification record, adds the traceability supported by Lessons 01, 07 and 09, consolidates duplicate requirement references, and explicitly separates implemented behavior from verified behavior.
