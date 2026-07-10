using System.ComponentModel.DataAnnotations;
using System.Security.AccessControl;

namespace AnimalMatchingGame;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
	}

	Button lastClicked;
	bool findingMatches = false;
	int matchesFound;
	int tenthsSecondsElapsed = 0;
	private bool TimerTick()
	{
		if (!this.IsLoaded) return false;
		tenthsSecondsElapsed++;
		TimeElapsed.Text = "Czas: " + (tenthsSecondsElapsed / 10F).ToString("0,0 s");

		if (PlayAgainButton.IsVisible)
		{
			tenthsSecondsElapsed = 0;
			return false;
		}
		return true;
	}
	private void Button_Clicked(object sender, EventArgs e)
	{
		if (sender is Button clickedButton)
		{
			if (!string.IsNullOrEmpty(clickedButton.Text) && findingMatches == false)
			{
				lastClicked = clickedButton;
				findingMatches = true;
				clickedButton.BackgroundColor = Colors.Red;
			}
			else
			{
				if (clickedButton != lastClicked && clickedButton.Text == lastClicked.Text && clickedButton.Text != "")
				{
					matchesFound++;
					lastClicked.Text = "";
					clickedButton.Text = "";
				}
				lastClicked.BackgroundColor = Colors.LightBlue;
				clickedButton.BackgroundColor = Colors.LightBlue;
				findingMatches = false;
			}
			if (matchesFound == 8)
			{
				matchesFound = 0;
				AnimalButtons.IsVisible = false;
				PlayAgainButton.IsVisible = true;
			}
		}

	}

	private void PlayAgainButton_Clicked(object sender, EventArgs e)
	{
		AnimalButtons.IsVisible = true;
		PlayAgainButton.IsVisible = false;

		List<string> animalEmoji = [
		"🐶", "🐶",
		"🐱", "🐱",
		"🐭", "🐭",
		"🐹", "🐹",
		"🐰", "🐰",
		"🦊", "🦊",
		"🐻", "🐻",
		"🐼", "🐼"
		];
		foreach (var button in AnimalButtons.Children.OfType<Button>())
		{
			int index = Random.Shared.Next(animalEmoji.Count);
			string NextEmoji = animalEmoji[index];
			button.Text = NextEmoji;
			animalEmoji.RemoveAt(index);
		}

		Dispatcher.StartTimer(TimeSpan.FromSeconds(.1), TimerTick);
	}
}
