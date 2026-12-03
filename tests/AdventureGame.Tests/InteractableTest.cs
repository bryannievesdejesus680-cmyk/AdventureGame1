
using System;
using System.IO;
using Xunit;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class InteractableTests
{
	[Fact]
	public void Room_RegistersDifferentInteractiveTypesAndDispatchesByCapability()
	{
		Room storage = new Room("Storage", "A lit storeroom.");
		Room workshop = new Room("Workshop", "A lit workshop.");

		Lever lever = new Lever(
				"Lever", storage, workshop, Room.NORTH);

		TestMechanism mechanism = new TestMechanism("Pressure Plate");

		storage.PlaceInteractable(lever);
		storage.PlaceInteractable(mechanism);

		// Both mechanisms are registered in the same Room.
		Assert.Equal(2, storage.Interactables.Count);

		Assert.Same(lever, storage.FindInteractable("LEVER"));
		Assert.Same(mechanism, storage.FindInteractable("pressure plate"));

		// Both objects implement the same interface.
		Assert.IsAssignableFrom<IInteractable>(lever);
		Assert.IsAssignableFrom<IInteractable>(mechanism);

		Player player = new Player(storage);
		ICommand command = new InteractCommand();

		// Interact with the Lever.
		string leverOutput = Capture(() =>
				command.Execute(player, "LEVER"));

		Assert.Contains("You pull the Lever", leverOutput);
		Assert.Equal("activated", lever.Status);

		Assert.Same(workshop, storage.GetNeighbor(Room.NORTH));

		// Interact with the different mechanism.
		string mechanismOutput = Capture(() =>
				command.Execute(player, "PRESSURE PLATE"));

		Assert.Contains("You activate the Pressure Plate.", mechanismOutput);
		Assert.Equal("activated", mechanism.Status);

		// Each mechanism maintains its own state.
		Assert.Equal("activated", lever.Status);
		Assert.Equal("activated", mechanism.Status);
	}

	private sealed class TestMechanism : IInteractable
	{
		private bool _isActivated;

		public string Name { get; }

		public string Status =>
				_isActivated ? "activated" : "inactive";

		public TestMechanism(string name)
		{
			Name = name;
		}

		public bool TryInteract(out string message)
		{
			if (_isActivated)
			{
				message = $"The {Name} has already been activated.";
				return false;
			}

			_isActivated = true;
			message = $"You activate the {Name}.";
			return true;
		}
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
