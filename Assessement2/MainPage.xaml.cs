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
    // chart
    private async void OnOpenChartsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ChartsPage(Livestock.ToList()));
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

        if (all == null || all.Count == 0)
        {
            await DisplayAlert("Info", "No livestock found in database.", "OK");
            return;
        }

        foreach (var item in all)
            Livestock.Add(item);

        await DisplayAlert("Success", $"{Livestock.Count} records loaded successfully!", "OK");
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
        QueryOutput.Text += "\n==== Insert Records ====\n\n== Livestock List ==\n";

        foreach (var item in Livestock)
            QueryOutput.Text += item.ToString() + "\n";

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

        // Console output
        QueryOutput.Text += "\n==== Record added ====\n";
        foreach (var item in Livestock)
        {
            QueryOutput.Text += item.ToString() + "\n";
        }
        QueryOutput.Text += "=========================\n\n";

    }

    // Update
    private async void OnUpdateClicked(object sender, EventArgs e)
    {
        QueryOutput.Text += "\n==== Update Records ====\n\n== Livestock List ==\n";

        foreach (var item in Livestock)
            QueryOutput.Text += item.ToString() + "\n";

        int id;
        while (true)
        {
            string idInput = await DisplayPromptAsync("Update", "Enter livestock id:");
            if (string.IsNullOrWhiteSpace(idInput))
                return;

            if (!int.TryParse(idInput, out id))
            {
                await DisplayAlert("Error", "Invalid input. Please enter a numeric id.", "OK");
                continue; 
            }

            var record = Livestock.FirstOrDefault(x => x.Id == id);
            if (record == null)
            {
                await DisplayAlert("Error", $"Non-existent livestock id: {id}", "OK");
                continue; 
            }

           // Data
            QueryOutput.Text += $"Existing record to be updated: {record}\n";

            
            double newExpense, newWeight;
            string newColour;

            // Expense
            while (true)
            {
                string expenseInput = await DisplayPromptAsync("Update", "Enter new expense:");
                if (double.TryParse(expenseInput, out newExpense))
                    break;
                await DisplayAlert("Error", "Invalid numeric input for expense.", "OK");
            }

            // Weight
            while (true)
            {
                string weightInput = await DisplayPromptAsync("Update", "Enter new weight:");
                if (double.TryParse(weightInput, out newWeight))
                    break;
                await DisplayAlert("Error", "Invalid numeric input for weight.", "OK");
            }

            // Colour
            while (true)
            {
                newColour = await DisplayPromptAsync("Update", "Enter colour (black/red/white):");
                if (string.IsNullOrWhiteSpace(newColour)) continue;

                newColour = newColour.ToLower();
                if (newColour == "black" || newColour == "red" || newColour == "white")
                    break;
                await DisplayAlert("Error", "Invalid colour. Please enter black, red, or white.", "OK");
            }

            // === Cow or Sheep 
            if (record is Cow cow)
            {
                double newMilk;
                while (true)
                {
                    string milkInput = await DisplayPromptAsync("Update", "Enter milk:");
                    if (double.TryParse(milkInput, out newMilk))
                        break;
                    await DisplayAlert("Error", "Invalid numeric input for milk.", "OK");
                }

                cow.Expense = newExpense;
                cow.Weight = newWeight;
                cow.Colour = newColour;
                cow.Milk = newMilk;

                
                await _database.UpdateCowAsync(cow);

                QueryOutput.Text += $"Record updated: {cow}\n";
            }
            else if (record is Sheep sheep)
            {
                double newWool;
                while (true)
                {
                    string woolInput = await DisplayPromptAsync("Update", "Enter wool:");
                    if (double.TryParse(woolInput, out newWool))
                        break;
                    await DisplayAlert("Error", "Invalid numeric input for wool.", "OK");
                }

                sheep.Expense = newExpense;
                sheep.Weight = newWeight;
                sheep.Colour = newColour;
                sheep.Wool = newWool;

                
                await _database.UpdateSheepAsync(sheep);

                QueryOutput.Text += $"Record Updated: {sheep}\n";
            }

            
            await LoadLivestockAsync();
        }

    }



    // Delete
    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        QueryOutput.Text += "\n==== Deleted Records ====\n\n== Livestock List ==\n";

        foreach (var item in Livestock)
            QueryOutput.Text += item.ToString() + "\n";

        if (Livestock.Count == 0)
        {
            await DisplayAlert("Error", "No livestock loaded.", "OK");
            return;
        }


        while (true)
        {
            string idInput = await DisplayPromptAsync("Delete", "Enter livestock id to delete:");
            if (string.IsNullOrWhiteSpace(idInput))
                return;

            if (!int.TryParse(idInput, out int id))
            {
                await DisplayAlert("Error", "Invalid input. Please enter a numeric id.", "OK");
                continue;
            }

            var record = Livestock.FirstOrDefault(x => x.Id == id);
            if (record == null)
            {
                await DisplayAlert("Error", $"Non-existent livestock id: {id}", "OK");
                continue;
            }

            bool confirm = await DisplayAlert("Confirm Delete", $"Delete {record.GetType().Name} (ID: {record.Id})?", "Yes", "No");
            if (!confirm)
                return;

            await _database.DeleteItemAsync(record);
            await LoadLivestockAsync();
            QueryOutput.Text += $"Record Deleted: {record}\n";
            break;
        }

    }

    private void OnSortClicked(object sender, EventArgs e)
    {
        var sorted = Livestock.OrderByDescending(x => x.Weight).ToList();
        Livestock.Clear();
        foreach (var item in sorted)
            Livestock.Add(item);
    }

    private async void OnExportClicked(object sender, EventArgs e)
    {
        string exportPath = Path.Combine(FileSystem.AppDataDirectory, "LivestockExport.txt");
        var lines = Livestock.Select(x => x.ToString());
        await File.WriteAllLinesAsync(exportPath, lines);
        await DisplayAlert("Export Complete", $"Data exported to:\n{exportPath}", "OK");
    }

}
