Adventure Game — Requirements Traceability Matrix (RTM)
Document: RTM

Revision: 10.2 — Capstone clarifications, README.MD naming, Lesson 10 v1.8.0 and post-sync verification recorded

Updated: 2026-12-03

Project: COMP2400 — Adventure Game
1. Purpose and scope
This document consolidates the requirement contributions and verification evidence that can be traced to the Adventure Game lesson materials currently available:
- Lesson 01 — Dungeon and Player (v2.0.1)
- Lesson 02 — Items, Take, Drop, and Inventory (v3.1.2)
- Lesson 03 — State, Darkness, and the Grue (v4.4.2)
- Lesson 04 — Command Refactoring (v3.2.0)
- Lesson 05 — Lamp (v3.4.2)
- Lesson 06 — Doors, Keys, and Locks (v3.2.1)
- Lesson 07 — Levers and World-State (v3.5.0)
- Lesson 08 — Goblins (v3.8.0)
- Lesson 09 — Potions and Weapons (v1.7.1)
- Lesson 10 — Treasure Chests and Victory (v1.8.0)
- Capstone — Instructions (v1.2.3; revision 2026.11.30.1)
Source coverage limitation: Lessons 01–10 are represented using the available lesson documents and the cumulative `lesson-10` branch. The Capstone instructions are tracked separately from the Game Bible requirements. This is a consolidated working RTM; a verified requirement status does not imply that the final graded videos have been recorded or submitted.
2. Status definitions
Status	Meaning
IMPLEMENTED—VERIFIED	The implementation is described and the RTM records completed verification evidence, such as tests passing.
IMPLEMENTED—UNVERIFIED	The implementation and verification scenarios are specified, but the available lesson evidence does not record those checks as executed and passed.
PARTIAL	Only part of the requirement’s scope is implemented, or broader game/course coverage remains outstanding.


Evidence rule: An expected test result or prescribed command is not treated as an observed pass. Manual gameplay observations supplied on 2026-12-02 and 2026-12-03 are recorded in Sections 11 and 14; Lesson 06 post-merge verification is in Section 16; Lesson 07 review is in Section 17; the 104/104 cumulative test run and in-session persistence checks in Section 18 are historical; README/buildability evidence is in Section 19; Lesson 08 reconciliation is in Section 20; Lesson 10 v1.8.0 source/test reconciliation is in Section 21; Capstone requirements and delivery status are in Section 22; post-sync build/test confirmation is in Section 23; and the user's latest Capstone clarifications plus the verified README.MD rename are in Section 24. Manual observations are not represented as automated test results. Earlier test totals in Sections 12, 14, 16 and 18 remain historical; Section 23 records the user's confirmation that `dotnet build` and `dotnet test` passed after synchronizing the current branch, but the exact xUnit total was not supplied and is not inferred. No new build/test execution or manual gameplay is claimed for this documentation-only update. Where a later dated section updates an earlier status, the later record is current; earlier sections retain their historical, contemporaneous observations.
3. Consolidated requirements traceability matrix
Requirement / Reference	Required behavior / constraint	Implementation / Artifact	Verification / Evidence	Status	Notes
AGB-FR-001	The dungeon contains multiple interconnected rooms.	Lesson 01: Room objects and reciprocal Connect graph. Lesson 07: Workshop and Lever-enabled Storage–Workshop connection.	Post-merge xUnit run (2026-12-03; Section 16) includes LeverTests.Activation_ConnectsOriginalRoomsOnceAndAllowsRoundTrip: the test checks initially absent exits, reciprocal Room references, movement through the new passage in both directions, and unchanged Player location during activation. The cumulative manual route also traversed the Lever-enabled passage (Section 11.4).	IMPLEMENTED—VERIFIED	The cumulative dungeon contains multiple interconnected rooms; the Lever-enabled Storage–Workshop connection is created reciprocally and traversed in both directions.
AGB-FR-002	Describe a visible room when entered or inspected.	Program.ShowRoom displays the room description, exits, collectible Items, Door states, registered interactive mechanisms through Room.Interactables, Goblins and Treasure Chest state when visible; the dark-room guard returns before revealing contents.	Manual room-entry/LOOK and contents observations across Sections 11.1–11.5; LeverTests.DisplayAndInventory_UseCorrectObjectCategories verifies mechanism display; TreasureChestTests.Chest_IsHiddenInUnlitRoomAndDoesNotEnterItemCollection and GoblinTests.UnlitRoom_ConcealsRegisteredGoblinFromPlayerDisplay verify hidden contents in darkness; Treasure_OpeningWithoutTakeDoesNotWin verifies released Treasure appears after LOOK.	IMPLEMENTED—VERIFIED	Visible room descriptions and contents are displayed; interactive mechanisms use the shared IInteractable collection, and the dark-room visibility boundary is tested.
AGB-FR-003	Move through an available exit with GO .	Player.TryMove, GoCommand, reciprocal Room connections; Door- and Goblin-aware movement; movement after Weapon defeats the Goblin.	Original RTM records blocked movement and wounded-retreat tests as passed. Manual cumulative run (2026-12-02): after Lever activation, GO NORTH entered Workshop; after Weapon defeated the Goblin, GO EAST entered Inner Hall; the player then reached the Treasure Chest and recovered the Treasure.	IMPLEMENTED—VERIFIED	The cumulative manual route confirms traversal through the dynamically enabled passage and the route opened by defeating the Goblin.
AGB-FR-004	Reject unavailable movement and retain the current room.	Player.TryMove; missing-neighbor and invalid-direction handling; guarded movement preserves CurrentRoom and ReturnDirection.	Original RTM records blocked movement and wounded-retreat tests as passed. Manual run (2026-12-02): GO ORTH and GO EAS were rejected; GO NORTH in Storage before Lever activation reported no exit and retained Storage; GO EAST while the Goblin was active retained Workshop and applied the Wounded state.	IMPLEMENTED—VERIFIED	Manual checks confirm invalid directions, missing exits and a Goblin-guarded exit do not move the player.
AGB-FR-005	An unlit dark room conceals its normal description and contents.	Room.IsLit; Program.HasLight and Program.ShowRoom; Player-aware visibility for Items, Goblins and Treasure Chest.	DarknessStateTests and LampTests; GoblinTests.UnlitRoom_ConcealsRegisteredGoblinFromPlayerDisplay; TreasureChestTests.Chest_IsHiddenInUnlitRoomAndDoesNotEnterItemCollection; manual Archive/Lamp observations in Section 11.1. The cumulative 104/104 run is recorded in Section 18.	IMPLEMENTED—VERIFIED	Dark-room concealment includes the newly added Chest display; an active Lamp reveals the room without changing its identity.
AGB-FR-006	Recognized, well-formed gameplay attempts begun in unlit darkness cause Grue defeat; actual retreat, safe Lamp reactivation and QUIT remain safe.	Program.Main validates syntax before the centralized darkness check; Player.ReturnDirection and the carried-Lamp reactivation exception preserve the specified safe actions.	Existing GrueCommandTests plus Open_UnsafeWellFormedAttemptInDarknessIsInterrupted verify well-formed OPEN interruption and malformed OPEN rejection/retreat; manual USE and OPEN precedence observations are recorded in Sections 14 and 16; latest cumulative run is Section 18 (104/104).	IMPLEMENTED—VERIFIED	Lesson 10 extends the existing Grue rule to OPEN without changing the command-start hazard contract.
AGB-FR-007	A carried Lamp controls illumination.	Lamp behavior and Program.HasLight; Lamp-specific TryUse override and safe illumination reactivation behavior.	Manual run (2026-12-02): the carried Lamp was toggled on/off/on; entering Archive with it on revealed the room; an active Lamp dropped in Archive continued to illuminate the room; after recovery, switch-off and DROP in Gallery, Archive was dark on re-entry (Section 11). The 102/102 xUnit run (2026-12-03; Section 14) passed both GrueCommandTests.DroppedActiveLamp_PreservesLightAndPermitsTakeButNotUncarriedUse and ItemUseTests.Lamp_MultipleActiveLampsKeepRoomLitUntilLastLampIsOff.	IMPLEMENTED—VERIFIED	Carried and dropped active-Lamp illumination, recovery, switch-off and dark re-entry were observed manually; automated coverage verifies the multiple-active-Lamp boundary and dropped-Lamp regression.
AGB-FR-008	A room may contain zero or more collectible items.	Room.Items, PlaceItem, FindItem, RemoveItem, and Program.ShowRoom.	ItemTests room membership, identity, duplicate-placement and read-only-view checks passed within the 88/88 xUnit run (2026-12-02); console output showed the Gallery and Archive contents.	IMPLEMENTED—VERIFIED	Room item collections are encapsulated and displayed; Archive visibility in the manual run was provided by the carried, illuminated Lamp.
AGB-FR-009	The player can take an item from the current room.	Player.TryTake and TakeCommand; TreasureChest releases its existing Treasure reference into Room.Items for the inherited TAKE operation.	TakeTests; TreasureChestTests.Chest_OpeningReleasesSameItemOnceAndTakeMovesItToPlayer; GrueCommandTests.Treasure_LockedThenReleasedAndTakenEndsGameInVictory; manual Treasure collection in Section 11.4.	IMPLEMENTED—VERIFIED	TAKE transfers the released Treasure from the current Room to Player inventory without creating a replacement Item.
AGB-FR-010	The player can carry multiple items and view inventory.	Player.Inventory and Program.ShowInventory; the Chest Key remains carried after OPEN and Treasure joins inventory after TAKE.	Multi-item inventory tests and manual inventory observations in Sections 11.3–11.5; TreasureChestTests.Chest_OpeningReleasesSameItemOnceAndTakeMovesItToPlayer asserts that both Key and Treasure remain carried after the transfer.	IMPLEMENTED—VERIFIED	Inventory retains the compatible Chest Key and the same Treasure reference after collection.
AGB-FR-011	The player can drop a carried item into the current room.	Player.TryDrop and DropCommand.	TakeTests drop/travel/retake and rejected DROP checks passed within the 88/88 xUnit run (2026-12-02); manual output showed Old Coin in Archive after DROP, still present after leaving and returning, then successfully retaken.	IMPLEMENTED—VERIFIED	DROP places the original reference in the current room and removes that inventory entry.
AGB-FR-012	A player may use carried Items that support USE.	Item.TryUse, UseCommand.Execute, and Player inventory selection.	Manual run (2026-12-02): USE was successfully dispatched to a carried Lamp, Weapon and Potion; each produced its item-specific behavior. The Potion remained in inventory when unnecessary and was consumed after successful healing (Section 11). Manual acceptance (2026-12-03): a carried Old Coin received the normal unsupported-item response and remained in inventory; an uncarried Lamp was rejected while remaining in Gallery; a carried unsupported item in dark Archive was interrupted by the Grue before fallback (Section 14). Automated fallback and Grue-precedence regressions passed in the 102/102 run.	IMPLEMENTED—VERIFIED	Manual and automated evidence covers supported polymorphic item effects, the base unsupported-item fallback, inventory preservation, uncarried-item rejection and darkness hazard precedence.
AGB-FR-013	Lamp toggles, Potion heals only when Wounded and is consumed on success, and Weapon defeats a local Goblin.	Lamp, Potion and Weapon overrides; Player recovery; local Goblin defeat.	Manual run (2026-12-02): Lamp toggled on/off/on; USE POTION while Healthy returned “You are already Healthy. The Potion is not needed.” and INVENTORY still contained it; a Goblin strike changed the player to Wounded; USE WEAPON defeated the Goblin; USE POTION then restored Healthy status, and the subsequent INVENTORY no longer listed Potion. See Section 11.	IMPLEMENTED—VERIFIED	The three item effects, the healthy-Potion non-consumption case, and successful wounded-Potion consumption were observed manually.
AGB-FR-014	The Treasure Chest begins locked; closed Doors block passage and locked objects require a compatible Key.	Door and TreasureChest guarded state; Room.AttachDoor/PlaceChest; IOpenable implementations.	DoorTests exact-key and closed-passage tests; TreasureChestTests.Chest_BeginsLockedWithContainedTreasureAndRejectsLookalikeKey and Room_RejectsWrongOrDuplicateChestPlacement; manual Door and Chest/Victory routes in Sections 11.2 and 11.4; cumulative 104/104 run in Section 18.	IMPLEMENTED—VERIFIED	Both the Iron Door and Treasure Chest begin in their required locked states and enforce their own compatible Key.
AGB-FR-015	OPEN checks for the compatible carried Key and does not consume it.	ICommand.OPEN, OpenCommand, IOpenable, Door.TryOpen and TreasureChest.TryOpen; Chest compatibility is based on the required Item reference.	DoorTests.TryOpen_RequiresExactCarriedKeyAndDoesNotConsumeIt; TreasureChestTests.Chest_BeginsLockedWithContainedTreasureAndRejectsLookalikeKey, Chest_OpeningReleasesSameItemOnceAndTakeMovesItToPlayer and Room_FindOpenableRetainsIronDoorAndFindsTheChest.	IMPLEMENTED—VERIFIED	The wrong same-name Key is rejected; the correct Key remains in inventory after opening either supported object.
AGB-FR-016	The player can open supported objects; repeating OPEN on an already-open object does not change its state again.	IOpenable is shared by Door and TreasureChest; OpenCommand delegates to the object selected by Room.FindOpenable.	Door state-transition tests; TreasureChestTests.Chest_OpeningReleasesSameItemOnceAndTakeMovesItToPlayer checks repeat OPEN and exactly one release; WorldStatePersistenceTests.OpenedTreasureChest_RemainsOpenAndTreasureRemainsAvailableAfterReturning checks open state after leaving and returning.	IMPLEMENTED—VERIFIED	The existing Door path remains supported while Chest opening releases its contained Item exactly once.
AGB-FR-017	INTERACT activates supported objects; the Lever enables a passage; repeated interaction has no additional effect.	IInteractable; Lever : IInteractable with Name, derived Status and TryInteract delegating to TryActivate; Room.Interactables, PlaceInteractable and FindInteractable; InteractCommand; Program.ShowRoom mechanism display. The Lesson 10 v1.8.0 refactor replaces the earlier dedicated Room.Levers/PlaceLever/FindLever API.	LeverTests.InteractCommand_ValidatesGrammarAndFindsLocalLever, LeverTests.Room_SupportsMultipleNamedLeversWithIndependentEffects, LeverTests.DisplayAndInventory_UseCorrectObjectCategories, GrueCommandTests.Lever_PassageAppearsOnlyAfterInteractionAndPersists and GrueCommandTests.Interact_MalformedIsSafeButWellFormedIsFatalInDarkness cover command syntax/lookup, mechanism display, activation, repeat behavior, reciprocal traversal, persistence and Grue precedence. InteractableTests.Room_RegistersDifferentInteractiveTypesAndDispatchesByCapability verifies that one Room can register a Lever and a different IInteractable implementation and dispatch both through InteractCommand. Current post-sync build/test confirmation is recorded in Section 23.	IMPLEMENTED—VERIFIED	INTERACT dispatches by capability rather than concrete Lever type. Room.Interactables is a read-only mechanism collection, separate from collectible Items and Player inventory.
AGB-FR-018	Rooms can contain zero or more creatures.	Room.Goblins (read-only collection), PlaceGoblin, FindGoblin, FindGuard, and the Workshop Goblin.	The 104/104 xUnit run recorded in Section 18 includes GoblinTests.Placement_RejectsMissingExitAndDuplicateGuard, Placement_AllowsDifferentGuardsOnDistinctExits, and UnplacedGoblin_CannotAttackUntilRegistered. These tests cover empty rooms, validated placement, duplicate-name and duplicate-direction rejection, multiple guards on distinct exits, and read-only collection access.	IMPLEMENTED—VERIFIED	The Room collection supports zero or multiple registered Goblins within the Lesson 08 scope.
AGB-FR-019	The baseline Goblin guards one designated exit until defeated; creatures can behave differently.	Goblin.GuardedDirection, Goblin.IsActive, Goblin.TryBlockPassage, Goblin.TryDefeat, Room.FindGuard, and the distinct command-start Grue hazard.	The 104/104 xUnit run recorded in Section 18 includes GoblinTests.GuardedMovement_WoundsThenDefeatsWithoutMoving, Placement_AllowsDifferentGuardsOnDistinctExits, and UnplacedGoblin_CannotAttackUntilRegistered, plus GrueCommandTests.Goblin_TwoGuardedAttemptsWoundThenEndTheSession and WorldStatePersistenceTests.DefeatedGoblin_RemainsDefeatedAfterLeavingAndReturning. These verify the designated guard, registration, distinct exits, fatal second attack, and removal of the guard behavior after defeat. Manual first-hit and Weapon-defeat behavior is recorded in Section 11.3.	IMPLEMENTED—VERIFIED	The Lesson 08 Goblin guards its registered direction while active; the Grue remains a distinct command-start hazard.
AGB-FR-020	A Healthy player attempting the guarded exit becomes Wounded without moving; an already Wounded player is defeated; a defeated Goblin no longer guards the exit.	Player.Health, Player.ReceiveGoblinAttack, Player.Defeat, Goblin.TryBlockPassage, Goblin.TryDefeat, and the guarded-movement path in Player.TryMove.	The 104/104 xUnit run recorded in Section 18 includes GoblinTests.GuardedMovement_WoundsThenDefeatsWithoutMoving, which verifies the first attack changes Healthy to Wounded and the repeated guarded attempt changes Wounded to Defeated without changing CurrentRoom or ReturnDirection; GoblinTests.WoundedPlayer_CanLeaveThroughUnguardedExit verifies safe retreat; WorldStatePersistenceTests.DefeatedGoblin_RemainsDefeatedAfterLeavingAndReturning verifies the defeated Goblin no longer guards the passage after re-entry. Manual first-hit and Weapon-defeat behavior is recorded in Section 11.3.	IMPLEMENTED—VERIFIED	All three Lesson 08 health and guarded-passage outcomes have automated coverage in the passing cumulative test run.
AGB-FR-021	The dungeon contains a locked Treasure Chest that contains the Treasure.	TreasureChest owns its required Key, locked/open state and contained Treasure; Room.PlaceChest registers it in Inner Hall; Program.Main creates the designated objects.	TreasureChestTests.Chest_BeginsLockedWithContainedTreasureAndRejectsLookalikeKey verifies initial locked/closed state and containment; Room_RejectsWrongOrDuplicateChestPlacement verifies designated-room and single-Chest registration; Lesson 10 commit 940126c5d5ff32a3a971100f6c8b1424aa4a2fda.	IMPLEMENTED—VERIFIED	The Treasure starts inside the locked Chest and is not initially in Room.Items or Player inventory.
AGB-FR-022	The Treasure remains inaccessible until the Chest is successfully opened, then becomes a collectible Room Item.	TreasureChest.TryOpen releases the original contained reference through Room.PlaceItem; Player.TryTake performs the subsequent transfer.	TreasureChestTests.Chest_BeginsLockedWithContainedTreasureAndRejectsLookalikeKey and Chest_OpeningReleasesSameItemOnceAndTakeMovesItToPlayer; GrueCommandTests.Treasure_LockedThenReleasedAndTakenEndsGameInVictory; WorldStatePersistenceTests.OpenedTreasureChest_RemainsOpenAndTreasureRemainsAvailableAfterReturning.	IMPLEMENTED—VERIFIED	Missing/wrong Key and repeated OPEN do not release another Item; successful OPEN exposes the same Treasure reference for TAKE.
AGB-FR-023	The player wins by successfully obtaining the designated Treasure.	Program.Main checks player.Carries(treasure) after command execution and prints Victory before ending the game loop; no separate mutable win flag is used.	TreasureChestTests.VictoryCondition_RequiresTheDesignatedTreasureReference; GrueCommandTests.Treasure_LockedThenReleasedAndTakenEndsGameInVictory and Treasure_OpeningWithoutTakeDoesNotWin; manual end-to-end victory route in Sections 11.4–11.5.	IMPLEMENTED—VERIFIED	Opening the Chest alone is not Victory; carrying the designated Treasure reference is the winning condition.
AGB-FR-024	Death caused by a Goblin or the Grue ends play in defeat.	PlayerHealth, Player.Defeat, Player.IsDefeated, Program post-command termination, and GoCommand fatal-encounter handling.	The 104/104 xUnit run recorded in Section 18 includes GrueCommandTests.Goblin_TwoGuardedAttemptsWoundThenEndTheSession, which verifies that the fatal second Goblin attack ends the session without printing a normal remain-in-room message or processing QUIT, together with the inherited Grue fatal-interruption tests. Manual Grue defeat is also recorded in Section 11.	IMPLEMENTED—VERIFIED	Both Goblin and Grue fatal encounters terminate the active game session.
AGB-FR-025	QUIT ends play voluntarily.	Program.Main handles QUIT before the darkness hazard; NormalizeInput(null) maps end-of-input to QUIT.	Lesson03DarknessGrueTests.QuitAndEndOfInput_AreSafeInDarkness passed in the current 98/98 xUnit run (2026-12-02). Manual run also confirmed QUIT exits normally after the safe retreat.	IMPLEMENTED—VERIFIED	Automated tests cover QUIT and EOF in darkness; the manual console run confirmed voluntary exit.
AGB-NFR-001	The game is playable through a text-based user interface.	Program.Main console loop and text commands.	Manual console gameplay and the end-to-end route recorded in Sections 11.1–11.5; the current project is a console application.	IMPLEMENTED—VERIFIED	The player interacts with the game through the documented text command interface.
AGB-NFR-002	Every player command provides enough feedback to understand its result.	Command Execute methods, Program.Main feedback, ShowRoom and ShowInventory; object-specific success, rejection and interruption messages.	Manual observations in Sections 11.1–11.5 and 14–16; automated command integration tests assert success, failure, locked/open, Grue, Goblin and Victory messages.	IMPLEMENTED—VERIFIED	Representative accepted, rejected, interrupted and terminal outcomes produce explanatory console feedback.
AGB-NFR-003	Invalid commands or invalid action targets do not terminate the program unexpectedly.	NormalizeInput, FindCommand, HasValidArguments, command-specific lookup/guards, Door.TryOpen and TreasureChest.TryOpen.	GrueCommandTests covers unknown verbs, malformed GO/USE/OPEN/INTERACT, unavailable targets and safe retreat; TreasureChestTests covers wrong Keys, unplaced/remote Chests and invalid placement; manual invalid-input checks in Sections 11.4 and 16.	IMPLEMENTED—VERIFIED	Expected terminal outcomes (Grue, fatal Goblin, Victory and QUIT) are distinct from unexpected termination caused by invalid input.
AGB-NFR-004	The submitted game provides repeatable paths that collectively demonstrate the Baseline Demonstration Scenario.	Deterministic initial dungeon setup and command behavior; fresh-game paths documented in Lesson 10 and the Game Bible.	Manual scenarios in Sections 11.1–11.5 collectively cover movement, invalid movement, darkness/Lamp, inventory, Goblin/Wounded, Potion, Weapon, Lever and Treasure/Victory; automated tests cover locked Chest without Key, no-premature-Victory, Grue precedence and safe QUIT/retreat.	IMPLEMENTED—VERIFIED	Different fresh runs are required for mutually exclusive terminal outcomes. The separate Capstone video recording is tracked in Section 22.
AGB-NFR-005	Maintain a buildable, testable cumulative source project and provide execution instructions.	Cumulative C#/.NET 10 source project, xUnit test project, and README.md setup, restore, build, test and run instructions.	README.md documents the .NET 10 SDK prerequisite; cloning/updating the lesson-10 branch; dependency restoration; solution build; full and targeted xUnit test commands; launching the console game; available commands; and repository layout (Section 19). The earlier 104/104 run is historical (Section 18). The user-confirmed post-sync `dotnet build` and `dotnet test` successes on the current branch are recorded in Section 23; the exact current test total was not supplied.	IMPLEMENTED—VERIFIED	The current cumulative source has a user-confirmed successful post-sync build and test run, and README.md provides the steps needed to restore, build, test and run the application.
AGB-NFR-006	Supplementary lesson-level requirement: provide context-sensitive feedback for representative Grue encounters.	ICommand.DescribeInterruptedAttempt is implemented by each command type; Program invokes the selected command's description only after the hazard decision.	Lesson03DarknessGrueTests and the Lesson 05 follow-up Grue tests passed in the 102/102 run recorded in Section 14; the historical 104/104 cumulative run is in Section 18; the latest user-confirmed post-sync `dotnet test` pass is recorded in Section 23. Manual USE and OPEN interruption observations are recorded in Sections 14 and 16.	IMPLEMENTED—VERIFIED	This supplementary entry is not one of AGB-NFR-001–005 in the cited Game Bible; it preserves the additional lesson-level Grue narration requirement.
AGB-RULE-001	Every physical game object occupies one valid game location.	Room.PlaceItem, Player.TryTake/TryDrop and TreasureChest.ContainedTreasure model Room, inventory and Chest containment.	Lesson 02 transfer tests and Lesson 10 TreasureChestTests.Chest_OpeningReleasesSameItemOnceAndTakeMovesItToPlayer verify the same reference moves from Chest to Room to Player; Room.PlaceItem only prevents duplicate placement within one Room, not the same reference being set up in multiple Rooms.	PARTIAL	The supported transfer path preserves location and identity, including Chest release; direct setup code can still place the same Item reference in different Room instances.
AGB-RULE-002	Taking or dropping an Item moves it between a Room and Player inventory.	Player.TryTake/TryDrop; TreasureChest.TryOpen releases its contained Item to Room.Items before TAKE.	Lesson 02 TAKE/DROP tests; TreasureChestTests.Chest_OpeningReleasesSameItemOnceAndTakeMovesItToPlayer asserts same-reference Chest-to-Room-to-inventory transfer; manual transfer observations in Sections 11.1 and 11.4.	IMPLEMENTED—VERIFIED	No replacement Treasure is constructed during OPEN; the original Item reference is transferred.
AGB-RULE-003	World-state changes remain in effect until another action changes them during the active game session.	Door, Lever, Goblin, TreasureChest and Item state transitions; room/inventory ownership.	WorldStatePersistenceTests.DefeatedGoblin_RemainsDefeatedAfterLeavingAndReturning and OpenedTreasureChest_RemainsOpenAndTreasureRemainsAvailableAfterReturning; Section 18 records 104/104 tests.	IMPLEMENTED—VERIFIED	This is in-session persistence only; no save/load or persistence after application restart is claimed.
AGB-RULE-004	Objects reject actions that are not applicable to their capabilities.	ICommand, IOpenable, Item.TryUse fallback, Room.FindOpenable and guarded command/object methods.	TreasureChestTests verifies Chest is not collectible, wrong Keys are rejected and only registered/local Chests open; Door and Item tests cover representative unsupported actions.	PARTIAL	The verified examples behave correctly, but the broad rule covers additional object/action combinations that are not all enumerated by the current tests.
AGB-RULE-005	Objects supporting the same general action may respond differently.	Lamp, Potion and Weapon override Item.TryUse; Door and TreasureChest implement IOpenable with different opening effects.	Item-use tests and manual Potion/Weapon/Lamp observations in Section 11.3; TreasureChestTests.Room_FindOpenableRetainsIronDoorAndFindsTheChest and Chest_OpeningReleasesSameItemOnceAndTakeMovesItToPlayer.	IMPLEMENTED—VERIFIED	Shared capabilities do not imply identical state transitions: Door opens a passage; Chest releases a contained Item.


4. Lesson coverage and outstanding source review
Lesson	Source available for this update?	Contribution represented in this RTM	Follow-up
01 — Dungeon and Player	Yes	Room graph, Player location and movement, LOOK, command/input handling.	Preserve partial statuses where the lesson itself describes an introductory slice.
02 — Items, Take, Drop, and Inventory (v3.1.2)	Yes	AGB-FR-008–011 and AGB-RULE-001–003; Item identity, Room.Items, Player.Inventory, TAKE, DROP and persistence.	Corrective package verified on 2026-12-02: build passed; 88/88 tests passed; all five prescribed Lesson 02 manual scenarios passed, including positive transfers, DROP/travel/retake, case-insensitive multiword names, and rejected/malformed commands with unchanged room state.
03 — State, Darkness, and the Grue (v4.4.2)	Yes	AGB-FR-005, AGB-FR-006, AGB-FR-024–025 and AGB-NFR-006; Room.IsLit, dark-room concealment, Player.ReturnDirection, syntax-before-hazard ordering, command-specific Grue narration, safe retreat, QUIT and EOF.	Lesson 03 implementation and targeted regression tests verified on 2026-12-02: dotnet build passed, 98/98 xUnit tests passed, and manual dark-room concealment, safe retreat, fatal Grue interruption, and syntax-before-hazard rejection passed.
04 — Command Refactoring (v3.2.0)	Yes	AGB-FR-001–006, AGB-FR-008–011, AGB-FR-024–025, AGB-NFR-001–003, AGB-NFR-005–006 and AGB-RULE-001–003; ICommand contract, five gameplay command objects, interface lookup/dispatch, command-specific interruption narration, centralized Grue rule and Program-owned QUIT.	Implementation and focused regression tests added on 2026-12-02. The cumulative project passed dotnet build and dotnet test (100/100) on 2026-12-02. All nine documented Lesson 04 manual acceptance scenarios were subsequently observed and recorded in Section 9, including normal command dispatch, invalid input and movement handling, fatal Grue interruptions, safe QUIT/retreat, direct dark-room display, and debugger-confirmed interrupted TAKE state.
05 — Lamp (v3.4.2)	Yes	AGB-FR-005–007, AGB-FR-008–012, AGB-FR-013, AGB-RULE-001–005, AGB-NFR-002–003 and AGB-NFR-006; Lamp inheritance, guarded USE, Player inventory lookup, derived illumination, Player-aware room display, safe reactivation and dropped-Lamp light.	The `USE` verb constant is owned by `ICommand`; `Program.USE` was removed and `UseCommand` plus interface-dispatch tests reference `ICommand.USE`. The multiple-active-Lamp and uncarried-Lamp tests, unsupported Item fallback and Grue-precedence regressions were completed. The 102/102 automated run and four targeted manual USE/Grue acceptance checks are recorded as PASSED in Section 14. Lesson 05 follow-up verification is complete; remaining RTM gaps are course-level items listed elsewhere.
06 — Doors, Keys, and Locks (v3.2.1)	Yes	AGB-FR-001–004, AGB-FR-014–016, AGB-FR-005–007, AGB-RULE-001–004 and AGB-NFR-002–003/NFR-006; Door state, compatible Item identity, one shared bidirectional Door reference, closed-door movement guard, OPEN command and centralized Grue precedence.	The cumulative source already contained the Door slice and focused tests. This update aligns the verb contract by moving OPEN from Program.OPEN to ICommand.OPEN and updating OpenCommand and DoorTests. The OPEN verb contract is aligned through ICommand.OPEN, OpenCommand and DoorTests. The post-merge cumulative build/test passed 102/102 in Section 16 and the latest run passed 104/104 in Section 18. Manual acceptance confirmed the locked Door blocks movement, OPEN without the Iron Key reports locked, the carried Iron Key opens the Door without being consumed, and repeated OPEN reports that the Door is already open.
07 — Levers and World-State	Yes	Lever, INTERACT, dynamic reciprocal passage, visibility and Grue integration.	Automated verification is recorded in Section 17, including repeated activation, reciprocal return traversal, command validation, mechanism display and Grue-precedence regressions. Manual first activation and forward passage traversal were observed in Section 11.2.
08 — Goblins	Yes	Goblin placement/guarding, Player health transitions, fatal encounter, darkness and Grue behavior.	The implementation is present in lesson-10 (Lesson 08 commit 1bb1fe0). The 104/104 xUnit run in Section 18 includes the Goblin domain, command-integration and persistence tests for first/repeated guarded movement, wounded retreat, placement/registration, remote and unguarded cases, dark-room concealment, fatal session termination, and post-defeat passage traversal. Manual first-hit Wounded transition and Weapon defeat are recorded in Section 11.3. Lesson 08 verification is complete within this documented scope.
09 — Potions and Weapons	Yes	Polymorphic USE, Lamp/Potion/Weapon effects, Potion consumption, Goblin removal and Grue precedence.	Manual healthy-Potion no-op, wounded recovery/consumption and Weapon defeat are recorded in Section 11.3; unsupported Item, uncarried targets, multiple-Lamp and malformed/well-formed darkness cases are recorded in Section 14; the 104/104 cumulative run in Section 18 includes the current Lesson 09 regressions. Lesson 09 verification is complete within this documented scope.
10 — Treasure Chests and Victory (v1.8.0)	Yes	IOpenable and IInteractable capabilities; TreasureChest placement/containment, exact Key compatibility, single release, inherited TAKE, designated-object Victory, generalized mechanism lookup/display, Grue/QUIT integration and in-session persistence.	The current lesson-10 branch includes the original Chest/Victory implementation and the final v1.8.0 interaction-interface integration in commit 23afe6a506124122d48e3850d64f46ebeb80a945. Source/test reconciliation is in Section 21; the post-sync build/test confirmation is in Section 23.


5. Lesson 02 review, correction, and verification record (2026-12-02)
The uploaded cumulative Lesson 10 project was compared with Lesson 02 v3.1.2. The following source-level corrections and tests are included in the corrected project package (source package first reviewed under RTM revision 2.2; this revision 2.3 records the completed manual verification):
- Item rejects null, empty, and whitespace-only names with ArgumentException.
- Player.TryDrop selects the first case-insensitive name match, places that exact object in the current room, and removes the matching inventory index with RemoveAt.
- Room.Cs was renamed to the standard Room.cs filename.
- ItemTests now covers invalid names, case-insensitive lookup, and read-only collection removal attempts.
- TakeTests.cs was added with the lesson’s multi-room TAKE, duplicate-name identity, DROP/travel/retake, rejected-request, and retained-read-only-view scenarios.
- The existing cumulative Lesson 07–10 implementation and command architecture were otherwise preserved.
Verification evidence supplied by the user on 2026-12-02 (corrected project root, .NET 10.0.11):
- dotnet build: PASSED. Both AdventureGame and AdventureGame.Tests built successfully for net10.0.
- dotnet test: PASSED. xUnit summary: 88 total, 88 succeeded, 0 failed, 0 skipped.
- dotnet run --project src/AdventureGame: the manual positive-flow transcript showed an initially empty inventory; Gallery items; successful lower-case, multiword TAKE commands; four carried items in inventory order; DROP of Old Coin into Archive; persistence after travelling SOUTH and NORTH; and successful retake with Old Coin appended to the inventory. The carried Lamp kept the Archive visible.
- Manual positive-flow scenario PASSED: a fresh game began with an empty inventory; the player moved to Gallery, collected Old Coin, Copper Ring and Lamp using lower-case multiword commands, used the Lamp, moved to Archive, collected Brass Token, and viewed all four carried items in take order. The player dropped Old Coin in Archive, travelled SOUTH and NORTH, confirmed the coin remained in Archive, retook it, and confirmed it was appended to the inventory.
- Manual rejected/malformed-command scenario PASSED in a fresh game: TAKE Old Coin (not present in Entrance), DROP Old Coin (not carried), TAKE, DROP, INVENTORY NOW, GO UP, and LOOK NOW were all rejected with explanatory feedback. A final LOOK showed Entrance still empty, confirming the rejected attempts did not change its item state.
- These transcripts collectively cover all five Lesson 02 manual scenarios: empty/visible contents; carrying multiple items; drop/travel/retake; rejected item and malformed command requests; and case-insensitive multiword item names.
- Accordingly, AGB-FR-008–011 and AGB-RULE-002 remain IMPLEMENTED—VERIFIED; AGB-RULE-001 and AGB-RULE-003 remain PARTIAL for the scope limitations recorded in the matrix. Lesson 02 verification is complete within the documented lesson scope; this does not certify all cumulative lessons.
6. Verification record carried forward from the original RTM
The original RTM.MD supplied with the project records the following Lesson 08 evidence:
- dotnet build: PASSED.
- dotnet test: PASSED.
- Previous lesson functionality preserved.
- PlayerHealth replaces PlayerCondition.
- Fatal encounters use a unified defeat state.
- Weapon, Potion and Treasure functionality preserved.
These are retained as evidence already recorded in the source RTM. They are not treated as proof that Lesson 09’s newly specified tests or manual scenarios have been executed.
7. Next verification actions
1. Lesson 02 manual verification is complete: all five prescribed scenarios passed on 2026-12-02.
2. Lesson 03 verification is complete: dotnet build passed; dotnet test passed (98/98); manual dark-room concealment, safe GO SOUTH retreat, fatal LOOK/Grue encounter, and LOOK EXTRA syntax rejection passed on 2026-12-02.
3. Lesson 04 manual acceptance is complete on the cumulative project: build passed, automated tests passed (100/100), and all nine documented manual scenarios passed as recorded in Section 9.
4. Lesson 05 follow-up verification is complete: `ICommand.USE` owns the verb; multiple-active-Lamp illumination, unsupported Item fallback and inventory preservation, uncarried/absent targets, malformed USE, Grue precedence and safe retreat are covered by the passing 102/102 suite and the manual evidence in Section 14.
5. Lesson 06 verification is complete on the merged `lesson-10` branch: post-merge `dotnet build` passed, `dotnet test` passed (102/102), and all six documented manual acceptance checks passed (Section 16).
6. Lesson 07 verification is recorded as complete for the implemented Lever/INTERACT gameplay scope: the post-merge 102/102 test run (Section 16) includes repeated activation, reciprocal traversal, command validation, mechanism display and Grue-precedence tests listed in Section 17. The subsequent Lesson 10 v1.8.0 migration of the Lever to IInteractable is reviewed in Section 21; its current post-sync build/test pass is recorded in Section 23. Manual first activation and forward passage traversal are in Section 11.2.
7. Lesson 08 verification is complete on lesson-10: the fatal second guarded attempt, wounded retreat, registered/unplaced/remote/unguarded placement, dark-room concealment, and post-defeat passage are covered by the passing 104/104 xUnit run recorded in Section 18 and summarized in Section 20. The first-hit Wounded transition and Weapon defeat also have manual evidence in Section 11.3.
8. Lesson 09 verification is complete within the reviewed scope: healthy Potion no-op, Wounded recovery/consumption, Weapon defeat, unsupported Item fallback, uncarried targets, multiple active Lamps and Grue precedence are represented by the manual records in Sections 11.3 and 14 and the tests present in the 104/104 cumulative run in Section 18.
9. Lesson 10 v1.8.0 source and automated-test review is complete within the documented scope: Chest/IOpenable/Victory and the IInteractable/Room.Interactables migration are present on lesson-10; manual winning gameplay is in Sections 11.4–11.5; source and test coverage is reconciled in Section 21; post-sync build/test confirmation is in Section 23.
10. Remaining GDD gaps: keep AGB-RULE-001 PARTIAL until direct cross-Room duplicate Item placement is prevented or explicitly ruled out; keep AGB-RULE-004 PARTIAL until the broader set of unsupported object/action combinations is covered. Do not promote these statuses based only on representative tests.
11. Capstone videos remain outstanding deliverables, separate from source-level GDD verification: record the 5–7 minute Demo Video and 10–15 minute Code-Walkthrough, enable Closed Captions on both, and verify that YouTube links are Public or Unlisted. See Section 22.
12. Section 23 is the latest build/test evidence: the user confirmed that `dotnet build` and `dotnet test` both passed after synchronizing the current lesson-10 branch. The exact xUnit total was not supplied; Section 18's 104/104 remains historical. This RTM-only update did not execute another build/test or manual gameplay session.
13. Capstone demonstration order clarification: the user confirms that the earlier mismatch was a minor sequencing error in the professor's listed order, not a defect in the world map. Use the actual reachable progression: open the Iron Door, reach Storage, execute `INTERACT LEVER`, enter Workshop, and then demonstrate the Goblin. No map redesign is required for this sequencing issue; see Sections 22 and 24.
8. Lesson 03 source review and verification record (2026-12-02)
The official Lesson 03 — State, Darkness, and the Grue v4.4.2 source is now available. The cumulative Lesson 10 project already contains the Lesson 03 behavior, evolved by later lessons:
- Room.IsLit is immutable per Room instance. The two-argument constructor delegates to the three-argument overload with isLit=true; Archive is created with isLit=false.
- Program.ShowRoom checks Program.HasLight before printing the room description, exits, items, mechanisms, creatures or container. This preserves the same Room and Item instances while concealing their display when no light is active. Later Lamp behavior intentionally extends the original no-Lamp darkness rule.
- Player.ReturnDirection is privately set and updated only after a successful movement transition. Failed directions, missing exits, closed doors and blocked passages do not overwrite it.
- The later ICommand architecture preserves the lesson’s three phases: FindCommand/`HasValidArguments` performs syntax validation; Program.Main applies the command-start Grue hazard; ICommand.Execute performs the normal operation only if the attempt was not interrupted. QUIT is handled before the hazard, and EOF is normalized to QUIT.
- Command-specific Grue narration is supplied by ICommand.DescribeInterruptedAttempt implementations rather than a single Program helper. This is a later architectural refactoring of the lesson’s narrative responsibility, not a loss of the behavior.
- Lesson03DarknessGrueTests.cs adds direct console-level coverage for dark-room concealment, fatal well-formed core commands, syntax rejection before the hazard (including incomplete TAKE/DROP and QUIT with an extra argument), safe return through the actual entry exit, QUIT and EOF. The existing cumulative project also contains DarknessStateTests and GrueCommandTests for state, Lamp and later command integration.
Verification evidence supplied by the user on 2026-12-02 from the cumulative project root (AdventureGame1-lesson-10, .NET 10.0.11):
- dotnet build: PASSED. Both AdventureGame and AdventureGame.Tests built successfully for net10.0.
- dotnet test: PASSED. xUnit summary: 98 total, 98 succeeded, 0 failed, 0 skipped.
- Manual dark-room concealment and safe retreat PASSED: GO EAST, GO NORTH entered Archive and displayed only “It is dark. You cannot see the room or its contents.”; GO SOUTH returned safely to Gallery.
- Manual Grue defeat PASSED in a fresh run: after GO EAST, GO NORTH, LOOK, the game displayed “A heavy movement in the darkness interrupts your thoughts.” and “A Grue devours you. You have been defeated.”, then ended the game loop.
- Manual syntax-before-hazard check PASSED in a fresh run: after entering Archive, LOOK EXTRA displayed “LOOK takes no arguments.” and returned to the prompt without triggering the Grue.
- Manual QUIT after the safe retreat exited normally. The 98/98 automated run includes the targeted test for QUIT and EOF in darkness, as well as the broader GO, TAKE, DROP, LOOK and INVENTORY Grue scenarios.
- Accordingly, AGB-FR-005, AGB-FR-006, AGB-FR-024, AGB-FR-025 and AGB-NFR-006 are now IMPLEMENTED—VERIFIED based on the current automated run and the manual observations above. This verification is scoped to the mapped Lesson 03 requirements; it does not certify the unverified Lesson 07 or Lesson 09 requirements.
- The uploaded project archive contains no .git directory or remote configuration. The source project was tested locally; the integration into the existing GitHub repository is recorded in its own commit.
9. Lesson 04 source review and implementation record (2026-12-02)
The uploaded Lesson 04 — Command Refactoring v3.2.0 was compared with the cumulative GitHub baseline. The baseline already contained the five gameplay command classes, the ICommand contract, interface-based lookup and dispatch, and command-specific interrupted-attempt narration. The integration aligns the existing architecture with the lesson rather than duplicating or replacing later command functionality.

Changes represented in the cumulative lesson-10 branch:
- ICommand retains the shared gameplay-command contract and owns the GO, LOOK, TAKE, DROP and INVENTORY constants. QUIT remains a session-level constant owned by Program.
- Program uses its existing static imports of ICommand and Room for gameplay verbs and cardinal directions. Duplicate Program-level constants for those five verbs and four directions have been removed.
- The existing IReadOnlyList<ICommand>, FindCommand, per-command syntax validation, central Grue decision, safe-retreat rule, Lamp-reactivation exception, defeat handling, victory handling and normal selected.Execute dispatch remain intact.
- The later USE, OPEN and INTERACT command implementations remain in the command collection. Door, Lever, Goblin, Potion, Weapon and Treasure functionality has not been replaced.
- CommandDispatchTests now imports interface and Room constants directly. Tests that used Program's duplicated direction constants now refer to Room constants.
- GrueCommandTests adds the Lesson 04 narration/suppressed-effects test for GO, INVENTORY and TAKE, and the unknown-verb-in-darkness rejection followed by safe retreat.
- Existing Lesson 02 and Lesson 03 verification records and the prior 98/98 test evidence are preserved as historical evidence for those earlier updates; they are not presented as a current Lesson 04 run.
Verification evidence supplied by the user on 2026-12-02:
- dotnet build: PASSED. The cumulative AdventureGame and AdventureGame.Tests projects built successfully for net10.0; the console output reported Build succeeded.
- dotnet test: PASSED. xUnit summary: 100 total, 100 succeeded, 0 failed, 0 skipped.
- Subsequent Git evidence showed branch lesson-10 up to date with origin/lesson-10. The LampTests.cs fix was staged, committed as “Fix lamp tests after Lesson 04 integration”, and pushed to origin/lesson-10 (commit 6a7f6e5). This confirms that the test-file fix was published; it does not establish that any later temporary Program.cs debugging edits were committed or pushed.
- Manual acceptance scenario 1 — normal interface-based command dispatch and item transfer PASSED: in a fresh run, GO EAST entered Gallery; LOOK displayed the room; TAKE OLD COIN transferred the item; INVENTORY displayed it; a repeated TAKE was rejected because the item was no longer in the room; DROP returned it to Gallery; and LOOK displayed it there again. QUIT exited normally.
- Manual acceptance scenario 2 — invalid direction and missing-exit handling PASSED: GO E was rejected with the supported-direction message and the player remained in Gallery. In a lit Archive run, GO EAST reported that no exit existed and the player remained in Archive.
- Manual acceptance scenario 3 — syntax and unknown-command rejection PASSED: incomplete GO, TAKE and DROP commands received usage feedback; INVENTORY NOW was rejected as taking no arguments; and FLY NORTH in darkness displayed the unknown-command help without activating the Grue.
- Manual acceptance scenario 4 — fatal unsupported movement in darkness PASSED: the user previously entered dark Archive and attempted GO UP; the Grue defeated the player before normal movement execution.
- Manual acceptance scenario 5 — fatal TAKE interruption PASSED in the debugger: after GO EAST, GO NORTH and TAKE BRASS TOKEN, the console displayed “You reach into the blackness. Something reaches back.” followed by “A Grue devours you. You have been defeated.” The debugger confirmed player.CurrentRoom.Name == "Archive", player.Inventory.Count == 0, player.IsDefeated == true after executing Player.Defeat(), and archive.Items.Count == 2; the expanded first item retained the name “Brass Token”. This confirms that the target item was not transferred to inventory and that the game loop ended after defeat.
- Manual acceptance scenario 6 — fatal INVENTORY interruption in darkness PASSED: after GO EAST and GO NORTH, INVENTORY displayed the Grue-specific rummaging narration and the defeat message.
- Manual acceptance scenario 7 — voluntary QUIT in darkness PASSED: a dark-Archive run accepted QUIT and printed “You leave the dungeon.” without invoking the Grue.
- Manual acceptance scenario 8 — direct dark-room display regression PASSED: a temporary Player was created in Archive and passed to Program.ShowRoom; output was only “It is dark. You cannot see the room or its contents.” and did not reveal the Archive description or its contents. The temporary code was removed after the check.
- Manual acceptance scenario 9 — safe retreat and unknown-command precedence PASSED: in dark Archive, FLY NORTH produced the unknown-command response without a Grue encounter; GO SOUTH then moved the player safely back to Gallery. This confirms that unknown verbs are rejected before the darkness hazard and the actual return direction remains safe.
- Additional cumulative regression observations PASSED: the player took the Lamp in Gallery, used it, entered Archive, viewed its description and contents, took Brass Token, and saw both objects in INVENTORY. A separate run confirmed that an activated Lamp dropped in Archive continued to illuminate the room; INVENTORY remained usable while the dropped Lamp provided light. These observations support the existing Lamp/darkness integration but do not replace the full Lesson 09 test scope.
- Together, the nine manual acceptance scenarios above complete the documented Lesson 04 manual acceptance set on the cumulative project. The additional Lamp observations are recorded as regression evidence, not as a claim that all Lesson 09 requirements have been verified.
Remaining verification limitation:
- No outstanding Lesson 04 manual acceptance scenario remains in the documented nine-scenario set. Broader unverified requirements from Lessons 07 and 09, unavailable Lessons 05–06, and partial course-level requirements remain open as recorded elsewhere in this RTM.
The Lesson 04 acceptance scope is behavior-preserving command refactoring: five gameplay commands implement ICommand; command lookup and normal execution use interface references; command-specific Grue narration is polymorphic; Program retains centralized hazard coordination and voluntary QUIT; and Player/Room continue to own domain state and invariants.

Document note: Revision 4.6 preserves the earlier lesson records and historical automated test evidence, adds observed cumulative manual gameplay evidence for the Lamp, Lever, Goblin, Potion, Weapon and Treasure/Victory flows in Section 11, and updates the outstanding verification actions. It does not claim a new build/test run or complete Lesson 05–09 conformance.


10. Lesson 05 source review — Lamp v3.4.2 (2026-12-02)
The official Lesson 05 — Lamp v3.4.2 source was reviewed against the cumulative `lesson-10` branch. The main Lamp feature is already present in the inherited project as a result of later cumulative work; the review therefore distinguishes existing implementation from Lesson 05-specific conformance and verification.

Existing implementation found in the branch:
- `Lamp : Item` inherits the existing Item identity and description through `: base(name, description)`; `IsOn` has a private setter; `Toggle(Player)` controls the switch and reports when the room falls dark.
- `Lamp.TryUse` validates that no target is supplied and that the Player carries the same Lamp instance before toggling it. This preserves the later polymorphic `Item.TryUse` design rather than replacing it with Lesson 05's earlier one-off type check.
- `Program.Main` places one Lamp in Gallery. `Player.FindItem` performs case-insensitive inventory lookup. `UseCommand` is registered through `ICommand` and dispatches to the selected Item's `TryUse` method.
- `Program.HasLight(Player)` derives illumination from normal room lighting, an active carried Lamp, or an active Lamp in the current room. `Program.ShowRoom(Player)` uses that context, and GO/LOOK call the Player-aware display method.
- The central Grue decision occurs after syntax validation and before normal command execution. Its safe exception recognizes a carried, switched-off Lamp; the actual return direction remains safe. USE does not automatically invoke LOOK.
- Existing Lamp-focused automated tests cover inheritance/default state, case-insensitive carried-item lookup, reference identity through TAKE/DROP, carried and dropped illumination, active dropped-Lamp recovery, USE grammar/interface dispatch, safe reactivation and explicit LOOK, uncarried/absent USE precedence in darkness, and safe retreat after switch-off or active DROP.

Conformance gaps and verification limits identified:
- At the time of this original review, the cumulative branch declared `Program.USE`. The follow-up implementation recorded in Section 13 moves ownership to `ICommand.USE`, removes `Program.USE`, and updates `UseCommand` and its interface-dispatch tests.
- At the time of this original review, `LampTests.cs` did not contain a separately named multiple-active-Lamp boundary test. Section 13 records the follow-up split into explicit uncarried-Lamp and multiple-active-Lamp tests.
- At the time of this original review, the earlier 100/100 cumulative result was historical and no fresh build/test was performed during the review. A later 100/100 run is recorded in Section 12. The Section 13 follow-up code/test changes post-date that run and require a new build/test execution. The complete Lesson 05 manual acceptance set has not been supplied as observed results.

Required next actions (updated by follow-up Section 13):
1. COMPLETED: move `USE` into `ICommand`, remove `Program.USE`, and update `UseCommand` plus interface-dispatch tests.
2. COMPLETED: provide separately named tests for uncarried-Lamp rejection and the multiple-active-Lamp illumination boundary.
3. COMPLETED: strengthen unsupported Item fallback coverage to confirm the Item remains carried, and add a Grue-precedence test for a carried unsupported Item in darkness. Existing tests also cover absent/uncarried targets and malformed USE in darkness.
4. PENDING: run `dotnet build` and the full `dotnet test` suite on the current Section 13 commit; record the actual totals.
5. PENDING: complete and record any remaining Lesson 05 manual acceptance scenarios from the official lesson source. Expected outputs are not treated as observed passes.

Status conclusion at the time of the initial Lesson 05 review: the core Lamp behavior was manually verified, while the USE constant ownership, multiple-active-Lamp boundary and remaining USE/Grue checks were still open. The follow-up implementation and pending status in this historical section are superseded by the 2026-12-03 verification evidence in Section 14.


11. Lesson 07–09 manual gameplay verification record (2026-12-02)
The following observations are based on the user-supplied console transcripts from the cumulative project. They are manual gameplay evidence, not automated test output. The later automated build/test result is recorded separately in Section 12.

11.1 Lamp and darkness regression (Lesson 05 integration / Lesson 09 Lamp)
- In a fresh run, the player took the Lamp in Gallery and moved NORTH to Archive. Without an active Lamp, the game displayed only “It is dark. You cannot see the room or its contents.”
- USE LAMP switched the carried Lamp on and allowed the player to inspect Archive. Repeated USE commands toggled the Lamp off (“The room falls dark.”) and on again.
- The player dropped the active Lamp in Archive. LOOK then displayed the Archive description and contents, including the Lamp, confirming that an active dropped Lamp continued to illuminate the current room.
- The player recovered the Lamp, switched it off, returned SOUTH to Gallery and dropped it there. Re-entering Archive displayed the dark-room message; GO SOUTH returned safely to Gallery.
- These observations verify the carried-Lamp toggle/illumination path, active dropped-Lamp illumination and recovery, and dark-room behavior after the switched-off Lamp is no longer in Archive. The separate multiple-active-Lamp boundary scenario was not run.

11.2 Door, Lever and world-state traversal (Lesson 07 integration; Iron Door behavior)
- Gallery displayed the EAST Iron Door as locked. After the player obtained the Iron Key in Archive, OPEN IRON DOOR reported that the Iron Door was unlocked and opened.
- In Storage, GO NORTH before activating the Lever reported that no exit existed and retained the player in Storage.
- INTERACT without an object name returned the expected usage feedback. INTERACT LEVER then reported that a new passage opened to the NORTH; GO NORTH entered Workshop.
- The first Lever activation and forward traversal are verified manually. Repeated interaction, reciprocal return traversal after activation, and Grue-precedence behavior were not checked in this update.

11.3 Goblin, Weapon and Potion state transitions (Lessons 08–09)
- Workshop displayed an active Goblin. In a manual run, GO EAST while the player was Healthy was blocked; the player remained in Workshop and the Goblin strike changed the player to Wounded.
- USE WEAPON reported that the Goblin was defeated. In a separate complete route, the player then moved EAST into Inner Hall, confirming that the defeated Goblin no longer guarded that passage.
- In a healthy-player Potion check, USE POTION returned “You are already Healthy. The Potion is not needed.” A subsequent INVENTORY still listed Potion, confirming that the unsuccessful/no-op use did not consume it.
- In the wounded-player check, after the Goblin strike the player used WEAPON to defeat the Goblin, then used POTION. The game reported recovery and Healthy status; the following INVENTORY no longer listed Potion, confirming consumption after successful healing.
- The already-Wounded player’s second attempt to cross the still-guarded exit and resulting fatality were not tested in this update. Registered, unplaced, remote and unguarded Goblin placement cases also remain pending.

11.4 Input rejection and end-to-end Treasure/Victory path
- Invalid directions such as GO ORTH and GO EAS were rejected with the supported-direction feedback. GO NORTH in Storage before Lever activation was rejected as an unavailable exit.
- INTERACT without an argument, TAKE CHEST KET, and OPEN TREASURE were rejected with explanatory feedback; the correctly named TAKE CHEST KEY and OPEN TREASURE CHEST operations then succeeded.
- The complete manual route traversed Entrance → Gallery → Archive → Gallery → Storage → Workshop → Inner Hall. The player collected the Chest Key, unlocked the Treasure Chest, took the Treasure, and the game printed “You recovered the Treasure. Victory!”
- This confirms the observed end-to-end manual victory path and representative input/target validation. It does not replace automated regression tests or establish every GDD acceptance scenario.

11.5 Expanded item placement and collection (current lesson-10 branch)
- The current `lesson-10` branch places Silver Coin and Ancient Map in Gallery and Golden Key in Archive. The GitHub branch view showed latest commit `b617c8d` (“Add Silver Coin Ancient Map and Golden Key”); the fetched `Program.cs` confirms these three placements.
- Manual console output displayed Gallery items Old Coin, Copper Ring, Lamp, Silver Coin and Ancient Map. With the Lamp active, Archive displayed Brass Token, Iron Key and Golden Key.
- `TAKE ANCIENT MAP`, `TAKE IRON KEY` and `TAKE GOLDEN KEY` succeeded. The Iron Key opened the Iron Door; the player then entered Storage, activated the Lever, defeated the Workshop Goblin with the Weapon, entered Inner Hall, collected the Chest Key, opened the Treasure Chest and recovered the Treasure.
- Silver Coin was observed in Gallery but was not taken in the supplied transcript. Golden Key was taken, but no use of it was observed; no claim is made that Golden Key use has been verified.
- These observations verify the new item placements/display and the recorded successful TAKE operations, while the full route continues to demonstrate Treasure/Victory with the expanded world contents.

Status impact from this manual record:
- AGB-FR-005 remains IMPLEMENTED—VERIFIED for the recorded dark-room concealment behavior. AGB-FR-007 is IMPLEMENTED—VERIFIED after the dropped-active-Lamp regression passed in the latest 100/100 automated run (Section 12), in addition to the successful manual Lamp observations above.
- AGB-FR-012, AGB-FR-013 and AGB-RULE-005 are IMPLEMENTED—VERIFIED for the observed carried-item USE dispatch and the Lamp, Potion and Weapon effects.
- At the time of this 2026-12-02 manual record, AGB-FR-017 remained IMPLEMENTED—UNVERIFIED because repeated Lever interaction had not yet been manually checked. The later automated verification is recorded in Section 17.
- AGB-FR-020 remains IMPLEMENTED—UNVERIFIED because the fatal transition on a second guarded attempt while already Wounded was not tested.
- AGB-FR-019 and broader creature requirements remain PARTIAL; the Workshop Goblin guard and post-defeat traversal were observed, but other creature placement/behavior cases remain outside this run.
- AGB-NFR-001–004 and AGB-RULE-003–004 remain PARTIAL because the manual evidence covers representative console feedback, state changes and the victory path, not the complete course-level scope.


12. Last confirmed build and automated test run before the Lesson 05 follow-up (2026-12-02)
Verification evidence supplied by the user from the cumulative project root `C:\Users\Bryan\AdventureGame1`, Windows 10, .NET 10.0.11.

Build:
- Command: `dotnet build`
- Result: PASSED. Restore completed; both `AdventureGame` and `AdventureGame.Tests` built successfully for `net10.0`. Console summary: “Build succeeded in 2.0s”.

Automated tests:
- Command: `dotnet test`
- xUnit VSTest Adapter: 3.1.4; runtime: .NET 10.0.11.
- Result: PASSED. Summary: 100 total, 100 succeeded, 0 failed, 0 skipped; duration 1.4s.
- The previously failing test, `AdventureGame.Tests.GrueCommandTests.DroppedActiveLamp_PreservesLightAndPermitsTakeButNotUncarriedUse`, passed as part of this full run.
- The `dotnet test` invocation also rebuilt both projects and ended with “Build succeeded in 2.9s”.

Regression correction and current branch state:
- The earlier 99/100 run is retained as historical failure evidence. Its failure at `GrueCommandTests.cs:74` came from expecting the exact item-list substring `Items: Brass Token, Iron Key, Lamp`; that assertion was brittle when additional valid items were present in Archive.
- The test now isolates the `Items:` line after the Lamp is dropped and independently asserts that `Brass Token`, `Iron Key` and `Lamp` appear on that line. This preserves the regression check while allowing other valid Archive items.
- The GitHub `lesson-10` branch view showed latest commit `b617c8d`, “Add Silver Coin Ancient Map and Golden Key”. The current remote `Program.cs` contains Silver Coin and Ancient Map in Gallery and Golden Key in Archive; the current remote `GrueCommandTests.cs` contains the resilient dropped-Lamp assertion.
- An earlier build attempt could not replace the executable because a leftover AdventureGame process held the file open. After that process was terminated, the subsequent build and full test run completed successfully. This was a file-lock issue, not a remaining build or test failure.

Impact and remaining verification:
- AGB-FR-007 is restored to IMPLEMENTED—VERIFIED: the dropped-active-Lamp regression now passes in the full 100/100 suite, alongside the manual Lamp illumination, recovery and darkness observations in Section 11.
- The build and automated-test portions of AGB-NFR-005 are verified. Keep AGB-NFR-005 PARTIAL because the current `README.md` contains only the project title, date and author; it does not yet provide setup, build, test and run instructions.
- The 99/100 result is superseded by this latest 100/100 run, but remains recorded as historical evidence of the assertion issue and its correction.
- At the time of this Section 12 record, Lesson 05 follow-up work remained open. The USE ownership, multiple-active-Lamp test, uncarried/absent USE, unsupported-item and Grue-precedence checks were subsequently completed and are verified in Section 14.
- Other outstanding checks remain as listed in Section 7, including repeated Lever interaction and reciprocal traversal, the already-Wounded Goblin fatal transition, and broader Goblin placement/behavior cases.

13. Lesson 05 follow-up implementation and pending verification
The following changes were applied to the cumulative `lesson-10` branch after the 100/100 run in Section 12. They are source and test changes only; no fresh build or test result is claimed here.

Source conformance:
- `ICommand` now declares `public const string USE = "USE";`, matching the shared command-verb ownership pattern established by Lesson 04.
- The duplicate `Program.USE` constant was removed. `Program` continues to resolve `USE` through its existing static import of `ICommand`.
- `UseCommand.Verb` now returns `ICommand.USE`; `LampTests.UseCommand_ImplementsTheInheritedInterface` now validates syntax and dispatch using `ICommand.USE`.
- The later polymorphic `Item.TryUse` / `Lamp.TryUse` / `Potion.TryUse` / `Weapon.TryUse` design remains intact.

Regression coverage:
- The previously combined Lamp test was split into `Lamp_UncarriedUseIsRejectedWithoutChangingLampState` and `Lamp_MultipleActiveLampsKeepRoomLitUntilLastLampIsOff`. The latter switches on two carried Lamps, switches one off while confirming the room remains lit, then switches off the final Lamp and confirms the room becomes dark.
- The ordinary Item fallback test now also confirms that an unsupported carried Item remains in the Player inventory after `TryUse` rejects it.
- A new console-level Grue test carries an ordinary Item into Archive, switches off the carried Lamp, and attempts to USE the ordinary Item in darkness. It asserts that the Grue interrupts the command before the normal unsupported-Item fallback is printed.
- Existing tests continue to cover uncarried and absent USE targets in darkness, malformed USE without a target (which remains safe and permits retreat), safe Lamp reactivation, and safe retreat after switch-off or active DROP.

Verification status:
- At the time Section 13 was written, these source/test changes remained UNVERIFIED pending a fresh build/test run. This pending status is superseded by the successful 2026-12-03 build and 102/102 test run recorded in Section 14.
- Section 12's 100/100 result predates these follow-up changes and remains historical evidence for the earlier commit only. Section 14 records the later 102/102 result for the follow-up code and tests.
- The fresh automated run and four targeted manual USE/Grue acceptance checks were completed on 2026-12-03; their observed results and the resulting requirement-status impact are recorded in Section 14.

14. Lesson 05 follow-up verification record (2026-12-03)
The user synchronized the local lesson-10 branch with GitHub commit bc10b903f54565e4ecc0507cdbff3bf9c34e32de, then supplied the following fresh build, automated-test and manual-console evidence. This section supersedes the pending verification statements in Sections 10, 12 and 13 where they refer to the Lesson 05 follow-up changes.

Source conformance and regression coverage:
- ICommand owns the shared USE constant; the duplicate Program.USE declaration is removed, and UseCommand.Verb returns ICommand.USE.
- LampTests.UseCommand_ImplementsTheInheritedInterface checks the shared interface constant and command dispatch.
- ItemUseTests.Lamp_MultipleActiveLampsKeepRoomLitUntilLastLampIsOff verifies that switching off one of two active Lamps does not darken the room, while switching off the final active Lamp does.
- ItemUseTests.Lamp_UncarriedUseIsRejectedWithoutChangingLampState verifies rejection of an uncarried Lamp without changing its state.
- ItemUseTests.VirtualUse_SelectsLampOverrideAndOrdinaryItemFallback verifies the base Item fallback and that the unsupported carried Item remains in inventory.
- GrueCommandTests.Use_CarriedUnsupportedItemInDarknessIsInterruptedBeforeFallback verifies that a well-formed USE attempt with a carried unsupported Item in darkness is interrupted by the Grue before the ordinary fallback response.
- GrueCommandTests.Use_UncarriedOrAbsentTargetInDarknessIsFatalButMissingArgumentIsNot covers fatal uncarried/absent targets in darkness and safe rejection of a missing USE argument.

Automated verification (user-supplied console result, 2026-12-03; Windows, .NET 10.0.11):
- Command: dotnet build.
- Result: PASSED. Both AdventureGame and AdventureGame.Tests built successfully for net10.0.
- Command: dotnet test.
- xUnit VSTest Adapter: 3.1.4.
- Result: PASSED. Summary: 102 total, 102 succeeded, 0 failed, 0 skipped; duration 2.0s. The test invocation also rebuilt the projects successfully.
- This 102/102 result supersedes the historical 100/100 result in Section 12 for the current Lesson 05 follow-up implementation.

Manual acceptance checks observed on 2026-12-03:
1. Carried unsupported Item in a lit room — PASSED. In Gallery, the player took Old Coin and entered USE OLD COIN. The game printed You cannot use the Old Coin; INVENTORY still listed Old Coin, and QUIT exited normally.
2. Uncarried Lamp in a lit room — PASSED. In Gallery, USE LAMP printed You are not carrying LAMP. LOOK continued to show Lamp among Gallery's room items, INVENTORY remained empty, and QUIT exited normally.
3. Carried unsupported Item in darkness — PASSED. The player took Old Coin in Gallery, entered dark Archive, and entered USE OLD COIN. The game printed A heavy movement in the darkness interrupts your thoughts followed by A Grue devours you. You have been defeated. The normal You cannot use the Old Coin fallback did not appear.
4. Missing USE argument in darkness — PASSED. In dark Archive, USE printed the actual syntax message: Use USE <object> [ON <target>]. The Grue did not attack; the subsequent GO SOUTH safely returned the player to Gallery. Record this exact observed syntax message; it differs from the initially anticipated wording Use USE followed by an item name.

Lesson 05 follow-up status:
- The shared USE-constant ownership change is implemented and verified.
- The multiple-active-Lamp illumination boundary and uncarried-Lamp rejection are covered by passing automated tests.
- Unsupported carried-Item fallback, inventory preservation, uncarried/absent USE targets in darkness, Grue precedence for a carried unsupported Item, malformed USE rejection and safe retreat are covered by passing automated tests and/or the four manual acceptance checks above.
- The four targeted manual acceptance checks listed above are all observed PASSES. Combined with the earlier Lamp toggle, carried/dropped illumination, recovery and safe-retreat observations in Section 11, the Lesson 05 follow-up verification set is complete.
- AGB-FR-006, AGB-FR-007, AGB-FR-012, AGB-FR-024, AGB-NFR-006 and AGB-RULE-005 retain IMPLEMENTED—VERIFIED with the updated evidence recorded above.
- AGB-RULE-004 remains PARTIAL: the specific unsupported-item, uncarried-item and malformed-USE paths are verified, but the broader rule covers additional unsupported actions and target combinations.
- AGB-NFR-005 remains PARTIAL despite the successful build and test run because README.md still lacks clear setup, build, test and run instructions.
- This closes the Lesson 05 follow-up verification work recorded in Sections 10 and 13; it does not close the entire course RTM. Outstanding Lesson 07–09 and broader course-level items remain as listed in the other sections.

15. Lesson 06 source alignment and remote implementation update (2026-12-03)
Source basis: COMP2400 — Project: Adventure Game, Lesson 06 — Doors, Keys, and Locks, revision 2026.11.30.2 (uploaded 2026-12-03). The lesson's acceptance contract requires one shared Iron Door between Gallery and Storage, a compatible Iron Key in Archive, guarded opening, blocked movement while closed, retained Key ownership, visible Door state, and the inherited Grue/syntax ordering.

Remote branch and change sequence:
- The verified Lesson 05 checkpoint was commit b02ed5eeefe4057f9a87bb0ba58174508a5de1cb on the existing cumulative remote branch lesson-10. A new remote branch lesson-06 was created from that checkpoint.
- Project implementation commit: 7760e6db7423d1024e7662c67fb5dbae4ffdd635 (Lesson 06: align OPEN with ICommand contract).
- RTM is updated after the project commit in a separate documentation commit on lesson-06.
- The cumulative source already contained Door.cs, OpenCommand.cs, DoorTests.cs, the shared Room Door association, the Player movement guard, the Iron Key placement, and the Grue-precedence integration. The existing later features (IOpenable/TreasureChest, Lever, Goblin, Potion, Weapon, and expanded items) were preserved rather than removed or replaced.

Project source changes in the Lesson 06 implementation commit:
- ICommand now declares public const string OPEN = "OPEN", alongside the other command verbs.
- The duplicate Program.OPEN constant was removed. Program already imports ICommand statically, so its existing OPEN references resolve to ICommand.OPEN without adding a second command-dispatch path.
- OpenCommand.Verb now returns ICommand.OPEN.
- DoorTests now asserts ICommand.OPEN for the command verb and argument checks. Repository search found no remaining Program.OPEN references.
- Door, Room, Player, command registration, Program.ShowRoom, Program.PreviewExit, and the centralized Grue coordinator did not require behavioral changes: the remote source already satisfies those Lesson 06 responsibilities. OpenCommand retains the cumulative IOpenable lookup so both Door and TreasureChest continue to use OPEN.

Lesson 06 implementation trace:
- Door owns IsLocked and IsOpen and changes them only through TryOpen. Its required Key is an Item reference; compatibility uses ReferenceEquals, and successful opening does not consume the Key.
- Room.AttachDoor validates an existing reciprocal passage and stores the same Door reference for both directions. GetDoor and FindDoor expose the association without duplicating Door state.
- Player.TryMove checks the destination and closed Door before changing ReturnDirection or CurrentRoom; the later Goblin guard remains intact.
- Program constructs one Storage room east of Gallery, one Iron Door attached to that passage, and one Iron Key placed in Archive. The later Silver Coin, Ancient Map, Golden Key, Lever, Workshop, Goblin, Potion, Weapon, Inner Hall and Treasure Chest remain intact.
- OpenCommand performs normal object lookup only in Execute. Program validates command syntax, applies the central Grue rule, and only then invokes Execute. Program.ShowRoom checks illumination before revealing room contents or Door state.

Existing automated coverage relevant to Lesson 06:
- DoorTests.TryOpen_RequiresExactCarriedKeyAndDoesNotConsumeIt: absent Key and same-name lookalike are rejected; the exact carried Key opens the Door and remains in inventory.
- DoorTests.UnlockedDoor_OpensWithoutAKey: an unlocked closed Door opens without a Key.
- DoorTests.AttachDoor_UsesOneReferenceAndRejectsConflicts and AttachDoor_RejectsMissingPassageWithoutMutation: reciprocal references share one instance and invalid attachments do not partially mutate the Rooms.
- DoorTests.TryMove_RejectsClosedDoorWithoutChangingReturnDirection: a closed Door blocks movement without changing CurrentRoom or ReturnDirection; opening it permits forward and reverse traversal.
- DoorTests.OpenCommand_UsesInheritedInterfaceAndArgumentRules: OPEN is a valid ICommand verb and requires an object name.
- DoorTests.RoomDisplay_ShowsDoorButConcealsUnlitArchive: visible Door status is displayed while unlit Archive contents remain concealed.
- GrueCommandTests.Door_UnlockAndRoundTrip_PreserveKeyAndDoorState and Open_GruePrecedesLookupButMalformedOpenIsSafe: the integrated route, retained Key, repeated OPEN, Grue precedence, and safe malformed OPEN are covered.

Verification status and required follow-up:
- The user's 102/102 dotnet test result recorded in Section 14 predates project commit 7760e6d. It is valid historical evidence for the prior commit, not a fresh pass for the updated lesson-06 branch.
- No dotnet build or dotnet test execution is claimed for commit 7760e6d. The current execution environment did not have the .NET SDK available, so the current branch remains IMPLEMENTED—UNVERIFIED until the user runs the commands below.
- After synchronizing the local repository, run dotnet build and dotnet test. Record the actual test total and outcomes; do not infer a new total from the earlier 102/102 run.
- Complete the manual sequence from a fresh game: GO EAST; GO EAST; OPEN IRON DOOR; TAKE LAMP; USE LAMP; GO NORTH; TAKE IRON KEY; GO SOUTH; OPEN IRON DOOR; INVENTORY; GO EAST; GO WEST; OPEN IRON DOOR; QUIT. Confirm that the closed Door blocks the second GO EAST, OPEN without the Key reports locked, the exact Key opens the Door and remains in inventory, both directions traverse the same open passage, and repeated OPEN reports already open.
- Complete the Grue/syntax check in a separate fresh game: GO EAST; GO NORTH; OPEN IRON DOOR should be interrupted by the Grue before normal lookup; in another fresh game, GO EAST; GO NORTH; OPEN; GO SOUTH; QUIT should reject malformed syntax safely and permit retreat.
- Historical note: the pending-verification statements above describe the state before the Lesson 06 merge and are superseded by the post-merge results in Section 16.

16. Lesson 06 post-merge automated and manual verification record (2026-12-03)
The user supplied fresh verification evidence from the local cumulative project after merging Lesson 06 into the remote `lesson-10` branch. The merge commit is f0b1cefb79f8ca20cb1266c19039251eb06de302. The local commands were run from the project root `C:\\Users\\Bryan\\AdventureGame1` on Windows with .NET 10.0.11.

Automated verification:
- Command: `dotnet build`.
- Result: PASSED. Both AdventureGame and AdventureGame.Tests built successfully for net10.0.
- Command: `dotnet test`.
- Result: PASSED. xUnit summary: 102 total, 102 succeeded, 0 failed, 0 skipped. The test run completed successfully after the Lesson 06 merge and therefore verifies the merged OPEN/ICommand source state.
- This is fresh post-merge evidence and is distinct from the historical 102/102 run in Section 14, which predates the Lesson 06 OPEN-constant refactor.

Manual Lesson 06 acceptance checks observed on 2026-12-03:
1. Closed Door blocks passage and requires a Key — PASSED. In a fresh game, GO EAST entered Gallery; a second GO EAST printed “The Iron Door is closed. You cannot pass.” and “You remain in Gallery.” OPEN IRON DOOR printed “The Iron Door is locked. You need its key.”
2. Collect the Lamp and compatible Iron Key, then open the Door — PASSED. TAKE LAMP and USE LAMP succeeded; GO NORTH entered the now-visible Archive; TAKE IRON KEY succeeded; GO SOUTH returned to Gallery; OPEN IRON DOOR printed “You unlock and open the Iron Door.” INVENTORY listed both Lamp and Iron Key, confirming the Key was not consumed.
3. Traverse the shared open Door in both directions and repeat OPEN — PASSED. GO EAST entered Storage and showed “WEST door: Iron Door (open)”; GO WEST returned to Gallery and showed “EAST door: Iron Door (open)”; OPEN IRON DOOR printed “The Iron Door is already open.” A further GO EAST / GO WEST round trip succeeded, confirming the open passage remained traversable in both directions.
4. Reject a missing object and malformed OPEN syntax — PASSED. In a fresh game in Gallery, OPEN MICROPHONE printed “There is no MICROPHONE to open in Gallery.” Bare OPEN printed “Use OPEN followed by an object name.” LOOK confirmed that the Iron Door remained locked; neither rejected command changed the Door state.
5. Grue precedence over a well-formed OPEN attempt — PASSED. In a fresh game, GO EAST and GO NORTH entered dark Archive; OPEN MICROPHONE printed “You reach for something in the darkness. Something reaches you first.” followed by “A Grue devours you. You have been defeated.” The normal missing-object lookup response did not appear, confirming the hazard precedes OpenCommand object lookup.
6. Malformed OPEN in darkness permits safe retreat — PASSED. In a separate fresh game, GO EAST and GO NORTH entered dark Archive; bare OPEN printed “Use OPEN followed by an object name.” without triggering the Grue; GO SOUTH safely returned the player to Gallery.

Input note:
- One attempted command, `inventury`, was rejected as an unknown command. The corrected `inventory` command worked and displayed the carried Lamp and Iron Key. This was a user input typo, not a game defect.

Lesson 06 requirement status impact:
- AGB-FR-014 is now IMPLEMENTED—VERIFIED: the current merged branch passes the automated exact-key, shared-Door and blocked-movement tests; manual checks confirmed closed-door blocking, locked feedback, successful key opening and retained Key ownership.
- AGB-FR-015 is now IMPLEMENTED—VERIFIED: the current merged branch passes the OPEN interface and key-use regressions; manual checks confirmed OPEN without the Key is rejected, OPEN with the carried Key unlocks the Door, and the Key remains in inventory.
- AGB-FR-016 is now IMPLEMENTED—VERIFIED: the current merged branch passes the unlocked-Door state-transition tests; manual checks confirmed repeated OPEN reports the already-open state and the same passage remains traversable in both directions.
- AGB-FR-006 retains IMPLEMENTED—VERIFIED with additional Lesson 06 evidence: a well-formed OPEN attempt in dark Archive is interrupted by the Grue before object lookup, while malformed OPEN is rejected before the hazard and permits retreat.
- AGB-NFR-005 remains PARTIAL. The post-merge build and 102/102 automated tests are verified, but README.md still lacks clear setup, build, test and run instructions.
- The six manual acceptance checks above are observed PASSES and, together with the post-merge build and 102/102 test run, close the documented Lesson 06 verification work.
- This closes Lesson 06 verification only; it does not close the entire course RTM. Outstanding Lesson 07–09 and broader course-level checks remain as listed in Section 7.

17. Lesson 07 Levers and World-State verification record (2026-12-03)
This record reviews the cumulative `lesson-10` branch and documents the Lesson 07 implementation and verification evidence as it existed before the Lesson 10 v1.8.0 interface refactor. It supplements the historical manual observations in Section 11.2; it does not rewrite those observations or claim that additional manual gameplay was performed during this RTM update. The dedicated `Room.Levers`, `PlaceLever` and `FindLever` API described below is a historical Lesson 07 snapshot and is superseded in the current branch by `Room.Interactables`, `PlaceInteractable` and `FindInteractable`, as documented in Section 21.

Source implementation reviewed:
- `src/AdventureGame/Lever.cs`: the Lever retains its source room, destination room and cardinal direction. `IsActivated` is derived from the source room's current neighbor reference. `TryActivate` refuses a repeated activation and otherwise delegates to `Room.Connect`.
- `src/AdventureGame/Room.cs`: rooms store Levers separately from collectible Items, expose a read-only Lever collection, reject null/blank/duplicate Lever placements, and support case-insensitive `FindLever` lookup.
- `src/AdventureGame/ICommand.cs`: `INTERACT` is declared as an ICommand verb.
- `src/AdventureGame/InteractCommand.cs`: the command validates that an object name is supplied, looks up a Lever in the current room, reports unavailable targets, and delegates activation to the selected Lever.
- `src/AdventureGame/Program.cs`: the cumulative world creates Storage and Workshop, places the Lever in Storage, registers InteractCommand, and displays each room mechanism as inactive or activated. The central darkness check occurs before command execution, preserving Grue precedence for well-formed INTERACT attempts in darkness.

Automated test coverage present in the cumulative branch:
- `LeverTests.Activation_ConnectsOriginalRoomsOnceAndAllowsRoundTrip`: verifies initially absent exits, reciprocal room references, no player movement during activation, repeated activation without a second state change, and travel in both directions.
- `LeverTests.Lever_CanControlPassageOutsideItsPlacementRoom`: verifies current-room Lever lookup and the resulting remote source/destination connection.
- `LeverTests.Room_SupportsMultipleNamedLeversWithIndependentEffects`: verifies multiple named mechanisms, independent passage effects, duplicate/invalid placement guards and mechanism display.
- `LeverTests.Lever_DirectActivationDoesNotRequirePlacement`: verifies direct Lever activation and reciprocal connection.
- `LeverTests.InteractCommand_ValidatesGrammarAndFindsLocalLever`: verifies the INTERACT verb, required object-name syntax, unavailable-target feedback and successful local Lever activation.
- `LeverTests.DisplayAndInventory_UseCorrectObjectCategories`: verifies that a Lever is displayed as a mechanism, is not a collectible Item, and changes the visible exit after activation.
- `GrueCommandTests.Lever_PassageAppearsOnlyAfterInteractionAndPersists`: verifies the passage is absent before interaction, appears after activation, remains traversable in both directions, and repeated interaction reports the already-open state.
- `GrueCommandTests.Interact_MalformedIsSafeButWellFormedIsFatalInDarkness`: verifies that a well-formed INTERACT attempt in dark Archive is interrupted by the Grue before normal target lookup, while malformed INTERACT is rejected safely and permits retreat.

Automated run evidence:
- Section 16 records the post-Lesson-06-merge `dotnet build` as PASSED and `dotnet test` as PASSED: 102 total, 102 succeeded, 0 failed, 0 skipped, using .NET 10.0.11 on 2026-12-03.
- The Lesson 07 test cases listed above are present in the cumulative `lesson-10` test sources reviewed for this update. This RTM update relies on the already-recorded post-merge 102/102 run; no new build or test command was executed as part of this documentation-only commit.

Manual evidence boundary:
- Section 11.2 records the observed manual sequence in which Storage initially had no NORTH exit, `INTERACT LEVER` opened the passage, and `GO NORTH` entered Workshop.
- Repeated activation, reciprocal return traversal and Grue precedence are supported here by the automated tests listed above. They are not newly represented as manual observations.

Lesson 07 requirement status impact:
- AGB-FR-001 is IMPLEMENTED—VERIFIED: the cumulative dungeon has multiple connected rooms, and the automated Lever round-trip test plus the recorded cumulative route verify the dynamically enabled reciprocal passage.
- AGB-FR-017 is IMPLEMENTED—VERIFIED: the automated suite covers INTERACT validation and lookup, Lever activation, repeated activation, reciprocal traversal, mechanism display and Grue precedence; the first activation and forward traversal also have manual evidence in Section 11.2.
- AGB-FR-006 remains IMPLEMENTED—VERIFIED, with the Lesson 07 malformed-versus-well-formed INTERACT darkness regression added to the recorded automated evidence.
- AGB-RULE-003 remains PARTIAL: session-level Lever/world-state persistence is covered, but this evidence is not a save/load test and does not establish every world-state persistence case.
- AGB-NFR-005 was PARTIAL at the time of this Lesson 07 record; its status is updated in Section 19 after README.md was completed.
- This record closes the documented Lesson 07 Lever/INTERACT verification work only. It does not close Lesson 08, Lesson 09 or the remaining broader course-level requirements.


18. Cross-feature world-state persistence verification (2026-12-03)

Scope:
- AGB-RULE-003 is assessed as persistence of implemented game-world state during one active play session: state remains changed after the player leaves and returns to a room, until another valid action changes it.
- The requirement wording does not specify saving progress to disk or restoring it after the application is restarted. This verification therefore makes no save/load or cross-process persistence claim.

New integration tests in `tests/AdventureGame.Tests/WorldStatePersistenceTests.cs`:
- `WorldStatePersistenceTests.DefeatedGoblin_RemainsDefeatedAfterLeavingAndReturning`: the player reaches Workshop, is wounded by the active Goblin while attempting the guarded exit, recovers with the Potion, and defeats the Goblin with the Weapon. The player then leaves Workshop, returns, and confirms the Goblin is no longer active and the guarded passage remains traversable.
- `WorldStatePersistenceTests.OpenedTreasureChest_RemainsOpenAndTreasureRemainsAvailableAfterReturning`: the player opens the Treasure Chest with the Chest Key, leaves Inner Hall, returns, confirms that the Treasure remains in the room and the Chest is still open, verifies that a second OPEN reports the already-open state, and takes the Treasure to reach Victory.

Related existing coverage:
- Item transfer and room/inventory persistence are covered by the Lesson 02 TAKE/DROP tests and manual drop/travel/retake evidence.
- Lamp, Door, Lever, Player health/Potion and Grue interactions are covered by the cumulative feature tests and evidence in Sections 11, 14, 16 and 17.
- The two new integration tests extend this coverage across room transitions for Goblin defeat and Treasure Chest state.

Automated verification evidence supplied by the user on 2026-12-03 from `C:\Users\Bryan\AdventureGame1`, .NET 10.0.11:
- `dotnet build`: PASSED. AdventureGame and AdventureGame.Tests built successfully.
- `dotnet test`: PASSED. xUnit summary: 104 total, 104 succeeded, 0 failed, 0 skipped.
- The test total increased from the previously recorded 102 to 104 after adding the two integration tests. The output supplied by the user confirms the cumulative suite passed; no manual gameplay run is claimed for these two scenarios.

Requirement status impact:
- AGB-RULE-003 is updated from PARTIAL to IMPLEMENTED—VERIFIED for the in-session persistence scope stated above.
- At the time of this Section 18 record, AGB-FR-020 remained IMPLEMENTED—UNVERIFIED because the fatal second guarded attempt when the player was already Wounded had not yet been recorded. Section 20 adds the later Goblin test review and updates the current status to IMPLEMENTED—VERIFIED.
- AGB-NFR-005 is updated in Section 19 after README.md was completed with setup, restore, build, test and run instructions.


19. README.md execution instructions and AGB-NFR-005 verification (2026-12-03)

Documentation update:
- Replaced the previous title/author-only README with a project guide.
- Documented the required .NET 10 SDK and Git prerequisite.
- Added clone instructions for the `lesson-10` branch and pull instructions for an existing local clone.
- Added commands to restore dependencies (`dotnet restore`), build the solution (`dotnet build`), run the full xUnit suite (`dotnet test`), run the test project directly, and launch the game (`dotnet run --project src/AdventureGame`).
- Documented the available gameplay commands and their basic purposes.
- Added the repository directory layout and descriptions of the source, test and RTM files.

Verification evidence:
- At the time this Section 19 entry was created, the latest recorded run was the 104/104 verification in Section 18. That result is historical and is superseded as the latest evidence by the post-sync user-confirmed build/test pass recorded in Section 23.
- The README update itself was documentation-only; no application or test source files changed. The later post-sync build/test success is recorded separately in Section 23.
- The README content was fetched from the updated `lesson-10` branch and confirmed to contain the setup, restore, build, test, run and command-reference sections.

Requirement status impact:
- AGB-NFR-005 is updated from PARTIAL to IMPLEMENTED—VERIFIED. The project has recorded successful build/test evidence and README.md now provides execution instructions.
- This status verifies documentation and the recorded source build/test state; it does not certify requirements outside AGB-NFR-005.

20. Lesson 08 Goblin source review and verification reconciliation (2026-12-03)

Scope:
- Review the Lesson 08 — Goblins v3.8.0 requirements against the cumulative `lesson-10` branch.
- The current `lesson-10` branch contains commit `1bb1fe0df301e93763b4e9fb1efffacbb3125899` (2026-12-02), titled “Lesson 08: Implemented and Verified.” The branch comparison confirms that this commit is included in the current branch history; no second source merge is required.

Source review:
- `PlayerHealth.cs` defines the mutually exclusive Healthy, Wounded and Defeated states. `Player.Health` has a private setter, `IsDefeated` is derived from Health, and `ReceiveGoblinAttack` controls the Healthy → Wounded → Defeated transitions.
- `Goblin.cs` stores its guarded direction and active state without owning a Room reference. `TryBlockPassage` checks that the same Goblin is registered in the Player's current Room; `TryDefeat` deactivates the registered Goblin when the Player uses a carried Weapon.
- `Room.cs` owns the read-only Goblin collection and provides `PlaceGoblin`, `FindGoblin` and `FindGuard`. Placement validates the Goblin, name, existing exit and duplicate guards.
- `Program.cs` connects Workshop EAST to Inner Hall, registers the Workshop Goblin, displays creatures only when the room is visible, and ends the game loop after a fatal outcome.
- `Player.TryMove` checks the existing exit and Door before consulting the Goblin guard; the guard check occurs before CurrentRoom or ReturnDirection changes. `GoCommand` suppresses the ordinary “remain in room” message for a fatal encounter.
- The Grue remains a separate command-start darkness hazard; it was not replaced by the Goblin encounter logic.

Automated test coverage present in the cumulative branch:
- `GoblinTests.Defeat_TransitionsDirectlyToTerminalHealth` (two theory cases).
- `GoblinTests.GuardedMovement_WoundsThenDefeatsWithoutMoving` verifies the first attack wounds the Player and the repeated guarded attempt defeats the Player without changing CurrentRoom or ReturnDirection.
- `GoblinTests.WoundedPlayer_CanLeaveThroughUnguardedExit` verifies that a Wounded Player can retreat through an unguarded exit.
- `GoblinTests.Placement_RejectsMissingExitAndDuplicateGuard` and `GoblinTests.Placement_AllowsDifferentGuardsOnDistinctExits` verify placement validation, distinct guards and the read-only collection.
- `GoblinTests.UnplacedGoblin_CannotAttackUntilRegistered` verifies unplaced, remote and unguarded cases.
- `GoblinTests.UnlitRoom_ConcealsRegisteredGoblinFromPlayerDisplay` verifies that a Goblin is hidden in an unlit room.
- `GrueCommandTests.Goblin_TwoGuardedAttemptsWoundThenEndTheSession`, `Goblin_WoundThenSouthRetreatDoesNotDefeat` and `Goblin_LookAndInventoryDoNotTriggerAnAttack` verify command-loop termination, retreat and non-triggering commands.
- `WorldStatePersistenceTests.DefeatedGoblin_RemainsDefeatedAfterLeavingAndReturning` verifies that a defeated Goblin remains defeated and no longer guards the exit after the Player leaves and re-enters Workshop.

Verification evidence:
- The user-supplied `dotnet build` and `dotnet test` run recorded in Section 18 passed on 2026-12-03. The xUnit summary was 104 total, 104 succeeded, 0 failed and 0 skipped.
- The Lesson 08 test files listed above are present in the current `lesson-10` branch and were part of the cumulative test suite represented by that 104/104 run.
- Manual first-hit Wounded behavior and Weapon defeat/post-defeat traversal remain recorded in Section 11.3. No separate manual second-hit fatality run is claimed; that edge case is verified by the automated domain and command-integration tests.
- No application source changes were needed during this review. This RTM update reconciles the earlier pending notes with the existing implementation and passing automated evidence.

Requirement status impact:
- AGB-FR-018, AGB-FR-019 and AGB-FR-020 are updated to IMPLEMENTED—VERIFIED for the Lesson 08 Goblin scope.
- AGB-FR-024 remains IMPLEMENTED—VERIFIED; the current evidence now explicitly includes the fatal Goblin command-loop test as well as the inherited Grue coverage.
- The Lesson 08 source and automated verification scope is complete on `lesson-10`. This does not claim support for additional creature types beyond the Goblin and the separately implemented Grue.


21. Lesson 10 Treasure Chests and Victory source review and verification reconciliation (2026-12-03)

Scope:
- Reviewed Lesson 10 — Treasure Chests and Victory v1.8.0 against the cumulative `lesson-10` branch and the current Game Bible requirements AGB-FR-014–017, AGB-FR-021–023, AGB-FR-005–006, AGB-FR-009–011 and AGB-RULE-001–005.
- The original Chest/Victory implementation is present in commit `940126c5d5ff32a3a971100f6c8b1424aa4a2fda` (2026-11-30), titled “Lesson 10: Implemented and Verified.” The final current-branch integration is commit `23afe6a506124122d48e3850d64f46ebeb80a945`, titled “Complete lesson 10 integration and tests”; it adds the Lesson 10 v1.8.0 IInteractable refactor and its regression coverage.

Source implementation reviewed:
- `src/AdventureGame/IOpenable.cs`: defines the shared opening capability through `Name` and `TryOpen(Player, out message)`.
- `src/AdventureGame/Door.cs`: implements `IOpenable`, preserving the existing Door/key/open-passage behavior.
- `src/AdventureGame/TreasureChest.cs`: implements `IOpenable`; owns the exact required Key reference, `IsLocked`, `IsOpen` and `ContainedTreasure`; rejects defeated, remote, unregistered, already-open, wrong-Key and empty-Chest cases before changing state; releases the existing Treasure reference to `Location.PlaceItem` exactly once.
- `src/AdventureGame/Room.cs`: `PlaceChest` validates the Chest's designated Room and prevents a second Chest; `FindOpenable` resolves either a Door or the local Chest. The current Lesson 10 v1.8.0 API also stores mechanisms in `List<IInteractable>`, exposes the read-only `Interactables` collection, and provides `PlaceInteractable`/`FindInteractable` instead of the earlier dedicated Lever collection.
- `src/AdventureGame/OpenCommand.cs`: resolves `IOpenable` rather than assuming every openable object is a Door, preserving the existing `OPEN` command contract.
- `src/AdventureGame/Program.cs`: constructs the Chest Key and designated Treasure, places the Chest in Inner Hall, displays Chest state through `ShowRoom`, and derives Victory from `player.Carries(treasure)` after command execution. Opening the Chest alone does not end the game. It registers the Lever through `storage.PlaceInteractable(lever)` and displays all registered mechanisms through `room.Interactables`, without a concrete Lever-specific display loop.

Additional Lesson 10 v1.8.0 interaction-capability implementation reviewed:
- `src/AdventureGame/IInteractable.cs`: defines the `Name`, `Status` and `TryInteract(out message)` capability contract.
- `src/AdventureGame/Lever.cs`: implements `IInteractable`; `Status` is derived from `IsActivated`, and `TryInteract` delegates to the existing `TryActivate` operation so the passage rule remains in one place.
- `src/AdventureGame/InteractCommand.cs`: looks up an `IInteractable` in the Player's current Room and invokes `TryInteract`, rather than looking up a concrete Lever.
- `src/AdventureGame/Room.cs`: exposes a read-only `IReadOnlyList<IInteractable>` through `Interactables`; `PlaceInteractable` validates and registers mechanisms; `FindInteractable` performs case-insensitive local lookup.
- `tests/AdventureGame.Tests/InteractableTest.cs`: `InteractableTests.Room_RegistersDifferentInteractiveTypesAndDispatchesByCapability` places a Lever and a separate test-only `TestMechanism` in the same Room, then verifies that the same `InteractCommand` dispatches both implementations through `IInteractable`. This is direct evidence of interface-based abstraction and polymorphic dispatch.

Automated test coverage present in the current branch:
- `tests/AdventureGame.Tests/TreasureChestTests.cs`: `Chest_BeginsLockedWithContainedTreasureAndRejectsLookalikeKey`; `Chest_OpeningReleasesSameItemOnceAndTakeMovesItToPlayer`; `Chest_UnplacedAndRemoteCallsCannotReleaseTreasure`; `Room_RejectsWrongOrDuplicateChestPlacement`; `Room_FindOpenableRetainsIronDoorAndFindsTheChest`; `VictoryCondition_RequiresTheDesignatedTreasureReference`; and `Chest_IsHiddenInUnlitRoomAndDoesNotEnterItemCollection`.
- `tests/AdventureGame.Tests/GrueCommandTests.cs`: `Treasure_LockedThenReleasedAndTakenEndsGameInVictory`; `Treasure_OpeningWithoutTakeDoesNotWin`; and `Open_UnsafeWellFormedAttemptInDarknessIsInterrupted` cover full command integration, the no-premature-Victory boundary, and inherited Grue precedence.
- `tests/AdventureGame.Tests/WorldStatePersistenceTests.cs`: `OpenedTreasureChest_RemainsOpenAndTreasureRemainsAvailableAfterReturning` verifies that Chest-open state and the released Treasure persist after leaving and re-entering Inner Hall.

Verification evidence:
- Section 18's 104/104 result is historical and predates the final IInteractable integration commit `23afe6a`. The user has since confirmed that `dotnet build` and `dotnet test` both passed after synchronizing the current branch; the latest confirmation is recorded in Section 23, and its exact xUnit total was not supplied.
- No build/test command was executed by this RTM documentation update itself; the post-sync result in Section 23 is explicitly attributed to the user's report.
- Manual end-to-end gameplay collected the Chest Key, opened the Treasure Chest, took the Treasure and printed “You recovered the Treasure. Victory!” (Sections 11.4–11.5).

Manual evidence boundary:
- The current manual record establishes the successful end-to-end winning path. It does not separately claim a manual `OPEN TREASURE CHEST` attempt without the Key, repeated Chest opening, opening-without-taking followed by QUIT, or debugger inspection of the Treasure reference at all three locations.
- Those negative, repeat, no-premature-win and identity cases are covered by the automated tests listed above. The distinction between manual observations and automated assertions is retained.

Requirement status impact:
- AGB-FR-021, AGB-FR-022 and AGB-FR-023 are added to the consolidated matrix and marked IMPLEMENTED—VERIFIED based on the source review, focused automated tests in the recorded cumulative run, and the manual end-to-end Victory path.
- AGB-FR-014–016 are extended to include the Chest and shared `IOpenable` contract; the Door path is covered by a compatibility regression. AGB-FR-017 is updated to the current `IInteractable` API and the generalized mechanism collection/dispatch.
- AGB-FR-005–006 and AGB-FR-009–011 gain Chest visibility, Grue precedence and Treasure transfer evidence.
- AGB-RULE-001 remains PARTIAL because the general cross-Room duplicate-reference setup gap remains. AGB-RULE-004 remains PARTIAL because not every possible unsupported object/action combination has been exhaustively covered.
- No gameplay source changes were required for this RTM update; this section records the implementation already present on `lesson-10`.

22. Capstone submission readiness (separate from the Game Bible RTM)

Source: `COMP2400 - Project 01 - Adventure Game Capstone Instructions v1.2.3`, revision 2026.11.30.1. This section tracks graded submission artifacts; it does not change the status of the Game Bible requirements above.

Grading safeguards:
- The instructions specify a 10-point deduction for each late day or fraction, up to 50 points; a 15-point deduction for reading from a script or not showing the student's face in the Code-Walkthrough; and automatic zero for broken/private GitHub or YouTube links, a repository that does not clone/build, poor or absent audio/video, or copying another student's repository.

GitHub Repository — 30 points:
- Repository: `https://github.com/bryannievesdejesus680-cmyk/AdventureGame1` (public; default branch `lesson-10`).
- The repository contains the solution, `.gitignore`, game source, test project, incremental lesson commit history, `RTM.MD`, and execution guidance in `README.MD`.
- The repository root now contains `README.MD` with the exact uppercase extension specified by the Capstone instructions. The path was renamed and verified on the `lesson-10` branch; the guide content and its directory-tree self-reference use the same uppercase filename.
- Recorded verification: Section 23 records the user's post-sync confirmation that `dotnet build` and `dotnet test` passed. The exact xUnit total was not supplied; Section 18's 104/104 result is historical. The Demo Video must show `git clone`, `dotnet restore`, `dotnet build`, `dotnet test` and `dotnet run`.

Demo Video — 30 points:
- Required length: 5–7 minutes.
- Reproducibility (5 points): in less than one minute, demonstrate successful `git clone`, `dotnet restore`, `dotnet build`, `dotnet test` and `dotnet run`.
- Baseline Demonstration Scenario (25 points): use approximately 4–6 minutes to show all required game features in the order specified by the GDD.
- Status: PENDING RECORDING AND PUBLICATION. The required gameplay behaviors have implementation and manual/test evidence in Sections 11, 20, 21 and 23, but no final YouTube Demo Video link is recorded in this RTM.
- Sequence clarification: the user confirms that the mismatch in the professor's numbered demonstration order was a minor ordering error, not a world-map defect. Follow the actual playable dependency: open the Iron Door, reach Storage, use `INTERACT LEVER`, enter Workshop, and then encounter the Goblin. No world-topology change is required for this issue.

Code-Walkthrough Video — 40 points:
- Required length: 10–15 minutes.
- OOP concepts (20 points): explain concepts demonstrated in the actual source, including encapsulation, inheritance, interfaces/abstraction and polymorphism. The walkthrough will use `IInteractable` and `IOpenable` as concrete examples of abstraction through capability contracts.
- Two command lifecycles (20 points): trace two non-`QUIT` commands from `Program.Main` through the called objects and back to `Program.Main`. Suitable paths include `GO EAST` through `GoCommand` and `Player.TryMove`, and `USE LAMP` through `UseCommand`, `Player.FindItem`, `Lamp.TryUse` and `Lamp.Toggle`. `INTERACT LEVER` is an additional useful example for explaining `IInteractable` dispatch.
- OOP source-accuracy note: the current repository does not contain an abstract class. `Item` is concrete and `TryUse` is virtual; neither makes `Item` an abstract base class. The student's selected approach is to explain abstraction using the implemented `IInteractable` and `IOpenable` interfaces, while accurately distinguishing interface-based abstraction from the separate C# abstract-class construct. Do not claim that an abstract class exists or add one solely to create an example that is not part of the current design.
- Required presentation: use OBS with the student's face visible as webcam picture-in-picture while the IDE/browser remains readable. The suggested allocation is about 5 minutes for OOP concepts and 5 minutes for the two command lifecycles. Do not read from a script; consulting a checklist or outline is allowed, but the explanation must be in the student's own words and grounded in the visible code.
- Status: PENDING RECORDING AND PUBLICATION. No final YouTube Code-Walkthrough link is recorded in this RTM.

Shared video and publication requirements:
- Both YouTube videos must be Public or Unlisted, not Private; test each link in an Incognito/InPrivate window or another browser.
- Both recordings must have clear audio and video.
- Closed Captions (CC) are mandatory on both videos. Set the correct spoken language, allow automatic captions if available, review and correct errors, and verify that a selectable, readable caption track is present. If automatic captions fail, upload corrected captions manually.
- The Demo Video may be cut or time-lapsed to remove waiting. The Code-Walkthrough must retain continuous, readable IDE/browser screen sharing and webcam picture-in-picture.
- Status: PENDING FINAL RECORDINGS, CC REVIEW AND LINK CHECK.

Optional bonus:
- The Dungeon Map (`MAP`) feature is optional and worth up to 10 bonus points only if it is implemented, demonstrated and explained. It is not required for the baseline Capstone submission.

23. Lesson 10 v1.8.0 integration and post-sync build/test confirmation (2026-12-03)

Branch state:
- The reviewed `lesson-10` branch head is `23afe6a506124122d48e3850d64f46ebeb80a945`, titled “Complete lesson 10 integration and tests.”
- This commit integrates the Lesson 10 v1.8.0 `IInteractable` refactor across `IInteractable.cs`, `InteractCommand.cs`, `Lever.cs`, `Program.cs`, `Room.cs`, and the associated command, item-use, Lever, Grue and world-state tests.

Current implementation confirmation:
- `IInteractable` defines `Name`, `Status` and `TryInteract`.
- `Lever` implements `IInteractable`; its status is derived from the current passage state, and its interface operation delegates to `TryActivate`.
- `Room` stores mechanisms as `IInteractable`, exposes the read-only `Interactables` collection, and provides `PlaceInteractable` and `FindInteractable`.
- `InteractCommand` resolves a local `IInteractable` and dispatches through the interface. `Program` registers the Lever through `PlaceInteractable` and displays mechanisms through the interface collection.
- The new `InteractableTests.Room_RegistersDifferentInteractiveTypesAndDispatchesByCapability` test verifies that a Lever and a different test mechanism can coexist in one Room and respond through the same command contract.
- The former dedicated `Room.Levers`, `PlaceLever` and `FindLever` API is no longer the current source API. Section 17 retains those names only as historical Lesson 07 evidence.

Post-sync verification reported by the user:
- `dotnet build`: PASSED after synchronizing the current `lesson-10` branch.
- `dotnet test`: PASSED after synchronizing the current `lesson-10` branch.
- The current xUnit total, passed count, failed count and skipped count were not included in the user's confirmation. No numeric result is inferred. The 104/104 result in Section 18 remains a historical, separately documented run.
- No new manual gameplay session is claimed as part of this post-sync verification.
- This RTM revision changes documentation only; it does not change gameplay source or test code and does not itself execute build/test commands.

Requirement status impact:
- AGB-FR-002 now describes the current generalized mechanism display through `Room.Interactables`.
- AGB-FR-017 is reconciled with the current `IInteractable` contract, generalized Room collection, command dispatch and automated test.
- AGB-NFR-005 remains IMPLEMENTED—VERIFIED, with the latest post-sync build/test success recorded here and the execution guide retained in `README.MD`.
- Lesson 10 v1.8.0 source integration is present on the synchronized branch. The remaining Capstone deliverables are the two videos, their reviewed Closed Captions, and public/unlisted link verification. The demonstration sequence clarification, abstraction explanation approach and exact `README.MD` filename are recorded in Sections 22 and 24.

24. Capstone clarifications and README.MD filename correction (2026-12-03)

User clarifications and resulting project record:
- Demonstration sequence: the user clarifies that the mismatch in the professor's numbered feature order was a minor sequencing error in the instructions, not a defect in the dungeon topology. The actual map progression is valid: open the Iron Door, reach Storage, execute `INTERACT LEVER`, enter Workshop, and then encounter the Goblin. No game-code or world-topology change is required for this issue. Section 22 and the Next Verification Actions list reflect this clarification.
- Abstraction for the Code-Walkthrough: the user will explain the concept of abstraction using the implemented interface contracts `IInteractable` and `IOpenable`. The current source does not contain an abstract class: `Item` is concrete and its `TryUse` member is virtual. The walkthrough must accurately distinguish abstraction as a design concept from the separate C# abstract-class construct and must not claim that an abstract class exists. No abstract class is being added solely for the video.
- README filename: the Capstone deliverable requires `README.MD` with an uppercase extension. The repository previously contained `README.md`; it has now been renamed to `README.MD` on `lesson-10`. The content is preserved, and the directory-tree self-reference was updated to the uppercase path. The repository root was fetched after the change and verified to contain `README.MD` and no `README.md`.
- Video deliverables: the Demo Video (5–7 minutes) and Code-Walkthrough Video (10–15 minutes) have not yet been recorded or published. Their status remains PENDING; Closed Captions, publication visibility and link checks remain outstanding.

Change and verification boundary:
- The README filename correction changes documentation/file naming only. The RTM revision changes documentation only. No gameplay source files or automated test files were changed.
- The most recent user-reported `dotnet build` and `dotnet test` successes remain recorded in Section 23. They were not rerun as part of this documentation and filename correction.
