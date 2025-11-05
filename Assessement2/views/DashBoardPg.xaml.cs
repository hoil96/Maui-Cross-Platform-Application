using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace Assessement2.views;

public partial class DashBoardPg : ContentPage
{
    private readonly Database _db;

    // assignment constants
    private const double CowRate = 9.4;  // $/kg milk
    private const double SheepRate = 6.2;  // $/kg wool
    private const double TaxRate = 0.02; // $/kg body-weight per day

    public DashBoardPg(Database db)   // <-- inject the same Database used in MainPage/Query
    {
        InitializeComponent();
        _db = db;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadDashboardData();
    }

    private async Task LoadDashboardData()
    {
        var all = await _db.ReadItemsAsync();   // cows + sheep together
        if (all == null || all.Count == 0)
        {
            TotalLivestockLabel.Text = "0";
            TaxLabel.Text = "$0.00";
            ProfitLabel.Text = "$0.00";
            ProfitLabel.TextColor = Colors.IndianRed;
            return;
        }

        // counts
        TotalLivestockLabel.Text = all.Count.ToString();

        // tax (daily): sum of weight * 0.02
        double totalTax = all.Sum(x => x.Weight * TaxRate);
        TaxLabel.Text = $"${totalTax:F2}";

        // profit (daily): per animal income – (expense + weight*tax)
        double totalProfit = all.Sum(x =>
        {
            if (x is Cow c)
                return (c.Milk * CowRate) - (c.Expense + c.Weight * TaxRate);
            if (x is Sheep s)
                return (s.Wool * SheepRate) - (s.Expense + s.Weight * TaxRate);
            return 0;
        });

        ProfitLabel.Text = $"${totalProfit:F2}";
        ProfitLabel.TextColor = totalProfit < 0 ? Colors.IndianRed : Colors.LimeGreen;
    }

    // navigation
    private async void OnOpenManagerClicked(object sender, EventArgs e)
        => await Shell.Current.GoToAsync(nameof(MainPage));

    private async void OnOpenLivestockClicked(object sender, EventArgs e)
        => await Shell.Current.GoToAsync(nameof(LivestockPg));

    private async void OnOpenReports(object sender, EventArgs e)
    {
        var page = ServiceHelper.GetService<Assessement2.views.ReportsPg>();
        await Navigation.PushAsync(page);
    }

    private async void OnOpenQueryClicked(object sender, EventArgs e)
        => await Shell.Current.GoToAsync(nameof(QueryPg)); // make sure route name matches your page class

    private async void OnComingSoonClicked(object sender, EventArgs e)
        => await DisplayAlert("Coming soon", "Updating.", "OK");
}