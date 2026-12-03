
using System;
using System.IO;
using Xunit;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class WorldStatePersistenceTests
{
	[Fact]
	public void DefeatedGoblin_RemainsDefeatedAfterLeavingAndReturning()
	{
		string output = Play(
				"GO EAST", "TAKE LAMP", "USE LAMP", "GO NORTH", "TAKE IRON KEY",
				"GO SOUTH", "OPEN IRON DOOR", "GO EAST", "TAKE WEAPON",
				"INTERACT LEVER", "GO NORTH", "GO EAST", "TAKE POTION",
				"USE POTION", "USE WEAPON ON GOBLIN",
				"GO EAST", "GO WEST", "LOOK",
				"GO EAST", "GO WEST", "QUIT");

		Assert.Contains("Creature: Goblin (active)", output);
		Assert.Contains("The Goblin is defeated.", output);

		Assert.Equal(
				1,
				output.Split("You are Wounded.", StringSplitOptions.None).Length - 1);

		Assert.DoesNotContain("The Goblin attacks again.", output);
		Assert.DoesNotContain("You have been defeated.", output);

		int firstEntry = output.IndexOf(
				"You move EAST to Inner Hall.", StringComparison.Ordinal);
		Assert.True(firstEntry >= 0);

		int firstReturn = output.IndexOf(
				"You move WEST to Workshop.", firstEntry, StringComparison.Ordinal);
		Assert.True(firstReturn > firstEntry);

		int secondEntry = output.IndexOf(
				"You move EAST to Inner Hall.", firstReturn, StringComparison.Ordinal);
		Assert.True(secondEntry > firstReturn);

		int secondReturn = output.IndexOf(
				"You move WEST to Workshop.", secondEntry, StringComparison.Ordinal);
		Assert.True(secondReturn > secondEntry);

		string outputAfterReturningToWorkshop = output[secondReturn..];

		Assert.DoesNotContain(
				"Creature: Goblin (active)", outputAfterReturningToWorkshop);

		Assert.Contains("You leave the dungeon.", output);
	}

	[Fact]
	public void OpenedTreasureChest_RemainsOpenAndTreasureRemainsAvailableAfterReturning()
	{
		string output = Play(
				"GO EAST", "TAKE LAMP", "USE LAMP", "GO NORTH", "TAKE IRON KEY",
				"GO SOUTH", "OPEN IRON DOOR", "GO EAST", "TAKE WEAPON",
				"INTERACT LEVER", "GO NORTH", "GO EAST", "TAKE POTION",
				"USE POTION", "USE WEAPON ON GOBLIN", "GO EAST",
				"TAKE CHEST KEY", "OPEN TREASURE CHEST",
				"GO WEST", "GO EAST", "LOOK",
				"OPEN TREASURE CHEST", "TAKE TREASURE");

		int opened = output.IndexOf(
				"You unlock and open the Treasure Chest.",
				StringComparison.Ordinal);

		Assert.True(opened >= 0);

		int leftInnerHall = output.IndexOf(
				"You move WEST to Workshop.", opened, StringComparison.Ordinal);

		Assert.True(leftInnerHall > opened);

		int returnedToInnerHall = output.IndexOf(
				"You move EAST to Inner Hall.", leftInnerHall, StringComparison.Ordinal);

		Assert.True(returnedToInnerHall > leftInnerHall);

		int treasureVisible = output.IndexOf(
				"Items: Treasure", returnedToInnerHall, StringComparison.Ordinal);

		Assert.True(treasureVisible > returnedToInnerHall);

		int chestStillOpen = output.IndexOf(
				"Container: Treasure Chest (open)",
				treasureVisible, StringComparison.Ordinal);

		Assert.True(chestStillOpen > treasureVisible);

		int alreadyOpen = output.IndexOf(
				"The Treasure Chest is already open.",
				returnedToInnerHall, StringComparison.Ordinal);

		Assert.True(alreadyOpen > chestStillOpen);

		int treasureTaken = output.IndexOf(
				"You take the Treasure.", alreadyOpen, StringComparison.Ordinal);

		Assert.True(treasureTaken > alreadyOpen);

		int victory = output.IndexOf(
				"You recovered the Treasure. Victory!",
				treasureTaken, StringComparison.Ordinal);

		Assert.True(victory > treasureTaken);

		Assert.Equal(
				1,
				output.Split(
						"You unlock and open the Treasure Chest.",
						StringSplitOptions.None).Length - 1);

		Assert.DoesNotContain("A Grue devours you.", output);
		Assert.DoesNotContain("You leave the dungeon.", output);
	}

	private static string Play(params string[] commands)
	{
		TextReader originalInput = Console.In;
		TextWriter originalOutput = Console.Out;

		using StringReader input = new StringReader(
				string.Join(Environment.NewLine, commands));

		using StringWriter output = new StringWriter();

		try
		{
			Console.SetIn(input);
			Console.SetOut(output);

			Program.Main();
		}
		finally
		{
			Console.SetIn(originalInput);
			Console.SetOut(originalOutput);
		}

		return output.ToString();
	}
}
