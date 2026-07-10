namespace AnimalMatchingGame;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
	}

	Button lastClicked; //zmienna przechowujaca obiekt przycisku, ktory zostal wcisniety jako ostatni
	bool findingMatch = false; // jezeli znaleziono pare - true/false
	int matchesFound; //ile razy znaleziono pare 

	private async void Button_Clicked(object sender, EventArgs e)
	{
		if (sender is Button buttonClicked)
		{
			if (buttonClicked.BindingContext is not string emoji)
			{
				return;
			}
			if (string.IsNullOrWhiteSpace(buttonClicked.Text) && findingMatch == false)
			{
				buttonClicked.Text = emoji;
				buttonClicked.BackgroundColor = Colors.Red;
				lastClicked = buttonClicked;
				findingMatch = true;
			}
			else
			{
				if (lastClicked is null)
				{
					return;
				}
				if (buttonClicked == lastClicked)
				{
					return;
				}
				buttonClicked.Text = emoji;
				buttonClicked.BackgroundColor = Colors.Red;
				if (buttonClicked.BindingContext is string currentEmoji &&
					lastClicked.BindingContext is string lastEmoji &&
					currentEmoji == lastEmoji)
				{
					matchesFound++;
					lastClicked.BackgroundColor = Colors.LightGreen;
					buttonClicked.BackgroundColor = Colors.LightGreen;
				}
				else
				{
					await Task.Delay(700);
					lastClicked.Text = "";
					buttonClicked.Text = "";
					lastClicked.BackgroundColor = Color.FromArgb("#FF3D8BA5");
					buttonClicked.BackgroundColor = Color.FromArgb("#FF3D8BA5");
				}
				findingMatch = false;
			}
		}
		if (matchesFound == 8)
		{
			matchesFound = 0;
			AnimalButtons.IsVisible = false;
			PlayAgainButton.IsVisible = true;
		}
	}
	private void PlayAgainButton_Clicked(object sender, EventArgs e) // przycisk - "jeszcze raz"
	{
		AnimalButtons.IsVisible = true; //widoczne przyciski w <flex layout> - te z emotkami - po wciśnieciu sa widoczne 
		PlayAgainButton.IsVisible = false; // po wcisnieciu przycisku jeszcze raz, znika 


		List<string> animalEmoji = [ //pary emotek do znalezienia
		"🐶", "🐶",
		"🐱", "🐱",
		"🐭", "🐭",
		"🐹", "🐹",
		"🐰", "🐰",
		"🦊", "🦊",
		"🐻", "🐻",
		"🐼", "🐼"
		];
		foreach (var button in AnimalButtons.Children.OfType<Button>()) // dla kazdej kolejnej kontrolki zdefiniowanej we flex layout
		{
			int index = Random.Shared.Next(animalEmoji.Count); // generuje randomowego INT dla zakresu 0-15
			string NextEmoji = animalEmoji[index]; // tworzy string dla jednego z elementu tablicy (zgdonie z wylosowanym INT)
			button.BindingContext = NextEmoji; // przypisuje do buttona wylosowane emoji
			button.Text = ""; // nadaje text czyli konkretne wylosowane emoji 
			animalEmoji.RemoveAt(index); //usuwa wylosowany element z tablicy, zeby ten sie nie powtorzyl 
			button.BackgroundColor = Color.FromArgb("#FF3D8BA5");
		}

	}
}
