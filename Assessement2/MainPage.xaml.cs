using System.Collections.ObjectModel;

namespace Assessement2;

public partial class MainPage : ContentPage
{
    private readonly Database _database;
    public ObservableCollection<Farm> Livestock { get; set; }

    public MainPage()
    {
        InitializeComponent();

        _database = new Database();
        Livestock = new ObservableCollection<Farm>();

        LivestockView.ItemsSource = Livestock;
    }

    // Load DB
    private async void OnLoadLivestockClicked(object sender, EventArgs e)
    {
        
        await LoadLivestockAsync();
    }

    private async Task LoadLivestockAsync()
    {
        Livestock.Clear();
        var all = await _database.ReadItemsAsync();
        foreach (var item in all)
        {
            Livestock.Add(item);
        }
    }

    private async void OnQueryClicked(object sender, EventArgs e)
    {
        if (Livestock.Count == 0)
        {
            QueryOutput.Text = "Error: No livestock data loaded.\n";
            return;
        }

        
        string type = await DisplayPromptAsync("Query", "Enter livestock type (All/Cow/Sheep):");
        if (string.IsNullOrWhiteSpace(type)) return;
        type = type.ToLower();

        string colour = await DisplayPromptAsync("Query", "Enter livestock colour (All/Black/Red/White):");
        if (string.IsNullOrWhiteSpace(colour)) return;
        colour = colour.ToLower();

        
        var query = Livestock.AsEnumerable();
        if (type != "all") query = query.Where(x => x.GetType().Name.ToLower() == type);
        if (colour != "all") query = query.Where(x => x.Colour?.ToLower() == colour);

        var list = query.ToList();
        int totalLivestock = Livestock.Count;
        int selectedCount = list.Count;

        // Calculate
        double avgWeight = list.Count > 0 ? list.Average(x => x.Weight) : 0;
        double totalTax = list.Sum(x => x.Tax);
        double totalProfit = 0;
        double produce = 0;

        foreach (var item in list)
        {
            switch (item)
            {
                case Cow cow:
                    totalProfit += cow.Profit;
                    produce += cow.Milk;
                    break;
                case Sheep sheep:
                    totalProfit += sheep.Profit;
                    produce += sheep.Wool;
                    break;
            }
        }

        double percentage = (double)selectedCount / totalLivestock * 100;

        
        QueryOutput.Text +=
            $"Enter livestock type (All/Cow/Sheep): {type}\n" +
            $"Enter livestock colour (All/Black/Red/White): {colour}\n" +
            $"----------------------------------------\n" +
            $"Number of livestock ({type.ToUpper()} in {colour.ToUpper()} colour): {selectedCount}\n" +
            $"Percentage of selected livestock: {percentage:F1}%\n" +
            $"Daily tax of selected livestocks: ${totalTax:F1}\n" +
            $"Profit: ${totalProfit:F1}\n" +
            $"Average weight: {avgWeight:F1} kg\n" +
            $"Produce amount: {produce:F1} kg\n" +
            $"----------------------------------------\n\n";
    }



    // Insert
    private async void OnInsertClicked(object sender, EventArgs e)
    {
        // Livestock Type 
        string type;
        while (true)
        {
            type = await DisplayPromptAsync("Insert", "Enter livestock type (cow/sheep):");
            if (string.IsNullOrWhiteSpace(type)) return; 

            type = type.ToLower();
            if (type == "cow" || type == "sheep")
                break;
            else
                await DisplayAlert("Error", "Invalid type. Please enter cow or sheep.", "OK");
        }

        // Expense 
        double expense;
        while (true)
        {
            string expenseStr = await DisplayPromptAsync("Insert", "Enter expense:");
            if (string.IsNullOrWhiteSpace(expenseStr)) return;

            if (double.TryParse(expenseStr, out expense))
                break;
            else
                await DisplayAlert("Error", "Invalid numeric input for expense.", "OK");
        }

        // Weight 
        double weight;
        while (true)
        {
            string weightStr = await DisplayPromptAsync("Insert", "Enter weight:");
            if (string.IsNullOrWhiteSpace(weightStr)) return;

            if (double.TryParse(weightStr, out weight))
                break;
            else
                await DisplayAlert("Error", "Invalid numeric input for weight.", "OK");
        }

        // Colour 
        string colour;
        while (true)
        {
            colour = await DisplayPromptAsync("Insert", "Enter colour (black/red/white):");
            if (string.IsNullOrWhiteSpace(colour)) return;

            colour = colour.ToLower();
            if (colour == "black" || colour == "red" || colour == "white")
                break;
            else
                await DisplayAlert("Error", "Invalid colour. Please enter black, red, or white.", "OK");
        }

        if (type == "cow")
        {
            double milk;
            while (true)
            {
                string milkStr = await DisplayPromptAsync("Insert", "Enter milk:");
                if (string.IsNullOrWhiteSpace(milkStr)) return;

                if (double.TryParse(milkStr, out milk))
                    break;
                else
                    await DisplayAlert("Error", "Invalid numeric input for milk.", "OK");
            }

            var cow = new Cow { Expense = expense, Weight = weight, Colour = colour, Milk = milk };
            await _database.InsertCowAsync(cow);
        }
        else if (type == "sheep")
        {
            double wool;
            while (true)
            {
                string woolStr = await DisplayPromptAsync("Insert", "Enter wool:");
                if (string.IsNullOrWhiteSpace(woolStr)) return;

                if (double.TryParse(woolStr, out wool))
                    break;
                else
                    await DisplayAlert("Error", "Invalid numeric input for wool.", "OK");
            }

            var sheep = new Sheep { Expense = expense, Weight = weight, Colour = colour, Wool = wool };
            await _database.InsertSheepAsync(sheep);
        }

        
        await LoadLivestockAsync();
    }

    // Update
    private async void OnUpdateClicked(object sender, EventArgs e)
    {
        if (LivestockView.SelectedItem is not Farm selected)
        {
            await DisplayAlert("Error", "Select an item first", "OK");
            return;
        }

        string expenseStr = await DisplayPromptAsync("Update", $"Current Expense: {selected.Expense}");
        string weightStr = await DisplayPromptAsync("Update", $"Current Weight: {selected.Weight}");
        string colour = await DisplayPromptAsync("Update", $"Current Colour: {selected.Colour}");

        if (!double.TryParse(expenseStr, out double expense) || !double.TryParse(weightStr, out double weight))
        {
            await DisplayAlert("Error", "Invalid numeric input", "OK");
            return;
        }

        selected.Expense = expense;
        selected.Weight = weight;
        selected.Colour = colour;

        if (selected is Cow cow)
        {
            string milkStr = await DisplayPromptAsync("Update", $"Current Milk: {cow.Milk}");
            if (!double.TryParse(milkStr, out double milk)) return;
            cow.Milk = milk;
        }
        else if (selected is Sheep sheep)
        {
            string woolStr = await DisplayPromptAsync("Update", $"Current Wool: {sheep.Wool}");
            if (!double.TryParse(woolStr, out double wool)) return;
            sheep.Wool = wool;
        }

        await _database.UpdateItemAsync(selected);
        await LoadLivestockAsync();

    }

    // Delete
    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (LivestockView.SelectedItem is not Farm selected)
        {
            await DisplayAlert("Error", "Select an item first", "OK");
            return;
        }

        bool confirm = await DisplayAlert("Delete", $"Delete {selected.GetType().Name} {selected.Id}?", "Yes", "No");
        if (!confirm) return;

        await _database.DeleteItemAsync(selected);
        await LoadLivestockAsync();
    }
}
