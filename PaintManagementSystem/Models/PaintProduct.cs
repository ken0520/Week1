using System;
using System.Security.Cryptography.X509Certificates;
using PaintManagementSystem.Enums;

namespace PaintManagementSystem.Models;

public class PaintProduct
{
    public readonly int TaxRate;
    public const int DefaultDiscount= 5;
    public string Name {get; set;}
    public PaintType Type { get; set; }
    public PaintSpecification Specification {get; set;}
    public decimal Price {get; set;}

    public PaintProduct(string name, PaintType type, PaintSpecification specification, decimal price)
    {
        TaxRate = 10;
        Name = name;
        Type = type;
        Specification = specification;
        Price = price;
    }

    public decimal GetFinalPrice()
    {
        return (Price*(TaxRate/100))*(DefaultDiscount/100);
    }

    public void DisplayInfo()
    {
        System.Console.WriteLine($"Product detail : Name : {Name} Price : {Price} Paint Type : {Type}");
        Specification.DisplaySpecification();
    }

    public decimal GetMaxDiscount(int rate, bool isOverridable)
    {
        if(!isOverridable)
        {
            throw new Exception("Discount not applicable");
        }
        return (Price*(TaxRate/100))*(rate/100);
    }
}
