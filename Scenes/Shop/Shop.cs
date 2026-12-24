using Godot;
using System.Collections.Generic;

public partial class Shop : PanelContainer
{
	[Signal]
	public delegate void BuyButtonPressedEventHandler(string selectedFish);


	[Export]
	private PackedScene shopSelectionScene;

	[Export]
	private ButtonGroup fishButtonGroup;

	[Export]
	private ButtonGroup decorButtonGroup;

	private GridContainer fishOptionsGrid;

	private GridContainer decorOptionsGrid;

	private Button buyButton;

	private List<ShopSelection> fishButtons;

	private List<ShopSelection> decorButtons;

	private Label moneyLabel;

	private TextureRect selectedFishTexture;

	private Label selectedFishName;

	private Label costText;

	private Label selectedFishCost;



	public override void _Ready()
	{
		base._Ready();


		fishButtons = new List<ShopSelection>();
		decorButtons = new List<ShopSelection>();

		fishOptionsGrid = GetNode<GridContainer>("%FishOptions");
		decorOptionsGrid = GetNode<GridContainer>("%DecorationOptions");
		moneyLabel = GetNode<Label>("%MoneyLabel");
		selectedFishTexture = GetNode<TextureRect>("%SelectedFishTexture");
		selectedFishName = GetNode<Label>("%SelectedFishName");
		costText = GetNode<Label>("%CostText");
		selectedFishCost = GetNode<Label>("%SelectedFishCost");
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
			fishButton.ButtonGroup = fishButtonGroup;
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

		fishButtonGroup.Pressed += OnFishSelected;



		string[] allDecorations = DecorationConfigManager.Instance.GetAllDecorations();

		foreach (string decoration in allDecorations)
		{
			int decorPrice = DecorationConfigManager.Instance.GetDecorationCost(decoration);

			ShopSelection decorButton = shopSelectionScene.Instantiate<ShopSelection>();
			decorButton.Cost = decorPrice;
			decorButton.Icon = DecorationConfigManager.Instance.GetIcon(decoration);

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

		buyButton.Disabled = true;
		buyButton.FocusMode = FocusModeEnum.None;

		MoneyManager.Instance.MoneyAdded += OnMoneyChanged;
		MoneyManager.Instance.MoneyRemoved += OnMoneyChanged;
	}

	public void OnFishSelected(BaseButton button)
	{
		buyButton.Disabled = false;
		buyButton.FocusMode = FocusModeEnum.All;

		ShopSelection selection = button as ShopSelection;
		selectedFishTexture.Texture = selection.Icon;
		selectedFishName.Text = selection.SelectionName;
		costText.Visible = true;
		selectedFishCost.Text = $"${selection.Cost}";
	}

	public void OnBuyButtonPressed()
	{
		string fishType = (fishButtonGroup.GetPressedButton() as ShopSelection).SelectionName;
		EmitSignal(SignalName.BuyButtonPressed, fishType);
		if (MoneyManager.Instance.SpendMoney(FishConfigManager.Instance.GetFishCost(fishType)))
		{
			FishManager.Instance.AddFish(fishType);
		}
	}

	public void OnMoneyChanged(int _)
	{
		int newMoney = MoneyManager.Instance.GetCurrentMoney();

		moneyLabel.Text = $"${newMoney}";

		ShopSelection selectedFish = fishButtonGroup.GetPressedButton() as ShopSelection;

		foreach (ShopSelection fishButton in fishButtons)
		{
			string fishType = fishButton.SelectionName;
			int fishPrice = FishConfigManager.Instance.GetFishCost(fishType);

			if (fishPrice <= newMoney)
			{
				fishButton.Disabled = false;
				fishButton.FocusMode = FocusModeEnum.All;
			}
			else
			{
				fishButton.Disabled = true;
				fishButton.FocusMode = FocusModeEnum.None;

				if (fishButton == selectedFish)
				{
					fishButton.ButtonPressed = false;
					buyButton.Disabled = true;
					buyButton.FocusMode = FocusModeEnum.None;

					selectedFishTexture.Texture = null;
					selectedFishName.Text = "";
					costText.Visible = false;
					selectedFishCost.Text = "";
				}
			}
		}
	}
}
