using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Maui.Storage;
using System.Text;
using System.IO;

namespace Assessement2.views;

public partial class LivestockPg : ContentPage
{
    private readonly Database _db = new();
    private readonly ObservableCollection<Farm> _visible = new();
    private List<Farm> _all = new();
    private bool _viewReady;
    private Farm? _selected;
    private enum SortKey { Weight = 0, Colour = 1, Cost = 2, Profit = 3 }
    private SortKey _currentSort = SortKey.Weight;

    public LivestockPg()
    {
        InitializeComponent();
        LivestockList.ItemsSource = _visible;

        Loaded += async (_, __) =>
        {
            _viewReady = true;

            if (SortPicker != null && SortPicker.SelectedIndex < 0)
                SortPicker.SelectedIndex = 0; // Weight

            _currentSort = (SortKey)(SortPicker?.SelectedIndex ?? 0);
            await ReloadAsync();
        };
    }

    private async Task ReloadAsync()
    {
        try
        {
            if (RefreshHost != null && !RefreshHost.IsRefreshing)
                RefreshHost.IsRefreshing = true;

            _all = await _db.ReadItemsAsync();
            ApplyFilters();

            LivestockList.SelectedItem = null;
            _selected = null;
            BtnDelete.IsEnabled = false;
            BtnEdit.IsEnabled = false;
            LblSelected.Text = "No item selected";
        }
        finally
        {
            if (RefreshHost != null)
                RefreshHost.IsRefreshing = false;
        }
    }

    private void ApplyFilters()
    {
        if (!_viewReady || SearchBox == null || TypePicker == null || ColourPicker == null)
            return;

        string q = (SearchBox.Text ?? "").Trim().ToLowerInvariant();
        string type = (TypePicker.SelectedItem as string ?? "All").ToLowerInvariant();
        string colour = (ColourPicker.SelectedItem as string ?? "All").ToLowerInvariant();

        IEnumerable<Farm> data = _all ?? Enumerable.Empty<Farm>();

        if (type != "all")
            data = data.Where(x => x.GetType().Name.Equals(type, StringComparison.OrdinalIgnoreCase));

        if (colour != "all")
            data = data.Where(x => (x.Colour ?? "").Equals(colour, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrEmpty(q))
            data = data.Where(x =>
                x.Id.ToString().Contains(q) ||
                (x.Colour ?? "").ToLowerInvariant().Contains(q));

        var filtered = ApplySort(data, _currentSort);
        _visible.Clear();
        foreach (var item in filtered)
            _visible.Add(item);
    }

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _selected = e.CurrentSelection?.FirstOrDefault() as Farm;
        bool has = _selected != null;

        BtnDelete.IsEnabled = has;
        BtnEdit.IsEnabled = has;

        LblSelected.Text = has

            ? $"{_selected!.GetType().Name} #{_selected.Id} selected"
            : "No item selected";
    }

    private async void OnDeleteSelected(object sender, EventArgs e)
    {
        if (_selected == null) return;

        bool ok = await DisplayAlert("Confirm delete",
            $"Delete {_selected.GetType().Name} #{_selected.Id}?", "Yes", "No");
        if (!ok) return;

        await _db.DeleteItemAsync(_selected);
        await ReloadAsync();
    }

    private async void OnEditSelected(object sender, EventArgs e)
    {
        if (_selected == null) return;

        // Common fields
        string expStr = await DisplayPromptAsync("Edit", $"Expense (current: {_selected.Expense:F1})");
        if (string.IsNullOrWhiteSpace(expStr) || !double.TryParse(expStr, out double newExpense)) return;

        string wStr = await DisplayPromptAsync("Edit", $"Weight (current: {_selected.Weight:F1})");
        if (string.IsNullOrWhiteSpace(wStr) || !double.TryParse(wStr, out double newWeight)) return;

        string newColour = await DisplayPromptAsync("Edit", $"Colour (black/red/white) (current: {_selected.Colour})");
        if (string.IsNullOrWhiteSpace(newColour)) return;
        newColour = newColour.Trim().ToLowerInvariant();
        if (newColour != "black" && newColour != "red" && newColour != "white")
        {
            await DisplayAlert("Error", "Colour must be black, red, or white.", "OK");
            return;
        }

        // Type-specific field + update
        if (_selected is Cow cow)
        {
            string milkStr = await DisplayPromptAsync("Edit", $"Milk (current: {cow.Milk:F1})");
            if (string.IsNullOrWhiteSpace(milkStr) || !double.TryParse(milkStr, out double newMilk)) return;

            cow.Expense = newExpense;
            cow.Weight = newWeight;
            cow.Colour = newColour;
            cow.Milk = newMilk;

            await _db.UpdateCowAsync(cow);
        }
        else if (_selected is Sheep sheep)
        {
            string woolStr = await DisplayPromptAsync("Edit", $"Wool (current: {sheep.Wool:F1})");
            if (string.IsNullOrWhiteSpace(woolStr) || !double.TryParse(woolStr, out double newWool)) return;

            sheep.Expense = newExpense;
            sheep.Weight = newWeight;
            sheep.Colour = newColour;
            sheep.Wool = newWool;

            await _db.UpdateSheepAsync(sheep);
        }

        await ReloadAsync();
        await DisplayAlert("Updated", "Record updated successfully.", "OK");
    }

    private List<Farm> ApplySort(IEnumerable<Farm> data, SortKey key)
    {
        return key switch
        {
            SortKey.Weight => data.OrderByDescending(x => x.Weight)
                                  .ThenBy(x => x.Id).ToList(),

            SortKey.Colour => data.OrderByDescending(x => (x.Colour ?? string.Empty).ToLowerInvariant())
                                  .ThenBy(x => x.Id).ToList(),

            SortKey.Cost => data.OrderByDescending(x => x.Cost)
                                  .ThenBy(x => x.Id).ToList(),

            SortKey.Profit => data.OrderByDescending(x => x.Profit)
                                  .ThenBy(x => x.Id).ToList(),

            _ => data.ToList()
        };
    }

    private void OnSortChanged(object sender, EventArgs e)
    {
        _currentSort = (SortKey)(SortPicker?.SelectedIndex ?? 0);

        var sorted = ApplySort(_visible, _currentSort);
        _visible.Clear();
        foreach (var item in sorted) _visible.Add(item);
    }

    private void OnSortByWeight(object sender, EventArgs e)
    {
        var sorted = _visible.OrderByDescending(x => x.Weight).ToList();
        _visible.Clear();
        foreach (var item in sorted)
            _visible.Add(item);
    }

    private async void OnExportData(object sender, EventArgs e)
    {
        if (_visible.Count == 0)
        {
            await DisplayAlert("Export", "No data to export.", "OK");
            return;
        }

        // Build CSV (adjust columns if you like)
        var sb = new StringBuilder();
        sb.AppendLine("Type,Id,Expense,Weight,Colour,Extra,Tax");

        foreach (var x in _visible)
        {
            var type = x.GetType().Name;
            var extra = x is Cow c ? c.Milk.ToString("0.###")
                      : x is Sheep s ? s.Wool.ToString("0.###")
                      : "";
            var tax = (x.Weight * 0.02).ToString("0.###"); // or x.Tax if you have it

            sb.AppendLine($"{type},{x.Id},{x.Expense:0.###},{x.Weight:0.###},{x.Colour},{extra},{tax}");
        }

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(sb.ToString()));
        var suggestedName = $"Livestock_{DateTime.Now:yyyyMMdd_HHmm}.csv";

        var result = await FileSaver.Default.SaveAsync(
            suggestedName,
            stream,
            cancellationToken: default);

        if (result.IsSuccessful)
            await DisplayAlert("Exported", $"Saved to:\n{result.FilePath}", "OK");
        else
            await DisplayAlert("Export failed", result.Exception?.Message ?? "Unknown error", "OK");
    }

    private void OnSearchChanged(object sender, Microsoft.Maui.Controls.TextChangedEventArgs e) => ApplyFilters();
    private void OnTypeChanged(object sender, EventArgs e) => ApplyFilters();
    private void OnColourChanged(object sender, EventArgs e) => ApplyFilters();
    private async void OnRefresh(object sender, EventArgs e) => await ReloadAsync();
}