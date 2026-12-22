using System;
using System.Reflection;
using Godot;
using Godot.Collections;

public partial class DecorationManager : Singleton<DecorationManager>
{
	[Signal]
	public delegate void TankDecorationListUpdatedEventHandler(Array<DecorationData> decorationList);

	[Signal]
	public delegate void TankDecorationAddedEventHandler(DecorationData newDecoration);

	[Signal]
	public delegate void TankDecorationRemovedEventHandler(int ID);


	private Array<DecorationData> allTankDecorations;

	private int maxID;

	private Godot.Collections.Dictionary<string, PackedScene> tankDecorationScenes;


	public override void _Ready()
	{
		base._Ready();

		foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
		{
			foreach (Type type in assembly.GetTypes())
			{
				DecorationSceneAttribute attribute = type.GetCustomAttribute<DecorationSceneAttribute>();

				if (attribute == null)
				{
					continue;
				}

				PackedScene scene = ResourceLoader.Load<PackedScene>(attribute.ScenePath);
				tankDecorationScenes[attribute.DecorationName] = scene;
			}
		}
	}
}
