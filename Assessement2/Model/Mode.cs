namespace Assessement2;

public abstract class Farm
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public double Expense { get; set; }
    public double Weight { get; set; }
    public string? Colour { get; set; }

   

    // abstract 
    public abstract double Income { get; }
    public abstract double Produce { get; }
    public double Cost => Expense + Tax;
    public double Profit => Income - Cost;

    public double Tax => Weight * 0.02;

    public virtual string DisplayInfo =>
        $"{GetType().Name,-7}{Id,-8}{Expense,-8:F1}{Weight,-10:F1}{Colour,-8}";

    public override string ToString()
    {
        return $"{GetType().Name,-8}{Id,-6}{Expense,-10:F1}{Weight,-10:F1}{Colour,-10}";
    }
}
[Table("Cow")]
public class Cow : Farm
{
    public double Milk { get; set; }
    public override double Income => Milk * 9.4;
    public override double Produce => Milk;

    //public double Cost => Expense + Tax;
    //public double Profit => Income - Cost;

    public override string DisplayInfo =>
        $"{base.DisplayInfo}{Milk,-8:F1}";

}

[Table("Sheep")]
public class Sheep : Farm
{
    public double Wool { get; set; }

    public override double Produce => Wool;
    public override double Income => Wool * 6.2;
    //public double Cost => Expense + Tax;
    //public double Profit => Income - Cost;


    public override string DisplayInfo =>
        $"{base.DisplayInfo}{Wool,-8:F1}";
}
