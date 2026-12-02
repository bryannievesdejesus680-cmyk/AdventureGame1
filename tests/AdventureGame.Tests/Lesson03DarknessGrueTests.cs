using System;
using System.IO;
using AdventureGame;
using Xunit;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class Lesson03DarknessGrueTests
{
	private const string DarknessMessage =
		"It is dark. You cannot see the room or its contents.";

	private const string DefeatMessage =
		"A Grue devours you. You have been defeated.";

	[Fact]
	public void DarkArchive_HidesItsDescriptionAndContentsOnEntry()
	{
		string output = Play("GO EAST", "GO NORTH", "QUIT");

		int entry = output.IndexOf(
				"You move NORTH to Archive.", StringComparison.Ordinal);

		Assert.True(entry >= 0);
		string afterEntry = output.Substring(entry);

		Assert.Contains(DarknessMessage, afterEntry);
		Assert.DoesNotContain(
				"An archive whose shelves hold dust-covered chronicles.",
				afterEntry);
		Assert.DoesNotContain("Brass Token", afterEntry);
		Assert.DoesNotContain("Iron Key", afterEntry);
		Assert.DoesNotContain("Items:", afterEntry);
	}

	[Theory]
	[InlineData("GO UP", "Unknown direction UP.", "You rush blindly ahead")]
	[InlineData("GO WEST", "There is no exit WEST from Archive.", "You rush blindly ahead")]
	[InlineData("TAKE MICROPHONE", "There is no MICROPHONE in Archive.", "You reach into the blackness")]
	[InlineData("TAKE BRASS TOKEN", "You take the Brass Token.", "You reach into the blackness")]
	[InlineData("DROP MICROPHONE", "You are not carrying MICROPHONE.", "You drop one of your belongings")]
	[InlineData("INVENTORY", "Inventory: (empty)", "You rummage through your belongings")]
	public void WellFormedCoreAttempts_AreInterruptedBeforeNormalExecution(
		string command, string normalFeedback, string grueNarrative)
	{
		string output = Play("GO EAST", "GO NORTH", command, "QUIT");

		Assert.Contains(DarknessMessage, output);
		Assert.Contains(grueNarrative, output);
		Assert.Contains(DefeatMessage, output);
		Assert.DoesNotContain(normalFeedback, output);
		Assert.DoesNotContain("You leave the dungeon.", output);
	}

	[Fact]
	public void LookInDarkness_IsInterruptedWithoutRedisplayingRoomContents()
	{
		string output = Play("GO EAST", "GO NORTH", "LOOK", "QUIT");

		Assert.Contains("A heavy movement in the darkness interrupts your thoughts.", output);
		Assert.Contains(DefeatMessage, output);
		Assert.Equal(1, CountOccurrences(output, DarknessMessage));
		Assert.DoesNotContain("An archive whose shelves hold dust-covered chronicles.", output);
		Assert.DoesNotContain("Brass Token", output);
	}

	[Fact]
	public void MalformedAndUnknownCommands_AreRejectedBeforeTheHazard_ThenRetreatIsSafe()
	{
		string output = Play(
				"GO EAST", "GO NORTH", "GO", "FLY NORTH",
				"TAKE", "DROP", "LOOK EXTRA", "INVENTORY EXTRA",
				"QUIT EXTRA", "GO SOUTH", "QUIT");

		Assert.Contains("Use GO followed by one direction.", output);
		Assert.Contains("Unknown command.", output);
		Assert.Contains("Use TAKE followed by an item name.", output);
		Assert.Contains("Use DROP followed by an item name.", output);
		Assert.Contains("LOOK takes no arguments.", output);
		Assert.Contains("INVENTORY takes no arguments.", output);
		Assert.Contains("QUIT takes no arguments.", output);
		Assert.Contains("You move SOUTH to Gallery.", output);
		Assert.DoesNotContain(DefeatMessage, output);
		Assert.Contains("You leave the dungeon.", output);
	}

	[Fact]
	public void QuitAndEndOfInput_AreSafeInDarkness()
	{
		string explicitQuit = Play("GO EAST", "GO NORTH", "QUIT");
		string endOfInput = Play("GO EAST", "GO NORTH");

		Assert.Contains("You leave the dungeon.", explicitQuit);
		Assert.DoesNotContain(DefeatMessage, explicitQuit);

		Assert.Contains("You leave the dungeon.", endOfInput);
		Assert.DoesNotContain(DefeatMessage, endOfInput);
	}

	private static int CountOccurrences(string source, string value)
	{
		int count = 0;
		int index = 0;

		while ((index = source.IndexOf(
				value, index, StringComparison.Ordinal)) >= 0)
		{
			count++;
			index += value.Length;
		}

		return count;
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
