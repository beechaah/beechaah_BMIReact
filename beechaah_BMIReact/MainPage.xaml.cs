using Microsoft.Maui.Controls;

namespace beechaah_BMIReact;

public partial class MainPage : ContentPage
{
    private string _gender = "";

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnMaleTapped(object sender, EventArgs e)
    {
        _gender = "Male";
        MaleFrame.BorderColor = Colors.Blue;
        FemaleFrame.BorderColor = Colors.Transparent;
    }

    private void OnFemaleTapped(object sender, EventArgs e)
    {
        _gender = "Female";
        FemaleFrame.BorderColor = Colors.Pink;
        MaleFrame.BorderColor = Colors.Transparent;
    }

    private void OnWeightChanged(object sender, ValueChangedEventArgs e)
    {
        WeightLabel.Text = $"{Math.Round(e.NewValue)} lbs";
    }

    private void OnHeightChanged(object sender, ValueChangedEventArgs e)
    {
        HeightLabel.Text = $"{Math.Round(e.NewValue)} in";
    }

    private async void GoToResults(object sender, EventArgs e)
    {
        if (_gender == "")
        {
            await DisplayAlert("Missing Info", "Please select a gender.", "OK");
            return;
        }

        double weight = Math.Round(WeightSlider.Value);
        double height = Math.Round(HeightSlider.Value);

        double bmi = (weight / (height * height)) * 703;
        double rounded = Math.Round(bmi, 1);

        string category = GetCategory(rounded, _gender);

        await Navigation.PushAsync(new BmiResultPage(rounded, category, _gender));
    }

    private string GetCategory(double bmi, string gender)
    {
        if (gender == "Male")
        {
            if (bmi < 18.5) return "Underweight";
            if (bmi < 25) return "Normal weight";
            if (bmi < 30) return "Overweight";
            return "Obese";
        }
        else
        {
            if (bmi < 18) return "Underweight";
            if (bmi < 24) return "Normal weight";
            if (bmi < 29) return "Overweight";
            return "Obese";
        }
    }
}