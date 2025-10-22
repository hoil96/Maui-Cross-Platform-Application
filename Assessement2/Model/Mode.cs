namespace Assessement2;

public class Farm
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public double Expense { get; set; }
    public double Weight { get; set; }
    public string? Colour { get; set; }

    public double Tax => Weight * 0.02;
    public override string ToString()
    {
        return $"{this.GetType().Name,-10}{this.Id,-5}{this.Expense,-10}{this.Weight,-10}{this.Colour,-10}";
    }
}
[Table("Cow")]
public class Cow : Farm
{
    public double Milk { get; set; }

    public double Income => Milk * 9.4;
    public double Cost => Expense + Tax;
    public double Profit => Income - Cost;


    public override string ToString()
    {
        return base.ToString() +
               $" Milk:{Milk,-8} Income:{Income,-8:F1} Tax:{Tax,-8:F1} Profit:{Profit,-8:F1}";
    }
}

[Table("Sheep")]
public class Sheep : Farm
{
    public double Wool { get; set; }

    public double Income => Wool * 6.2;
    public double Cost => Expense + Tax;
    public double Profit => Income - Cost;

    public override string ToString()
    {
        return base.ToString() +
               $" Wool:{Wool,-8} Income:{Income,-8:F1} Tax:{Tax,-8:F1} Profit:{Profit,-8:F1}";
    }
}
