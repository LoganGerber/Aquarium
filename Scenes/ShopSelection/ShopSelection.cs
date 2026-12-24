using Godot;

public partial class ShopSelection : Button
{
	public enum PurchaseType
	{
		Fish,
		Decoration
	}


	public PurchaseType Type { get; set; }

	public string SelectionName { get; set; }

	public int Cost { get; set; }
}
