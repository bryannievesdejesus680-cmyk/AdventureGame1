using System;

namespace AdventureGame;

public class Goblin
{
	public string Name { get; }
	public Room Location { get; }
	public string GuardedDirection { get; }
	public bool IsActive { get; private set; } = true;

	public Goblin(string name, Room location, string guardedDirection)
	{
		ArgumentNullException.ThrowIfNull(location);

		if (guardedDirection != Room.NORTH && guardedDirection != Room.SOUTH &&
			guardedDirection != Room.EAST && guardedDirection != Room.WEST)
		{
			throw new ArgumentException("Use a cardinal direction.", nameof(guardedDirection));
		}

		Name = name;
		Location = location;
		GuardedDirection = guardedDirection;
	}

	public bool TryBlockPassage(Player player, string direction, out string message)
	{
		ArgumentNullException.ThrowIfNull(player);

		if (!IsActive || !ReferenceEquals(player.CurrentRoom, Location) || direction != GuardedDirection ||
			!ReferenceEquals(Location.FindActiveGuard(direction), this))
		{
			message = string.Empty;
			return false;
		}

		player.ReceiveGoblinAttack();

		message = player.IsDefeated
			? $"The {Name} attacks again. You have been defeated."
			: $"The {Name} blocks your path and strikes you. You are Wounded.";
		return true;
	}
}