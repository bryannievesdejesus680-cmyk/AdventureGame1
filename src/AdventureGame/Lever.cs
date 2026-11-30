using System;

namespace AdventureGame;

public class Lever
{
	private readonly Room _destination;
	private readonly string _direction;

	public string Name { get; }
	public Room Location { get; }
	public bool IsActivated => ReferenceEquals(Location.GetNeighbor(_direction), _destination);

	public Lever(string name, Room location, Room destination, string direction)
	{
		ArgumentNullException.ThrowIfNull(location);
		ArgumentNullException.ThrowIfNull(destination);

		if (direction != Room.NORTH && direction != Room.SOUTH &&
			direction != Room.EAST && direction != Room.WEST)
		{
			throw new ArgumentException("Use a cardinal direction.", nameof(direction));
		}

		if (ReferenceEquals(location, destination))
		{
			throw new InvalidOperationException("A Lever cannot connect a room to itself.");
		}

		Name = name;
		Location = location;
		_destination = destination;
		_direction = direction;
	}


	public bool TryActivate(Player player, out string message)
	{
		ArgumentNullException.ThrowIfNull(player);

		// Player-location check
		if (!ReferenceEquals(player.CurrentRoom, Location))
		{
			message = $"You must be in {Location.Name} to reach the {Name}.";
			return false;
		}

		// Lever placement check
		if (!ReferenceEquals(Location.Lever, this))
		{
			message = $"The {Name} must be placed in {Location.Name} before it can be used.";
			return false;
		}

		// Activation check
		if (IsActivated)
		{
			message = $"The {Name} has already opened the passage.";
			return false;
		}

		// Connect rooms
		Location.Connect(_direction, _destination);

		message = $"You pull the {Name}. A new passage opens to the {_direction}.";
		return true;
	}

}