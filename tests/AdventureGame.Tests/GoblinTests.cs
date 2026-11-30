using System;
using System.IO;
using Xunit;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class GoblinTests
{
	[Fact]
	public void GuardedMovement_WoundsThenDefeatsWithoutMoving()
	{
		Room storage = new Room("Storage", "A lit storeroom.");
		Room workshop = new Room("Workshop", "A lit workshop.");
		Room hall = new Room("Inner Hall", "A lit hall.");
		storage.Connect(Room.NORTH, workshop);
		workshop.Connect(Room.EAST, hall);

		Goblin goblin = new Goblin("Goblin", workshop, Room.EAST);
		workshop.PlaceGoblin(goblin);
		Player player = new Player(storage);

		Assert.True(player.TryMove(Room.NORTH, out _));
		Assert.Same(workshop, player.CurrentRoom);
		Assert.Equal(Room.SOUTH, player.ReturnDirection);
		Assert.Equal(PlayerCondition.Healthy, player.Condition);
		Assert.False(player.IsDefeated);
		Assert.Same(goblin, workshop.FindActiveGuard(Room.EAST));

		Assert.False(player.TryMove(Room.EAST, out string first));
		Assert.Contains("You are Wounded.", first);
		Assert.Equal(PlayerCondition.Wounded, player.Condition);
		Assert.False(player.IsDefeated);
		Assert.Same(workshop, player.CurrentRoom);
		Assert.Equal(Room.SOUTH, player.ReturnDirection);

		Assert.False(player.TryMove(Room.EAST, out string second));
		Assert.Contains("You have been defeated.", second);
		Assert.Equal(PlayerCondition.Wounded, player.Condition);
		Assert.True(player.IsDefeated);
		Assert.Same(workshop, player.CurrentRoom);
		Assert.Equal(Room.SOUTH, player.ReturnDirection);
	}

	[Fact]
	public void WoundedPlayer_CanLeaveThroughUnguardedExit()
	{
		Room storage = new Room("Storage", "A lit storeroom.");
		Room workshop = new Room("Workshop", "A lit workshop.");
		Room hall = new Room("Inner Hall", "A lit hall.");
		storage.Connect(Room.NORTH, workshop);
		workshop.Connect(Room.EAST, hall);
		Goblin goblin = new Goblin("Goblin", workshop, Room.EAST);
		workshop.PlaceGoblin(goblin);
		Player player = new Player(workshop);

		Assert.False(player.TryMove(Room.EAST, out _));
		Assert.Equal(PlayerCondition.Wounded, player.Condition);
		Assert.Null(player.ReturnDirection);
		Assert.True(player.TryMove(Room.SOUTH, out string moved));
		Assert.Contains("You move SOUTH to Storage.", moved);
		Assert.Same(storage, player.CurrentRoom);
		Assert.Equal(Room.NORTH, player.ReturnDirection);
		Assert.Equal(PlayerCondition.Wounded, player.Condition);
		Assert.False(player.IsDefeated);
	}

	[Fact]
	public void Placement_RejectsWrongRoomMissingExitAndDuplicateGuard()
	{
		Room workshop = new Room("Workshop", "A lit workshop.");
		Room hall = new Room("Inner Hall", "A lit hall.");
		Room gallery = new Room("Gallery", "A lit gallery.");
		Goblin goblin = new Goblin("Goblin", workshop, Room.EAST);

		Assert.Throws<InvalidOperationException>(() => workshop.PlaceGoblin(goblin));
		Assert.Empty(workshop.Goblins);
		workshop.Connect(Room.EAST, hall);
		Assert.Throws<InvalidOperationException>(() => gallery.PlaceGoblin(goblin));
		Assert.Empty(gallery.Goblins);

		workshop.PlaceGoblin(goblin);
		Assert.Single(workshop.Goblins);
		Assert.Same(goblin, workshop.Goblins[0]);
		Assert.Throws<InvalidOperationException>(() => workshop.PlaceGoblin(goblin));
		Assert.Throws<InvalidOperationException>(() =>
			workshop.PlaceGoblin(new Goblin("Other Goblin", workshop, Room.EAST)));
		Assert.Single(workshop.Goblins);
	}

	[Fact]
	public void Placement_AllowsDifferentGuardsOnDistinctExits()
	{
		Room workshop = new Room("Workshop", "A lit workshop.");
		Room eastHall = new Room("East Hall", "A lit eastern hall.");
		Room northHall = new Room("North Hall", "A lit northern hall.");
		workshop.Connect(Room.EAST, eastHall);
		workshop.Connect(Room.NORTH, northHall);

		Goblin eastGuard = new Goblin("East Goblin", workshop, Room.EAST);
		Goblin northGuard = new Goblin("North Goblin", workshop, Room.NORTH);
		workshop.PlaceGoblin(eastGuard);
		workshop.PlaceGoblin(northGuard);

		Assert.Equal(2, workshop.Goblins.Count);
		Assert.Same(eastGuard, workshop.FindActiveGuard(Room.EAST));
		Assert.Same(northGuard, workshop.FindActiveGuard(Room.NORTH));
		Assert.Contains(eastGuard, workshop.Goblins);
		Assert.Contains(northGuard, workshop.Goblins);

		Assert.Throws<InvalidOperationException>(() =>
			workshop.PlaceGoblin(new Goblin("Other Goblin", workshop, Room.EAST)));
		Assert.Equal(2, workshop.Goblins.Count);
		Assert.Same(eastGuard, workshop.FindActiveGuard(Room.EAST));
		Assert.Same(northGuard, workshop.FindActiveGuard(Room.NORTH));
	}

	[Fact]
	public void UnplacedGoblin_CannotAttackUntilRegistered()
	{
		Room workshop = new Room("Workshop", "A lit workshop.");
		Room hall = new Room("Inner Hall", "A lit hall.");
		workshop.Connect(Room.EAST, hall);
		Goblin goblin = new Goblin("Goblin", workshop, Room.EAST);
		Player player = new Player(workshop);
		Player remotePlayer = new Player(hall);

		Assert.Null(workshop.FindActiveGuard(Room.EAST));
		Assert.False(goblin.TryBlockPassage(player, Room.EAST, out string unplaced));
		Assert.Equal(string.Empty, unplaced);
		Assert.Equal(PlayerCondition.Healthy, player.Condition);
		Assert.False(player.IsDefeated);
		Assert.Same(workshop, player.CurrentRoom);
		Assert.Null(player.ReturnDirection);

		workshop.PlaceGoblin(goblin);
		Assert.Same(goblin, workshop.FindActiveGuard(Room.EAST));
		Assert.False(goblin.TryBlockPassage(player, Room.SOUTH, out _));
		Assert.False(goblin.TryBlockPassage(remotePlayer, Room.EAST, out _));
		Assert.Equal(PlayerCondition.Healthy, player.Condition);
		Assert.Equal(PlayerCondition.Healthy, remotePlayer.Condition);
		Assert.False(remotePlayer.IsDefeated);
		Assert.Same(hall, remotePlayer.CurrentRoom);
		Assert.Null(remotePlayer.ReturnDirection);

		Assert.True(goblin.TryBlockPassage(player, Room.EAST, out string first));
		Assert.Contains("You are Wounded.", first);
		Assert.Equal(PlayerCondition.Wounded, player.Condition);
		Assert.False(player.IsDefeated);
		Assert.True(goblin.TryBlockPassage(player, Room.EAST, out string second));
		Assert.Contains("You have been defeated.", second);
		Assert.True(player.IsDefeated);
		Assert.Same(workshop, player.CurrentRoom);
		Assert.Null(player.ReturnDirection);
	}

	[Fact]
	public void UnlitRoom_ConcealsRegisteredGoblinFromPlayerDisplay()
	{
		Room darkRoom = new Room("Dark Hall", "A hidden hall.", false);
		Room hall = new Room("Inner Hall", "A lit hall.");
		darkRoom.Connect(Room.EAST, hall);
		Goblin goblin = new Goblin("Goblin", darkRoom, Room.EAST);
		darkRoom.PlaceGoblin(goblin);
		Player player = new Player(darkRoom);

		string playerView = Capture(() => Program.ShowRoom(player));
		Assert.Same(goblin, darkRoom.FindActiveGuard(Room.EAST));

		Assert.Contains("It is dark. You cannot see the room or its contents.", playerView);
		Assert.DoesNotContain("Creature: Goblin", playerView);
		Assert.DoesNotContain("A hidden hall.", playerView);
		Assert.DoesNotContain("Inner Hall", playerView);
	}

	private static string Capture(Action action)
	{
		TextWriter original = Console.Out;
		using StringWriter output = new StringWriter();

		try
		{
			Console.SetOut(output);
			action();
		}
		finally
		{
			Console.SetOut(original);
		}

		return output.ToString();
	}
}