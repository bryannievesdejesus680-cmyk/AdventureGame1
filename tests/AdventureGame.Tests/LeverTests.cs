using System;
using System.IO;
using Xunit;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class LeverTests
{
	[Fact]
	public void Activation_ConnectsOriginalRoomsOnceAndAllowsRoundTrip()
	{
		Room storage = new Room("Storage", "A lit storeroom.");
		Room workshop = new Room("Workshop", "A lit workshop.");
		Lever lever = new Lever("Lever", storage, workshop, Room.NORTH);
		storage.PlaceLever(lever);
		Player player = new Player(storage);

		Assert.Null(storage.GetNeighbor(Room.NORTH));
		Assert.Null(workshop.GetNeighbor(Room.SOUTH));
		Assert.False(lever.IsActivated);
		Assert.False(player.TryMove(Room.NORTH, out _));
		Assert.Same(storage, player.CurrentRoom);
		Assert.Null(player.ReturnDirection);

		Assert.True(lever.TryActivate(player, out string enabled));
		Assert.Equal("You pull the Lever. A new passage opens to the NORTH.", enabled);
		Assert.True(lever.IsActivated);
		Assert.Same(workshop, storage.GetNeighbor(Room.NORTH));
		Assert.Same(storage, workshop.GetNeighbor(Room.SOUTH));
		Assert.Same(storage, player.CurrentRoom);
		Assert.Null(player.ReturnDirection);

		Assert.False(lever.TryActivate(player, out string repeated));
		Assert.Equal("The Lever has already opened the passage.", repeated);
		Assert.Same(workshop, storage.GetNeighbor(Room.NORTH));
		Assert.Same(storage, workshop.GetNeighbor(Room.SOUTH));

		Assert.True(player.TryMove(Room.NORTH, out _));
		Assert.Same(workshop, player.CurrentRoom);
		Assert.Equal(Room.SOUTH, player.ReturnDirection);
		Assert.True(player.TryMove(Room.SOUTH, out _));
		Assert.Same(storage, player.CurrentRoom);
		Assert.Equal(Room.NORTH, player.ReturnDirection);
	}

	[Fact]
	public void Lever_RejectsRemoteUseAndInvalidPlacement()
	{
		Room storage = new Room("Storage", "A lit storeroom.");
		Room workshop = new Room("Workshop", "A lit workshop.");
		Room gallery = new Room("Gallery", "A lit gallery.");
		Lever lever = new Lever("Lever", storage, workshop, Room.NORTH);
		storage.PlaceLever(lever);
		Player player = new Player(gallery);

		Assert.False(lever.TryActivate(player, out string message));
		Assert.Contains("must be in Storage", message);
		Assert.False(lever.IsActivated);
		Assert.Null(storage.GetNeighbor(Room.NORTH));
		Assert.Null(workshop.GetNeighbor(Room.SOUTH));
		Assert.Same(lever, storage.Lever);

		Assert.Throws<InvalidOperationException>(() => gallery.PlaceLever(lever));
		Assert.Null(gallery.Lever);
		Lever other = new Lever("Other Lever", storage, workshop, Room.NORTH);
		Assert.Throws<InvalidOperationException>(() => storage.PlaceLever(other));
		Assert.Same(lever, storage.Lever);
	}

	[Fact]
	public void Lever_MustBePlacedBeforeDirectActivation()
	{
		Room storage = new Room("Storage", "A lit storeroom.");
		Room workshop = new Room("Workshop", "A lit workshop.");
		Lever lever = new Lever("Lever", storage, workshop, Room.NORTH);
		Player player = new Player(storage);

		Assert.False(lever.TryActivate(player, out string message));
		Assert.Contains("must be placed in Storage", message);
		Assert.False(lever.IsActivated);
		Assert.Null(storage.GetNeighbor(Room.NORTH));
		Assert.Null(workshop.GetNeighbor(Room.SOUTH));

		storage.PlaceLever(lever);
		Assert.True(lever.TryActivate(player, out _));
		Assert.Same(workshop, storage.GetNeighbor(Room.NORTH));
		Assert.Same(storage, workshop.GetNeighbor(Room.SOUTH));
	}

	[Fact]
	public void InteractCommand_ValidatesGrammarAndFindsLocalLever()
	{
		Room storage = new Room("Storage", "A lit storeroom.");
		Room workshop = new Room("Workshop", "A lit workshop.");
		Lever lever = new Lever("Lever", storage, workshop, Room.NORTH);
		storage.PlaceLever(lever);
		Player player = new Player(storage);
		ICommand command = new InteractCommand();

		Assert.Equal(ICommand.INTERACT, command.Verb);
		Assert.False(command.HasValidArguments(new[] { ICommand.INTERACT }, out _));
		Assert.True(command.HasValidArguments(new[] { ICommand.INTERACT, "BRASS", "LEVER" }, out _));

		string unavailable = Capture(() => command.Execute(player, "MICROPHONE"));
		Assert.Contains("You cannot interact with MICROPHONE here.", unavailable);
		Assert.Null(storage.GetNeighbor(Room.NORTH));

		string activation = Capture(() => command.Execute(player, "LEVER"));
		Assert.Contains("You pull the Lever.", activation);
		Assert.Same(workshop, storage.GetNeighbor(Room.NORTH));
	}

	[Fact]
	public void DisplayAndInventory_UseCorrectObjectCategories()
	{
		Room storage = new Room("Storage", "A lit storeroom.");
		Room workshop = new Room("Workshop", "A lit workshop.");
		Lever lever = new Lever("Lever", storage, workshop, Room.NORTH);
		storage.PlaceLever(lever);
		Player player = new Player(storage);

		Assert.Empty(storage.Items);
		Assert.False(player.TryTake("Lever", out _));
		Assert.Empty(player.Inventory);

		string before = Capture(() => Program.ShowRoom(player));
		Assert.Contains("Mechanism: Lever (inactive)", before);
		Assert.Contains("NORTH: (none)", before);

		Assert.True(lever.TryActivate(player, out _));
		string after = Capture(() => Program.ShowRoom(player));
		Assert.Contains("Mechanism: Lever (activated)", after);
		Assert.Contains("NORTH: Workshop", after);
		Assert.Empty(storage.Items);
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