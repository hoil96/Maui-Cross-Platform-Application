using Assessement2.Model;

namespace Assessement2;

public class MainAppConsole
{
    public ObservableCollection<Farm> Livestock { get; set; }
    public readonly Database database;

    public MainAppConsole()
    {
        Livestock = new ObservableCollection<Farm>();
        database = new Database();
    }

    public async Task ReadDB()
    {
        Livestock.Clear();
        var items = await database.ReadItemsAsync();
        items.ForEach(x => Livestock.Add(x));
    }

    public async Task InitializeAsync() => await ReadDB();

    public void QueryById()
    {
        while (true)
        {
            Write("Enter livestock id: ");
            string? input = ReadLine();

            if (!int.TryParse(input, out int id))
            {
                WriteLine("Invalid input.");
                continue;
            }

            var animal = Livestock.FirstOrDefault(e => e.Id == id);
            if (animal == null)
            {
                WriteLine($"No livestock found with id: {id}");
            }
            else
            {
                WriteLine("Matching livestock:");
                WriteLine(animal);
                break;
            }
        }
    }

    public async Task RunAsync()
    {
        while (true)
        {
            Console.WriteLine("====Menu====");
            Console.WriteLine("1. Insert record");
            Console.WriteLine("2. Delete record");
            Console.WriteLine("3. Update record");
            Console.WriteLine("4. View all");
            Console.WriteLine("0. Exit");
            Console.Write("Select: ");
            var input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    await InsertRecordAsync();
                    break;
                case "2":
                    await DeleteRecordAsync();
                    break;
                case "3":
                    await UpdateRecordAsync();
                    break;
                case "4":
                    await DisplayAllAsync();
                    break;
                case "0":
                    return;
            }
        }
    }

    private async Task InsertRecordAsync()
    {
        Console.WriteLine("====Insert records====");
        Console.Write("Enter livestock type (cow/sheep): ");
        string type = Console.ReadLine()?.ToLower();

        Console.Write("Enter expense: ");
        double expense = double.Parse(Console.ReadLine() ?? "0");

        Console.Write("Enter weight: ");
        double weight = double.Parse(Console.ReadLine() ?? "0");

        Console.Write("Enter livestock colour (black/red/white): ");
        string colour = Console.ReadLine();

        if (type == "cow")
        {
            Console.Write("Enter milk: ");
            double milk = double.Parse(Console.ReadLine() ?? "0");
            Cow cow = new Cow { Expense = expense, Weight = weight, Colour = colour, Milk = milk };
            await database.InsertCowAsync(cow);
            Console.WriteLine($"Record added: Cow {expense} {weight} {colour} {milk}");
        }
        else if (type == "sheep")
        {
            Console.Write("Enter wool: ");
            double wool = double.Parse(Console.ReadLine() ?? "0");
            Sheep sheep = new Sheep { Expense = expense, Weight = weight, Colour = colour, Wool = wool };
            await database.InsertSheepAsync(sheep);
            Console.WriteLine($"Record added: Sheep {expense} {weight} {colour} {wool}");
        }
        else
        {
            Console.WriteLine("Invalid livestock type");
        }
    }

    private async Task DeleteRecordAsync()
    {
        Console.WriteLine("====Delete records====");
        await DisplayAllAsync();

        Console.Write("Enter livestock id: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid input");
            return;
        }

        var all = await database.ReadItemsAsync();
        var item = all.FirstOrDefault(x => x.Id == id);

        if (item == null)
        {
            Console.WriteLine($"Non-existent livestock id: {id}");
            return;
        }

        await database.DeleteItemAsync(item);
        Console.WriteLine($"Record deleted: {item.GetType().Name} {item.Id}");
    }

    private async Task UpdateRecordAsync()
    {
        Console.WriteLine("====Update records====");
        await DisplayAllAsync();

        Console.Write("Enter livestock id: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid input");
            return;
        }

        var all = await database.ReadItemsAsync();
        var item = all.FirstOrDefault(x => x.Id == id);

        if (item == null)
        {
            Console.WriteLine($"Non-existent livestock id: {id}");
            return;
        }

        Console.WriteLine($"Existing record to be updated: {item}");

        Console.Write("Enter expense: ");
        item.Expense = double.Parse(Console.ReadLine() ?? "0");

        Console.Write("Enter weight: ");
        item.Weight = double.Parse(Console.ReadLine() ?? "0");

        Console.Write("Enter livestock colour (black/red/white): ");
        item.Colour = Console.ReadLine();

        if (item is Cow cow)
        {
            Console.Write("Enter milk: ");
            cow.Milk = double.Parse(Console.ReadLine() ?? "0");
        }
        else if (item is Sheep sheep)
        {
            Console.Write("Enter wool: ");
            sheep.Wool = double.Parse(Console.ReadLine() ?? "0");
        }

        await database.UpdateItemAsync(item);
        Console.WriteLine($"Record updated: {item}");
    }

    private async Task DisplayAllAsync()
    {
        Livestock.Clear();
        var all = await database.ReadItemsAsync();
        all.ForEach(x => Livestock.Add(x));

        Console.WriteLine("==Livestock List==");
        PrintAll();
    }

    public void PrintAll()
    {
        WriteLine("== Livestock List ==");
        WriteLine($"{"Type",-10}{"Id",-5}{"Expense",-10}{"Weight",-10}{"Colour",-10}Details");
        foreach (var item in Livestock)
        {
            WriteLine(item);
        }
    }

}
