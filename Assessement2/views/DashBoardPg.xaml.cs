namespace Assessement2.views;

public partial class DashBoardPg : ContentPage
{
	public DashBoardPg()
	{
		InitializeComponent();
	}

    private async void OnOpenManagerClicked(object sender, EventArgs e)
    {
        // Navigate to your existing MainPage
        await Shell.Current.GoToAsync(nameof(MainPage));
    }

    private async void OnOpenLivestockClicked(object sender, EventArgs e)
        => await Shell.Current.GoToAsync(nameof(views.LivestockPg));

    private async void OnOpenReports(object sender, EventArgs e)
    {
        var page = ServiceHelper.GetService<Assessement2.views.ReportsPg>();
        await Navigation.PushAsync(page);
    }

    private async void OnComingSoonClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Coming soon", "Updating.", "OK");
    }
}