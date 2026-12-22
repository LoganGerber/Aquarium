using Godot;
using Godot.Collections;

public abstract partial class DecorationData : Resource
{
	[Export]
	public int ID;

	[Export]
	public Vector2I Location;

	[Export]
	public string DecorationType;

	[Export]
	public Dictionary<string, Variant> Data;


	public DecorationData()
	{

	}

	public DecorationData(int id, Vector2I location, string decorationType, Dictionary<string, Variant> data)
	{
		ID = id;
		Location = location;
		DecorationType = decorationType;
		Data = data;
	}
}
