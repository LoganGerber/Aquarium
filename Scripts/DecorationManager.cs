using System;
using System.Reflection;
using System.Linq;
using Godot;
using Godot.Collections;

using SysCol = System.Collections.Generic;

public partial class DecorationManager : Singleton<DecorationManager>
{
	[Signal]
	public delegate void DecorationListUpdatedEventHandler(Array<DecorationData> decorationList);

	[Signal]
	public delegate void DecorationAddedEventHandler(DecorationData decorationData, BaseDecoration newDecoration);

	[Signal]
	public delegate void DecorationRemovedEventHandler(int ID);


	private Array<DecorationData> allDecorations;

	private int maxID;

	private SysCol::Dictionary<string, PackedScene> decorationScenes;

	private SysCol::Dictionary<string, Type> decorationTypes;


	public override void _Ready()
	{
		base._Ready();
		SaveManager.Instance.GameLoad += OnSaveLoad;
		OnSaveLoad(SaveManager.Instance.SaveDataCache);
		DiscoverDecorationScenes();
	}

	public Array<DecorationData> GetAllDecorationData()
	{
		return new Array<DecorationData>(allDecorations);
	}

	public void DiscoverDecorationScenes()
	{
		decorationScenes = new SysCol::Dictionary<string, PackedScene>();
		decorationTypes = new SysCol::Dictionary<string, Type>();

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
				decorationScenes[attribute.DecorationName] = scene;
				decorationTypes[attribute.DecorationName] = type;
			}
		}
	}

	public void OnSaveLoad(SaveData data)
	{
		SetDecorationList(data.decorationInfo);
	}

	public void AddDecoration(string decorationType, Vector2 location, Dictionary<string, Variant> data)
	{
		DecorationData decorationData = new DecorationData(++maxID, decorationType, location, data);
		allDecorations.Add(decorationData);
		BaseDecoration newDecoration = decorationScenes[decorationType].Instantiate<BaseDecoration>();
		newDecoration.InstantiateFromRawData(data);
		newDecoration.GlobalPosition = location;
		EmitSignal(SignalName.DecorationAdded, decorationData, newDecoration);
	}


	private void SetDecorationList(Array<DecorationData> decorations)
	{
		allDecorations = new Array<DecorationData>(decorations);

		if (allDecorations.Count == 0)
		{
			maxID = 0;
		}
		else
		{
			maxID = allDecorations.Max((decoration) => decoration.ID);
		}

		EmitSignal(SignalName.DecorationListUpdated, allDecorations);
	}
}
