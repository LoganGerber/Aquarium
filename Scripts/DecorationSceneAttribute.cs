using System;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public class DecorationSceneAttribute(string decorationName, string scenePath) : Attribute
{
	public string DecorationName { get; } = decorationName;
	public string ScenePath { get; } = scenePath;
}
