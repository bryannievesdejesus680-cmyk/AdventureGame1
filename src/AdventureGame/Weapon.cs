
using System;

namespace AdventureGame;

public class Weapon : Item
{
	public Weapon(string name, string description)
			: base(name, description)
	{
	}

	public override bool TryUse(
			Player player,
			string? target,
			out string message)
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

		Goblin? goblin = null;

		if (target is not null)
		{
			goblin = player.CurrentRoom.FindGoblin(target);

			if (goblin is null || !goblin.IsActive)
			{
				message = $"There is no active Goblin named {target} here.";
				return false;
			}
		}
		else
		{
			foreach (Goblin current in player.CurrentRoom.Goblins)
			{
				if (current.IsActive)
				{
					goblin = current;
					break;
				}
			}
		}

		if (goblin is null)
		{
			message = "There is no active Goblin here. Nothing happens.";
			return false;
		}

		return goblin.TryDefeat(player, this, out message);
	}
}
