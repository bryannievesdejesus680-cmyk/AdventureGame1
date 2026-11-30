using System;

namespace AdventureGame;

public class Weapon : Item
{
	public Weapon(string name, string description) : base(name, description)
	{
	}

	public override bool TryUse(Player player, out string message)
	{
		ArgumentNullException.ThrowIfNull(player);

		if (player.IsDefeated)
		{
			message = "A defeated player cannot use a Weapon.";
			return false;
		}

		if (!player.Carries(this))
		{
			message = $"You must carry the {Name} to use it.";
			return false;
		}

		foreach (Goblin goblin in player.CurrentRoom.Goblins)
		{
			if (goblin.IsActive)
			{
				return goblin.TryDefeat(player, this, out message);
			}
		}

		message = "There is no active Goblin here. Nothing happens.";
		return false;
	}
}