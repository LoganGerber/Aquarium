using Godot;
using System.Collections.Generic;

public partial class Shop : PanelContainer
{
	[Signal]
	public delegate void BuyButtonPressedEventHandler(string selectedFish);


	[Export]
	private PackedScene fishSelectionScene;

	[Export]
	private ButtonGroup fishButtonGroup;

	private GridContainer optionsGrid;

	private Button buyButton;

	private List<FishSelection> fishButtons;

	private Label moneyLabel;

	private TextureRect selectedFishTexture;

	private Label selectedFishName;

	private Label costText;

	private Label selectedFishCost;



	public override void _Ready()
	{
		base._Ready();
		fishButtons = new List<FishSelection>();

		optionsGrid = GetNode<GridContainer>("%FishOptions");
		moneyLabel = GetNode<Label>("%MoneyLabel");
		selectedFishTexture = GetNode<TextureRect>("%SelectedFishTexture");
		selectedFishName = GetNode<Label>("%SelectedFishName");
		costText = GetNode<Label>("%CostText");
		selectedFishCost = GetNode<Label>("%SelectedFishCost");
		buyButton = GetNode<Button>("%BuyButton");

		string[] allFishTypes = FishConfigManager.Instance.GetAllFishTypes();
		int currentMoney = MoneyManager.Instance.GetCurrentMoney();

		moneyLabel.Text = $"${currentMoney}";

		foreach (string fish in allFishTypes)
		{
			int fishPrice = FishConfigManager.Instance.GetFishCost(fish);

			FishSelection fishButton = fishSelectionScene.Instantiate<FishSelection>();
			fishButton.Text = fish + "\n$" + fishPrice.ToString();
			fishButton.Icon = FishConfigManager.Instance.GetTexture(fish);
			fishButton.FishType = fish;
			fishButton.Cost = fishPrice;
			fishButton.ButtonGroup = fishButtonGroup;
			if (fishPrice > currentMoney)
			{
				fishButton.Disabled = true;
				fishButton.FocusMode = FocusModeEnum.None;
			}

			fishButtons.Add(fishButton);
		}

		fishButtons.Sort((one, two) => one.Cost - two.Cost);

		foreach (FishSelection fishButton in fishButtons)
		{
			optionsGrid.AddChild(fishButton);
		}

		fishButtonGroup.Pressed += OnFishSelected;

		buyButton.Disabled = true;
		buyButton.FocusMode = FocusModeEnum.None;

		MoneyManager.Instance.MoneyAdded += OnMoneyChanged;
		MoneyManager.Instance.MoneyRemoved += OnMoneyChanged;
	}

	public void OnFishSelected(BaseButton button)
	{
		buyButton.Disabled = false;
		buyButton.FocusMode = FocusModeEnum.All;

		FishSelection selection = button as FishSelection;
		selectedFishTexture.Texture = selection.Icon;
		selectedFishName.Text = selection.FishType;
		costText.Visible = true;
		selectedFishCost.Text = $"${selection.Cost}";
	}

	public void OnBuyButtonPressed()
	{
		string fishType = (fishButtonGroup.GetPressedButton() as FishSelection).FishType;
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

		FishSelection selectedFish = fishButtonGroup.GetPressedButton() as FishSelection;

		foreach (FishSelection fishButton in fishButtons)
		{
			string fishType = fishButton.FishType;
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
