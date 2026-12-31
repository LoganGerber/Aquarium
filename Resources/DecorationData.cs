using Godot;
using Godot.Collections;

public partial class DecorationData : Resource
{
	[Export]
	public int ID;

	[Export]
	public Vector2 Location;

	[Export]
	public string DecorationType;

	[Export]
	public Dictionary<string, Variant> Data;


	public DecorationData()
	{

	}

	public DecorationData(int id, string decorationType, Vector2 location, Dictionary<string, Variant> data)
	{
		ID = id;
		Location = location;
		DecorationType = decorationType;
		Data = data;
	}
}
