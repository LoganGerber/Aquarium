using System;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public class DecorationSceneAttribute : Attribute
{
	public string DecorationName { get; }
	public string ScenePath { get; }

	public DecorationSceneAttribute(string decorationName, string scenePath)
	{
		DecorationName = decorationName;
		ScenePath = scenePath;
	}
}
