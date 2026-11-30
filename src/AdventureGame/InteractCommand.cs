using System;

namespace AdventureGame;

public class InteractCommand : ICommand
{
	public string Verb => ICommand.INTERACT;

	public bool HasValidArguments(string[] words, out string message)
	{
		if (words.Length >= 2)
		{
			message = string.Empty;
			return true;
		}

		message = $"Use {Verb} followed by an object name.";
		return false;
	}

	public void Execute(Player player, string target)
	{
		Lever? lever = player.CurrentRoom.Lever;

		if (lever is null || !string.Equals(lever.Name, target, StringComparison.OrdinalIgnoreCase))
		{
			Console.WriteLine($"You cannot interact with {target} here.");
			return;
		}

		lever.TryActivate(player, out string message);
		Console.WriteLine(message);
	}

	public string DescribeInterruptedAttempt()
	{
		return "You reach toward something in the dark. A sudden movement interrupts you.";
	}
}