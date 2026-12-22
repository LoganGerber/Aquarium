using Godot;

public abstract partial class DecorationData : Resource
{
	[Export]
	public int ID;

	[Export]
	public Vector2I Location;


	public DecorationData()
	{

	}

	public DecorationData(int id, Vector2I location)
	{
		ID = id;
		Location = location;
	}
}
