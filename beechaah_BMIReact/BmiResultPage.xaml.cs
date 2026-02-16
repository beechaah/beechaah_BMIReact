namespace beechaah_BMIReact;

public partial class BmiResultPage : ContentPage
{
    private string _category;
    private string _gender;

    public BmiResultPage(double bmi, string category, string gender)
    {
        InitializeComponent();

        _category = category;
        _gender = gender;

        BmiLabel.Text = $"BMI: {bmi}";
        CategoryLabel.Text = $"Category: {category}";
        GenderLabel.Text = $"Gender: {gender}";
    }

    private async void GoToRecommendations(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RecommendationsPage(_category, _gender));
    }

    private async void GoBackToInput(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }
}