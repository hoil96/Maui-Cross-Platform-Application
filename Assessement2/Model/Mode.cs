namespace Assessement2;

public class Farm
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public double Expense { get; set; }
    public double Weight { get; set; }
    public string? Colour { get; set; }

    public double Tax => Weight * 0.02;

    public string DisplayInfo => ToString();

    public virtual string Extra => string.Empty;

    public override string ToString()
    {
        return $"{GetType().Name,-8}{Id,-6}{Expense,-10:F1}{Weight,-10:F1}{Colour,-10}";
    }
}
[Table("Cow")]
public class Cow : Farm
{
    public double Milk { get; set; }

    public double Income => Milk * 9.4;
    public double Cost => Expense + Tax;
    public double Profit => Income - Cost;

    public override string Extra => $"Milk: {Milk:F1}";

    public string DisplayInfo => ToString();

    public override string ToString()
    {
        return $"{GetType().Name,-8}{Id,-6}{Expense,-10:F1}{Weight,-10:F1}{Colour,-10}{Milk,-10:F1}";
    }
}

[Table("Sheep")]
public class Sheep : Farm
{
    public double Wool { get; set; }

    public double Income => Wool * 6.2;
    public double Cost => Expense + Tax;
    public double Profit => Income - Cost;

    public override string Extra => $"Wool: {Wool:F1}";

    public string DisplayInfo => ToString();

    public override string ToString()
    {
        return $"{GetType().Name,-8}{Id,-6}{Expense,-10:F1}{Weight,-10:F1}{Colour,-10}{Wool,-10:F1}";
    }
}
