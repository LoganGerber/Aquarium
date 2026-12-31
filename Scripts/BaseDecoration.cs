using Godot;
using Godot.Collections;

public abstract partial class BaseDecoration : WindowDisplayable
{
	public abstract void InstantiateFromRawData(Dictionary<string, Variant> decorationData);
}
