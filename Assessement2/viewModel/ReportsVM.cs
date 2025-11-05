using Assessement2.Services;
using Microcharts;
using SkiaSharp;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Assessement2.viewModel;
public class LegendItem
{
    public string Label { get; set; } = "";
    public string ValueLabel { get; set; } = "";
    public string ColorHex { get; set; } = "#FFFFFF";
}

public class ReportsVm : INotifyPropertyChanged
{
    private readonly IChartDataService _data;

    public Chart? TypeBar { get; private set; }
    public Chart? ColourPie { get; private set; }
    public Chart? CostBar { get; private set; }

    public string CountSummary { get; private set; } = "";
    public string CostSummary { get; private set; } = "";

    public ObservableCollection<LegendItem> ColourLegend { get; } = new();

    public Command RefreshCommand { get; }

    public ReportsVm(IChartDataService data)
    {
        _data = data;
        RefreshCommand = new Command(async () => await LoadAsync());
        _ = LoadAsync();
    }

    public async Task LoadAsync()
    {
        // 1) Type count (bar)
        var (cows, sheep) = await _data.GetTypeCountsAsync();
        CountSummary = $"Total: {cows + sheep}";
        TypeBar = new BarChart
        {
            LabelTextSize = 24,
            BackgroundColor = SKColors.Transparent,
            Entries = new[]
            {
                Entry(cows,  "Cows",  "#7DD3FC"), // sky-300
                Entry(sheep, "Sheep", "#F472B6"), // pink-400
            }
        };

        // 2) Colour distribution (pie)
        var colorData = await _data.GetColourCountsAsync();
        ColourLegend.Clear();
        var pieEntries = new List<ChartEntry>();

        foreach (var kv in colorData.OrderByDescending(k => k.Value))
        {
            var hex = PickColourHex(kv.Key); 
            pieEntries.Add(Entry(kv.Value, kv.Key, hex));
            ColourLegend.Add(new LegendItem { Label = kv.Key, ValueLabel = kv.Value.ToString(), ColorHex = hex });
        }

        ColourPie = new PieChart
        {
            BackgroundColor = SKColors.Transparent,
            LabelTextSize = 24,
            Entries = pieEntries
        };

        // 3) Costs (bar)
        var (cowCost, sheepCost) = await _data.GetCostsByTypeAsync();
        CostSummary = $"Total: {(cowCost + sheepCost):0}";

        CostBar = new BarChart
        {
            BackgroundColor = SKColors.Transparent,
            LabelTextSize = 24,
            Entries = new[]
            {
                Entry((float)cowCost,   "Cow $",   "#34D399"), // green-400
                Entry((float)sheepCost, "Sheep $", "#FBBF24"), // amber-400
            }
        };

        OnPropertyChanged(nameof(TypeBar));
        OnPropertyChanged(nameof(ColourPie));
        OnPropertyChanged(nameof(CostBar));
        OnPropertyChanged(nameof(CountSummary));
        OnPropertyChanged(nameof(CostSummary));
        OnPropertyChanged(nameof(ColourLegend));
    }

    private static ChartEntry Entry(float value, string label, string hex) =>
        new(value)
        {
            Label = label,
            ValueLabel = value.ToString("0"),
            Color = SKColor.Parse(hex),
            ValueLabelColor = SKColor.Parse("#EDEFF5"),
            TextColor = SKColor.Parse("#AAB2C8")
        };

    private static string PickColourHex(string name) => (name?.Trim().ToLower()) switch
    {
        "white" => "#E5E7EB",
        "black" => "#9CA3AF",
        "red" => "#EF4444",
        "brown" => "#A16207",
        "grey" => "#9CA3AF",
        _ => "#8B5CF6"   // fallback violet
    };

    public event PropertyChangedEventHandler? PropertyChanged;
    void OnPropertyChanged([CallerMemberName] string? p = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
}