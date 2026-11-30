using System;

namespace AdventureGame;

public class Lamp : Item
{
	public bool IsOn { get; private set; }

	public Lamp(string name, string description)
			: base(name, description)
	{
	}

	public string Toggle(Player player)
	{
		IsOn = !IsOn;

		if (IsOn)
		{
			return $"The {Name} is now on.";
		}

		if (!Program.HasLight(player))
		{
			return $"The {Name} is now off. The room falls dark.";
		}

		return $"The {Name} is now off.";
	}

	public override bool TryUse(Player player, out string message)
	{
		if (!ReferenceEquals(player.FindItem(Name), this))
		{
			message = $"You must carry the {Name} to use it.";
			return false;
		}

		message = Toggle(player);
		return true;
	}
}