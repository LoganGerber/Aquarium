using System.Collections.Generic;
using Godot;

public partial class DecorationConfigManager : Singleton<DecorationConfigManager>
{
	[Signal]
	public delegate void CostUpdatedEventHandler(string decorationType, int newCost);

	[Signal]
	public delegate void IconUpdatedEventHandler(string decorationType, string newIconPath);


	private readonly string configPath = "res://Config/decorconfig.cfg";

	private ConfigFile configCache;

	private ulong configModifiedTime;

	private Dictionary<string, Texture2D> decorationIcon;


	public override void _Ready()
	{
		base._Ready();

		configCache = new ConfigFile();
		decorationIcon = new Dictionary<string, Texture2D>();
		ParseConfigFile();
	}

	public override void _Process(double delta)
	{
		base._Process(delta);

		if (FileAccess.GetModifiedTime(configPath) != configModifiedTime)
		{
			ParseConfigFile();
		}
	}

	public int GetDecorationCost(string decorationType)
	{
		return configCache.GetValue(decorationType, "cost").AsInt32();
	}

	public string GetIconPath(string decorationType)
	{
		return configCache.GetValue(decorationType, "icon").AsString();
	}

	public Texture2D GetIcon(string decorationType)
	{
		return decorationIcon[decorationType];
	}

	public string[] GetAllDecorations()
	{
		return configCache.GetSections();
	}


	private void ParseConfigFile()
	{
		ConfigFile config = new ConfigFile();
		config.Load(configPath);

		string[] decorationTypes = config.GetSections();

		foreach (string decorationType in decorationTypes)
		{
			int cost = config.GetValue(decorationType, "cost", 9999).AsInt32();
			string iconPath = config.GetValue(decorationType, "icon").AsString();

			if (configCache.GetValue(decorationType, "cost", -1).AsInt32() != cost)
			{
				EmitSignal(SignalName.CostUpdated, decorationType, cost);
			}
			if (configCache.GetValue(decorationType, "icon", "").AsString() != iconPath)
			{
				decorationIcon[decorationType] = GD.Load<Texture2D>(iconPath);
				EmitSignal(SignalName.IconUpdated, decorationType, iconPath);
			}
		}

		configCache = config;
		configModifiedTime = FileAccess.GetModifiedTime(configPath);
	}
}
