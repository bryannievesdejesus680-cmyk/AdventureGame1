using System;

namespace AdventureGame;

public class Potion : Item
{
	public Potion(string name, string description) : base(name, description)
	{
	}

	public override bool TryUse(Player player, out string message)
	{
		ArgumentNullException.ThrowIfNull(player);
		return player.TryRecoverWithPotion(this, out message);
	}
}