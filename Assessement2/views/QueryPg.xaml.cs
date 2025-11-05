using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using SQLite;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Assessement2.views;

public partial class QueryPg : ContentPage
{
    private readonly Database _db;

    // business rules
    private const double CowRate = 9.4;
    private const double SheepRate = 6.2;
    private const double TaxRate = 0.02;

    public QueryPg(Database db)   
    {
        InitializeComponent();
        _db = db;
    }

    private async void OnRunQuery(object sender, EventArgs e)
    {

        var all = await _db.ReadItemsAsync();  
        if (all is null || all.Count == 0)
        {

            SelCount.Text = "0";
            SelPct.Text = "0%";
            SelTax.Text = "$0.0";
            SelProfit.Text = "Profit $0.0";
            SelAvgWeight.Text = "0.0 kg";
            SelProduce.Text = "0.0 kg";
            FarmTax30.Text = "$0.0";
            FarmDailyProfit.Text = "$0.0";
            FarmAvgWeight.Text = "0.0 kg";
            AvgCowProfit.Text = "$0.0";
            AvgSheepProfit.Text = "$0.0";
            Conclusion.Text = "—";
            return;
        }

        // filters from UI
        var type = (TypePicker.SelectedItem as string ?? "all").ToLowerInvariant();
        var colour = (ColourPicker.SelectedItem as string ?? "all").ToLowerInvariant();

        var query = all.AsEnumerable();
        if (type != "all") query = query.Where(x => x.GetType().Name.Equals(type, StringComparison.OrdinalIgnoreCase));
        if (colour != "all") query = query.Where(x => (x.Colour ?? "").Equals(colour, StringComparison.OrdinalIgnoreCase));

        var list = query.ToList();
        int total = all.Count;
        int selCount = list.Count;

        double selTax = list.Sum(x => x.Weight * TaxRate);
        double selAvgW = selCount > 0 ? list.Average(x => x.Weight) : 0;

        // profit + produce
        double selProfit = 0;
        double selProduce = 0;
        foreach (var item in list)
        {
            if (item is Cow c)
            {
                selProfit += (c.Milk * CowRate) - (c.Expense + c.Weight * TaxRate);
                selProduce += c.Milk;
            }
            else if (item is Sheep s)
            {
                selProfit += (s.Wool * SheepRate) - (s.Expense + s.Weight * TaxRate);
                selProduce += s.Wool;
            }
        }

        // whole farm stats
        double farmTax = all.Sum(x => x.Weight * TaxRate);
        double farmProfit = all.Sum(x =>
        {
            if (x is Cow c) return (c.Milk * CowRate) - (c.Expense + c.Weight * TaxRate);
            if (x is Sheep s) return (s.Wool * SheepRate) - (s.Expense + s.Weight * TaxRate);
            return 0;
        });
        double farmAvgW = all.Average(x => x.Weight);

        // per-animal profitability
        var cows = all.OfType<Cow>().ToList();
        var sheep = all.OfType<Sheep>().ToList();
        double avgCowProfit = cows.Count > 0 ? cows.Average(c => (c.Milk * CowRate) - (c.Expense + c.Weight * TaxRate)) : 0;
        double avgSheepProfit = sheep.Count > 0 ? sheep.Average(s => (s.Wool * SheepRate) - (s.Expense + s.Weight * TaxRate)) : 0;
        string conclusion = avgCowProfit > avgSheepProfit ? "Cows are more profitable."
                           : avgSheepProfit > avgCowProfit ? "Sheep are more profitable."
                           : "Similar profitability.";



        SelCount.Text = selCount.ToString();
        SelPct.Text = $"{(total == 0 ? 0 : selCount * 100.0 / total):F0}%";
        SelTax.Text = $"${selTax:F1}";
        SelProfit.Text = $"{(selProfit >= 0 ? "Profit" : "Loss")} ${Math.Abs(selProfit):F1}";
        SelProfit.TextColor = selProfit >= 0 ? Colors.LimeGreen : Colors.IndianRed;
        SelAvgWeight.Text = $"{selAvgW:F1} kg";
        SelProduce.Text = $"{selProduce:F1} kg";

        FarmTax30.Text = $"${(farmTax * 30):F1}";
        FarmDailyProfit.Text = $"${farmProfit:F1}";
        FarmAvgWeight.Text = $"{farmAvgW:F1} kg";

        AvgCowProfit.Text = $"${avgCowProfit:F1}";
        AvgSheepProfit.Text = $"${avgSheepProfit:F1}";
        Conclusion.Text = conclusion;
    }

    private async void OnForecastClicked(object sender, EventArgs e)
    {
        var all = await _db.ReadItemsAsync();
        if (all is null || all.Count == 0)
        {
            ForecastResultLabel.Text = "No livestock data available.";
            ForecastResultLabel.TextColor = Colors.IndianRed;
            return;
        }

        var type = (ForecastTypePicker.SelectedItem as string ?? "cow").ToLowerInvariant();

        if (!int.TryParse(ForecastQtyEntry.Text, out int qty) || qty <= 0)
        {
            ForecastResultLabel.Text = "Enter a valid positive quantity.";
            ForecastResultLabel.TextColor = Colors.IndianRed;
            return;
        }

        var cows = all.OfType<Cow>().ToList();
        var sheep = all.OfType<Sheep>().ToList();

        // average profit per animal (daily)
        double avgCowProfit = cows.Count > 0
            ? cows.Average(c => (c.Milk * CowRate) - (c.Expense + c.Weight * TaxRate))
            : 0;
        double avgSheepProfit = sheep.Count > 0
            ? sheep.Average(s => (s.Wool * SheepRate) - (s.Expense + s.Weight * TaxRate))
            : 0;

        double unitProfit;
        if (type == "cow")
        {
            if (cows.Count == 0)
            {
                ForecastResultLabel.Text = "No cow data to base forecast on.";
                ForecastResultLabel.TextColor = Colors.IndianRed;
                return;
            }
            unitProfit = avgCowProfit;
        }
        else
        {
            if (sheep.Count == 0)
            {
                ForecastResultLabel.Text = "No sheep data to base forecast on.";
                ForecastResultLabel.TextColor = Colors.IndianRed;
                return;
            }
            unitProfit = avgSheepProfit;
        }

        double unitRounded = Math.Round(unitProfit, 1, MidpointRounding.AwayFromZero);

        double estimated = unitProfit * qty;

        ForecastResultLabel.Text =
            $"Buying {qty} {type}{(qty == 1 ? "" : "s")} would bring an estimated daily profit: ${estimated:F1}";
        ForecastResultLabel.TextColor = estimated >= 0 ? Colors.LimeGreen : Colors.IndianRed;
    }
    private async void OnForecastQtyCompleted(object sender, EventArgs e)
    {
        // Reuse the same logic as the Calculate button
        OnForecastClicked(sender, EventArgs.Empty);
    }

}