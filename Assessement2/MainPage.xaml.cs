using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Assessement2;

public partial class MainPage : ContentPage
{
    private readonly Database _db = new();
    private readonly ObservableCollection<Farm> _visible = new();
    private List<Farm> _all = new();
    private Farm? _selected;
    private bool _viewReady;

    public MainPage()
    {
        InitializeComponent();

        LivestockView.ItemsSource = _visible;

        Loaded += async (_, __) =>
        {
            _viewReady = true;
            ToggleExtraInputs();
            await ReloadAsync();
        };
    }

    // Load DB
    private async void OnLoadLivestockClicked(object sender, EventArgs e)
    {
        var type = ((TypePicker?.SelectedItem as string) ?? "Cow").ToLowerInvariant();
        bool isCow = type == "cow";
        if (MilkLabel != null) MilkLabel.IsVisible = isCow;
        if (MilkEntry != null) MilkEntry.IsVisible = isCow;
        if (WoolLabel != null) WoolLabel.IsVisible = !isCow;
        if (WoolEntry != null) WoolEntry.IsVisible = !isCow;
    }

    private void ClearForm()
    {
        if (IdEntry != null) IdEntry.Text = string.Empty;
        if (TypePicker != null) TypePicker.SelectedIndex = 0;
        if (ColourPicker != null) ColourPicker.SelectedIndex = 0;
        if (ExpenseEntry != null) ExpenseEntry.Text = string.Empty;
        if (WeightEntry != null) WeightEntry.Text = string.Empty;
        if (MilkEntry != null) MilkEntry.Text = string.Empty;
        if (WoolEntry != null) WoolEntry.Text = string.Empty;

        if (ExpenseError != null) ExpenseError.IsVisible = false;
        if (WeightError != null) WeightError.IsVisible = false;

        _selected = null;
        if (SelectedLabel != null) SelectedLabel.Text = "No item selected";
        if (BtnEdit != null) BtnEdit.IsEnabled = false;
        if (BtnDelete != null) BtnDelete.IsEnabled = false;
        if (IdEntry != null) { IdEntry.IsVisible = true; IdEntry.Text = string.Empty; }

        ToggleExtraInputs();
    }

    private bool TryGetForm(out string type, out string colour, out double expense, out double weight, out double extra, out string error)
    {
        type = (TypePicker?.SelectedItem as string ?? "").ToLowerInvariant();
        colour = (ColourPicker?.SelectedItem as string ?? "").ToLowerInvariant();
        error = string.Empty; extra = 0; expense = 0; weight = 0;

        if (ExpenseError != null) ExpenseError.IsVisible = false;
        if (WeightError != null) WeightError.IsVisible = false;

        if (type != "cow" && type != "sheep") { error = "Type must be Cow or Sheep."; return false; }
        if (ExpenseEntry?.Text is null || !double.TryParse(ExpenseEntry.Text, out expense) || expense < 0)
        { if (ExpenseError != null) ExpenseError.IsVisible = true; error = "Expense must be a non-negative number."; return false; }
        if (WeightEntry?.Text is null || !double.TryParse(WeightEntry.Text, out weight) || weight <= 0)
        { if (WeightError != null) WeightError.IsVisible = true; error = "Weight must be a positive number."; return false; }

        if (type == "cow")
        {
            if (MilkEntry?.Text is null || !double.TryParse(MilkEntry.Text, out extra) || extra < 0)
            { error = "Milk must be a non-negative number."; return false; }
        }
        else
        {
            if (WoolEntry?.Text is null || !double.TryParse(WoolEntry.Text, out extra) || extra < 0)
            { error = "Wool must be a non-negative number."; return false; }
        }
        return true;
    }

    private IEnumerable<Farm> ApplySortAndFilter(IEnumerable<Farm> data)
    {
        string q = (SearchBox?.Text ?? "").Trim().ToLowerInvariant();
        if (!string.IsNullOrEmpty(q))
            data = data.Where(x => x.Id.ToString().Contains(q) || (x.Colour ?? "").ToLowerInvariant().Contains(q));

        return (SortPicker?.SelectedIndex ?? 0) switch
        {
            0 => data.OrderByDescending(x => x.Weight).ThenBy(x => x.Id),
            1 => data.OrderBy(x => (x.Colour ?? "").ToLowerInvariant()).ThenBy(x => x.Id),
            2 => data.OrderBy(x => x.Id),
            _ => data
        };
    }

    private void RefreshVisible()
    {
        if (!_viewReady) return;
        var filtered = ApplySortAndFilter(_all);
        _visible.Clear();
        foreach (var item in filtered) _visible.Add(item);

        if (StatTotal != null) StatTotal.Text = _all.Count.ToString();
        if (StatTax != null) StatTax.Text = $"${_all.Sum(x => x.Weight * 0.02):F2}";
        if (StatAvgWeight != null) StatAvgWeight.Text = _all.Count == 0 ? "0.0 kg" : $"{_all.Average(x => x.Weight):F1} kg";
    }

    private void LogLine(string text) { if (Log != null) Log.Text += (text.EndsWith("\n") ? text : text + "\n"); }

    private void OnTypeChanged(object? sender, EventArgs e) { if (_viewReady) ToggleExtraInputs(); }

    private void OnValidateNumbers(object? sender, EventArgs e)
    {
        if (sender is Entry entry && !string.IsNullOrWhiteSpace(entry.Text) && !double.TryParse(entry.Text, out _))
            entry.Text = string.Empty;
    }

    private async void OnLoadClicked(object? sender, EventArgs e) => await ReloadAsync();

    private async Task ReloadAsync()
    {
        try
        {
            if (RefreshHost != null && !RefreshHost.IsRefreshing) RefreshHost.IsRefreshing = true;
            _all = await _db.ReadItemsAsync();
            RefreshVisible();

            if (LivestockView != null) LivestockView.SelectedItem = null;

            _selected = null;
            if (SelectedLabel != null) SelectedLabel.Text = "No item selected";
            if (BtnEdit != null) BtnEdit.IsEnabled = false;
            if (BtnDelete != null) BtnDelete.IsEnabled = false;
        }
        finally { if (RefreshHost != null) RefreshHost.IsRefreshing = false; }
    }

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        if (!TryGetForm(out var type, out var colour, out var expense, out var weight, out var extra, out var error))
        { await DisplayAlert("Invalid input", error, "OK"); return; }

        bool isEdit = int.TryParse(IdEntry?.Text, out int id) && id > 0;

        if (isEdit)
        {
            var existing = _all.FirstOrDefault(x => x.Id == id);
            if (existing == null) { await DisplayAlert("Error", "Selected item no longer exists.", "OK"); await ReloadAsync(); return; }

            if (existing is Cow ec && type == "cow")
            { ec.Expense = expense; ec.Weight = weight; ec.Colour = colour; ec.Milk = extra; await _db.UpdateCowAsync(ec); LogLine($"Record updated: Cow   {ec.Id}"); }
            else if (existing is Sheep es && type == "sheep")
            { es.Expense = expense; es.Weight = weight; es.Colour = colour; es.Wool = extra; await _db.UpdateSheepAsync(es); LogLine($"Record updated: Sheep {es.Id}"); }
            else
            {
                await _db.DeleteItemAsync(existing);
                if (type == "cow")
                { await _db.InsertCowAsync(new Cow { Expense = expense, Weight = weight, Colour = colour, Milk = extra }); LogLine($"Type changed → Cow added."); }
                else
                { await _db.InsertSheepAsync(new Sheep { Expense = expense, Weight = weight, Colour = colour, Wool = extra }); LogLine($"Type changed → Sheep added."); }
            }

            await ReloadAsync();
            await DisplayAlert("Saved", "Record updated.", "OK");
        }
        else
        {
            if (type == "cow")
            { await _db.InsertCowAsync(new Cow { Expense = expense, Weight = weight, Colour = colour, Milk = extra }); LogLine($"Record added: Cow"); }
            else
            { await _db.InsertSheepAsync(new Sheep { Expense = expense, Weight = weight, Colour = colour, Wool = extra }); LogLine($"Record added: Sheep"); }

            await ReloadAsync();
            await DisplayAlert("Saved", "Record added.", "OK");
        }

        ClearForm();
    }

    private void OnClearClicked(object? sender, EventArgs e) => ClearForm();

    private void OnSearchChanged(object? sender, TextChangedEventArgs e) => RefreshVisible();

    private void OnSortChanged(object? sender, EventArgs e) => RefreshVisible();

    private void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        _selected = e.CurrentSelection?.FirstOrDefault() as Farm;
        bool has = _selected != null;
        if (BtnEdit != null) BtnEdit.IsEnabled = has;
        if (BtnDelete != null) BtnDelete.IsEnabled = has;
        if (SelectedLabel != null) SelectedLabel.Text = has ? $"{_selected!.GetType().Name} #{_selected.Id} selected" : "No item selected";
    }

    private async void OnEditSelected(object? sender, EventArgs e)
    {
        if (_selected == null) return;

        if (IdEntry != null) IdEntry.Text = _selected.Id.ToString();
        if (TypePicker != null) TypePicker.SelectedIndex = _selected is Cow ? 0 : 1;

        if (ColourPicker != null)
        {
            var c = _selected.Colour ?? "Black";
            ColourPicker.SelectedItem =
                c.Equals("black", StringComparison.OrdinalIgnoreCase) ? "Black" :
                c.Equals("red", StringComparison.OrdinalIgnoreCase) ? "Red" :
                c.Equals("white", StringComparison.OrdinalIgnoreCase) ? "White" : "Black";
        }

        if (ExpenseEntry != null) ExpenseEntry.Text = _selected.Expense.ToString("0.###");
        if (WeightEntry != null) WeightEntry.Text = _selected.Weight.ToString("0.###");

        if (_selected is Cow cow) { ToggleExtraInputs(); if (MilkEntry != null) MilkEntry.Text = cow.Milk.ToString("0.###"); if (WoolEntry != null) WoolEntry.Text = string.Empty; }
        if (_selected is Sheep shp) { ToggleExtraInputs(); if (WoolEntry != null) WoolEntry.Text = shp.Wool.ToString("0.###"); if (MilkEntry != null) MilkEntry.Text = string.Empty; }

        if (IdEntry != null) IdEntry.IsVisible = true; 
        await Task.CompletedTask;
    }

    private async void OnDeleteSelected(object? sender, EventArgs e)
    {
        if (_selected == null) return;

        bool ok = await DisplayAlert("Confirm delete", $"Delete {_selected.GetType().Name} #{_selected.Id}?", "Yes", "No");
        if (!ok) return;

        await _db.DeleteItemAsync(_selected);
        LogLine($"Record deleted: {_selected.GetType().Name} {_selected.Id}");

        await ReloadAsync();
        _selected = null;
        ClearForm();
        await DisplayAlert("Deleted", "Record deleted.", "OK");
    }

    private async void OnRefresh(object? sender, EventArgs e) => await ReloadAsync();
}
