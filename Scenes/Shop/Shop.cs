using Godot;
using System.Collections.Generic;
using System.Linq;

public partial class Shop : PanelContainer
{
	[Signal]
	public delegate void BuyButtonPressedEventHandler(string selectedItem, int purchaseType);


	[Export]
	private PackedScene shopSelectionScene;

	[Export]
	private ButtonGroup shopButtonGroup;

	private Tank tank;

	private GridContainer fishOptionsGrid;

	private GridContainer decorOptionsGrid;

	private Button buyButton;

	private List<ShopSelection> fishButtons;

	private List<ShopSelection> decorButtons;

	private Label moneyLabel;

	private TextureRect selectedItemTexture;

	private Label selectedItemName;

	private Label costText;

	private Label selectedItemCost;



	public override void _Ready()
	{
		base._Ready();


		fishButtons = new List<ShopSelection>();
		decorButtons = new List<ShopSelection>();

		tank = GetNode<Tank>("%Tank");

		fishOptionsGrid = GetNode<GridContainer>("%FishOptions");
		decorOptionsGrid = GetNode<GridContainer>("%DecorationOptions");
		moneyLabel = GetNode<Label>("%MoneyLabel");
		selectedItemTexture = GetNode<TextureRect>("%SelectedFishTexture");
		selectedItemName = GetNode<Label>("%SelectedFishName");
		costText = GetNode<Label>("%CostText");
		selectedItemCost = GetNode<Label>("%SelectedFishCost");
		buyButton = GetNode<Button>("%BuyButton");

		int currentMoney = MoneyManager.Instance.GetCurrentMoney();
		moneyLabel.Text = $"${currentMoney}";

		string[] allFishTypes = FishConfigManager.Instance.GetAllFishTypes();

		foreach (string fish in allFishTypes)
		{
			int fishPrice = FishConfigManager.Instance.GetFishCost(fish);

			ShopSelection fishButton = shopSelectionScene.Instantiate<ShopSelection>();
			fishButton.Text = fish + "\n$" + fishPrice.ToString();
			fishButton.Icon = FishConfigManager.Instance.GetTexture(fish);
			fishButton.SelectionName = fish;
			fishButton.Cost = fishPrice;
			fishButton.ButtonGroup = shopButtonGroup;
			fishButton.Type = ShopSelection.PurchaseType.Fish;
			if (fishPrice > currentMoney)
			{
				fishButton.Disabled = true;
				fishButton.FocusMode = FocusModeEnum.None;
			}

			fishButtons.Add(fishButton);
		}

		fishButtons.Sort((one, two) => one.Cost - two.Cost);

		foreach (ShopSelection fishButton in fishButtons)
		{
			fishOptionsGrid.AddChild(fishButton);
		}



		string[] allDecorations = DecorationConfigManager.Instance.GetAllDecorations();

		foreach (string decoration in allDecorations)
		{
			int decorPrice = DecorationConfigManager.Instance.GetDecorationCost(decoration);

			ShopSelection decorButton = shopSelectionScene.Instantiate<ShopSelection>();
			decorButton.Text = decoration + "\n$" + decorPrice.ToString();
			decorButton.Icon = DecorationConfigManager.Instance.GetIcon(decoration);
			decorButton.SelectionName = decoration;
			decorButton.Cost = decorPrice;
			decorButton.ButtonGroup = shopButtonGroup;
			decorButton.Type = ShopSelection.PurchaseType.Decoration;
			if (decorPrice > currentMoney)
			{
				decorButton.Disabled = true;
				decorButton.FocusMode = FocusModeEnum.None;
			}

			decorButtons.Add(decorButton);
		}

		decorButtons.Sort((one, two) => one.Cost - two.Cost);

		foreach (ShopSelection decorButton in decorButtons)
		{
			decorOptionsGrid.AddChild(decorButton);
		}



		shopButtonGroup.Pressed += OnShopItemSelected;


		buyButton.Disabled = true;
		buyButton.FocusMode = FocusModeEnum.None;

		MoneyManager.Instance.MoneyAdded += OnMoneyChanged;
		MoneyManager.Instance.MoneyRemoved += OnMoneyChanged;
	}

	public void OnShopItemSelected(BaseButton button)
	{
		buyButton.Disabled = false;
		buyButton.FocusMode = FocusModeEnum.All;

		ShopSelection selection = button as ShopSelection;
		selectedItemTexture.Texture = selection.Icon;
		selectedItemName.Text = selection.SelectionName;
		costText.Visible = true;
		selectedItemCost.Text = $"${selection.Cost}";
	}

	public void OnBuyButtonPressed()
	{
		ShopSelection pressedButton = shopButtonGroup.GetPressedButton() as ShopSelection;
		string itemType = pressedButton.SelectionName;

		if (pressedButton.Type == ShopSelection.PurchaseType.Fish)
		{
			EmitSignal(SignalName.BuyButtonPressed, itemType, (int)pressedButton.Type);
			if (MoneyManager.Instance.SpendMoney(FishConfigManager.Instance.GetFishCost(itemType)))
			{
				FishManager.Instance.AddFish(itemType);
			}
		}
		else if (pressedButton.Type == ShopSelection.PurchaseType.Decoration)
		{
			EmitSignal(SignalName.BuyButtonPressed, itemType, (int)pressedButton.Type);
			if (MoneyManager.Instance.SpendMoney(DecorationConfigManager.Instance.GetDecorationCost(itemType)))
			{
				Vector2I tankSize = tank.TankSize;
				DecorationManager.Instance.AddDecoration(itemType, new Vector2(tankSize.X / 2, tankSize.Y / 2), new Godot.Collections.Dictionary<string, Variant>());
			}
		}
	}

	public void OnMoneyChanged(int _)
	{
		int newMoney = MoneyManager.Instance.GetCurrentMoney();

		moneyLabel.Text = $"${newMoney}";

		ShopSelection selectedButton = shopButtonGroup.GetPressedButton() as ShopSelection;

		foreach (ShopSelection shopButton in fishButtons.Union(decorButtons))
		{
			string itemType = shopButton.SelectionName;
			int itemPrice = int.MaxValue;
			switch (shopButton.Type)
			{
				case ShopSelection.PurchaseType.Fish:
					itemPrice = FishConfigManager.Instance.GetFishCost(itemType);
					break;
				case ShopSelection.PurchaseType.Decoration:
					itemPrice = DecorationConfigManager.Instance.GetDecorationCost(itemType);
					break;
			}

			if (itemPrice <= newMoney)
			{
				shopButton.Disabled = false;
				shopButton.FocusMode = FocusModeEnum.All;
			}
			else
			{
				shopButton.Disabled = true;
				shopButton.FocusMode = FocusModeEnum.None;

				if (shopButton == selectedButton)
				{
					shopButton.ButtonPressed = false;
					buyButton.Disabled = true;
					buyButton.FocusMode = FocusModeEnum.None;

					selectedItemTexture.Texture = null;
					selectedItemName.Text = "";
					costText.Visible = false;
					selectedItemCost.Text = "";
				}
			}
		}
	}
}
