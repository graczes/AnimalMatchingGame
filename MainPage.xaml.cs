namespace AnimalMatchingGame;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
	}
	private void Button_Clicked(object sender, EventArgs e)
	{
		// Handle the button click event here
	}
	private void PlayAgainButton_Clicked(object sender, EventArgs e)
	{
		AnimalButtons.IsVisible = true;
		PlayAgainButton.IsVisible = false;

		List<string>animalEmoji = [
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
	}	
}
