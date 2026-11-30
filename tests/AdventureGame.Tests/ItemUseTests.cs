using System;
using Xunit;

namespace AdventureGame.Tests;

public class ItemUseTests
{
	[Fact]
	public void VirtualUse_SelectsLampOverrideAndOrdinaryItemFallback()
	{
		Room gallery = new Room("Gallery", "A lit gallery.");
		Lamp lamp = new Lamp("Lamp", "An oil lamp.");
		Item coin = new Item("Old Coin", "A worn coin.");
		gallery.PlaceItem(lamp);
		gallery.PlaceItem(coin);
		Player player = new Player(gallery);
		Assert.True(player.TryTake("Lamp", out _));
		Assert.True(player.TryTake("Old Coin", out _));

		Item selected = lamp;
		Assert.True(selected.TryUse(player, out _));
		Assert.True(lamp.IsOn);
		Assert.True(selected.TryUse(player, out _));
		Assert.False(lamp.IsOn);

		selected = coin;
		Assert.False(selected.TryUse(player, out string message));
		Assert.Contains("cannot use", message);
	}

	[Fact]
	public void Lamp_VirtualUseRejectsUncarriedLampAndPreservesOtherLight()
	{
		Room archive = new Room("Archive", "A dark archive.", false);
		Lamp lamp = new Lamp("Lamp", "An oil lamp.");
		Lamp spare = new Lamp("Spare Lamp", "Another oil lamp.");
		archive.PlaceItem(lamp);
		archive.PlaceItem(spare);
		Player player = new Player(archive);
		Item selected = lamp;
		Assert.False(selected.TryUse(player, out _));
		Assert.False(lamp.IsOn);
		Assert.True(player.TryTake("Lamp", out _));
		Assert.True(player.TryTake("Spare Lamp", out _));
		Assert.True(selected.TryUse(player, out _));
		Assert.True(spare.TryUse(player, out _));
		Assert.True(selected.TryUse(player, out string message));
		Assert.DoesNotContain("The room falls dark.", message);
		Assert.True(Program.HasLight(player));
		Assert.True(spare.TryUse(player, out message));
		Assert.Contains("The room falls dark.", message);
		Assert.False(Program.HasLight(player));
	}

	[Fact]
	public void Potion_HealsWoundedPlayerAndConsumesOnlyThatInstance()
	{
		Room workshop = new Room("Workshop", "A lit workshop.");
		Room hall = new Room("Inner Hall", "A lit hall.");
		workshop.Connect(Room.EAST, hall);
		Goblin goblin = new Goblin("Goblin", workshop, Room.EAST);
		workshop.PlaceGoblin(goblin);
		Potion potion = new Potion("Potion", "A healing vial.");
		Item coin = new Item("Old Coin", "A worn coin.");
		workshop.PlaceItem(potion);
		workshop.PlaceItem(coin);
		Player player = new Player(workshop);
		Assert.True(player.TryTake("Potion", out _));
		Assert.True(player.TryTake("Old Coin", out _));
		Assert.False(player.TryMove(Room.EAST, out _));
		Assert.Equal(PlayerCondition.Wounded, player.Condition);

		Item selected = potion;
		Assert.True(selected.TryUse(player, out string message));
		Assert.Contains("Healthy", message);
		Assert.Equal(PlayerCondition.Healthy, player.Condition);
		Assert.False(player.Carries(potion));
		Assert.DoesNotContain(potion, player.Inventory);
		Assert.True(player.Carries(coin));
		Assert.DoesNotContain(potion, workshop.Items);
		Assert.False(selected.TryUse(player, out _));
	}

	[Fact]
	public void Potion_WhileHealthyIsNotConsumedAndUncarriedPotionCannotHeal()
	{
		Room workshop = new Room("Workshop", "A lit workshop.");
		Room hall = new Room("Inner Hall", "A lit hall.");
		workshop.Connect(Room.EAST, hall);
		Goblin goblin = new Goblin("Goblin", workshop, Room.EAST);
		workshop.PlaceGoblin(goblin);
		Potion potion = new Potion("Potion", "A healing vial.");
		workshop.PlaceItem(potion);
		Player player = new Player(workshop);
		Assert.True(player.TryTake("Potion", out _));

		Assert.False(potion.TryUse(player, out string healthy));
		Assert.Contains("not needed", healthy);
		Assert.Equal(PlayerCondition.Healthy, player.Condition);
		Assert.True(player.Carries(potion));

		Assert.True(player.TryDrop("Potion", out _));
		Assert.False(player.TryMove(Room.EAST, out _));
		Assert.Equal(PlayerCondition.Wounded, player.Condition);
		Assert.False(potion.TryUse(player, out _));
		Assert.Equal(PlayerCondition.Wounded, player.Condition);
		Assert.Contains(potion, workshop.Items);
	}

	[Fact]
	public void Weapon_DefeatsLocalGoblinAndUnblocksInheritedMovement()
	{
		Room workshop = new Room("Workshop", "A lit workshop.");
		Room hall = new Room("Inner Hall", "A lit hall.");
		workshop.Connect(Room.EAST, hall);
		Goblin goblin = new Goblin("Goblin", workshop, Room.EAST);
		workshop.PlaceGoblin(goblin);
		Weapon weapon = new Weapon("Weapon", "A sword.");
		workshop.PlaceItem(weapon);
		Player player = new Player(workshop);
		Assert.True(player.TryTake("Weapon", out _));
		Assert.False(player.TryMove(Room.EAST, out _));
		Assert.Equal(PlayerCondition.Wounded, player.Condition);

		Item selected = weapon;
		Assert.True(selected.TryUse(player, out string message));
		Assert.Contains("defeated", message);
		Assert.False(goblin.IsActive);
		Assert.Null(workshop.FindActiveGuard(Room.EAST));
		Assert.True(player.Carries(weapon));
		Assert.Equal(PlayerCondition.Wounded, player.Condition);
		Assert.False(selected.TryUse(player, out string repeated));
		Assert.Contains("Nothing happens", repeated);
		Assert.True(player.TryMove(Room.EAST, out _));
		Assert.Same(hall, player.CurrentRoom);
		Assert.Equal(Room.WEST, player.ReturnDirection);
		Assert.Equal(PlayerCondition.Wounded, player.Condition);
	}

	[Fact]
	public void GoblinDefeat_RejectsUnplacedRemoteAndUncarriedWeapon()
	{
		Room workshop = new Room("Workshop", "A lit workshop.");
		Room hall = new Room("Inner Hall", "A lit hall.");
		workshop.Connect(Room.EAST, hall);
		Goblin goblin = new Goblin("Goblin", workshop, Room.EAST);
		Weapon weapon = new Weapon("Weapon", "A sword.");
		Player local = new Player(workshop);
		Player remote = new Player(hall);
		workshop.PlaceItem(weapon);
		Assert.True(local.TryTake("Weapon", out _));

		Assert.False(goblin.TryDefeat(local, weapon, out _));
		Assert.True(goblin.IsActive);
		workshop.PlaceGoblin(goblin);
		Assert.False(goblin.TryDefeat(remote, weapon, out _));
		Assert.False(goblin.TryDefeat(local, new Weapon("Other Weapon", "Another sword."), out _));
		Assert.True(goblin.IsActive);
		Assert.Same(goblin, workshop.FindActiveGuard(Room.EAST));
	}
}