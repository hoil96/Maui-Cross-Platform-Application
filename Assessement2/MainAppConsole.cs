namespace Assessement2;

public class MainAppConsole
{
    public ObservableCollection<Farm> Livestock { get; set; }
    public readonly Database database;

    public MainAppConsole()
    {
        Livestock = new ObservableCollection<Farm>();
        database = new Database();
        ReadDB().Wait();
    }

    public async Task ReadDB()
    {
        var items = await database.ReadItemsAsync();
        items.ForEach(x => Livestock.Add(x));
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
}
