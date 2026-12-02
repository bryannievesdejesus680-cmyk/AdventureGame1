
using System;

namespace AdventureGame;

public class Goblin
{
	public string Name { get; }
	public string GuardedDirection { get; }
	public bool IsActive { get; private set; } = true;

	public Goblin(string name, string guardedDirection)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new ArgumentException(
					"A Goblin must have a name.",
					nameof(name));
		}

		if (guardedDirection != Room.NORTH &&
				guardedDirection != Room.SOUTH &&
				guardedDirection != Room.EAST &&
				guardedDirection != Room.WEST)
		{
			throw new ArgumentException(
					"Use a cardinal direction.",
					nameof(guardedDirection));
		}

		Name = name;
		GuardedDirection = guardedDirection;
	}

	public bool TryBlockPassage(
			Player player,
			string direction,
			out string message)
	{
		return TryBlockPassage(
				player, direction, out message, out _);
	}

	public bool TryBlockPassage(
			Player player,
			string direction,
			out string message,
			out bool fatalEncounter)
	{
		fatalEncounter = false;

		ArgumentNullException.ThrowIfNull(player);

		if (!IsActive ||
				player.IsDefeated ||
				direction != GuardedDirection ||
				!ReferenceEquals(
						player.CurrentRoom.FindGuard(direction), this))
		{
			message = string.Empty;
			return false;
		}

		PlayerHealth outcome = player.ReceiveGoblinAttack();

		fatalEncounter = outcome == PlayerHealth.Defeated;

		message = fatalEncounter
				? $"The {Name} attacks again. You have been defeated."
				: $"The {Name} blocks your path and strikes you. You are Wounded.";

		return true;
	}

	public bool TryDefeat(
			Player player,
			Weapon weapon,
			out string message)
	{
		ArgumentNullException.ThrowIfNull(player);
		ArgumentNullException.ThrowIfNull(weapon);

		Room currentRoom = player.CurrentRoom;

		if (!IsActive ||
				player.IsDefeated ||
				!ReferenceEquals(
						currentRoom.FindGuard(GuardedDirection), this) ||
				!player.Carries(weapon))
		{
			message = "There is no active Goblin here to defeat.";
			return false;
		}

		if (!currentRoom.RemoveGoblin(this))
		{
			message = "There is no active Goblin here to defeat.";
			return false;
		}

		IsActive = false;

		message =
				$"You strike the {Name} with the {weapon.Name}. The {Name} is defeated.";

		return true;
	}
}

