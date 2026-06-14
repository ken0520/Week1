using System;
using System.Security.Cryptography.X509Certificates;

namespace PaintManagementSystem.Models;

public class Order
{
    public int Id {get; set;}
    public readonly DateTime CreatedAt;
    public PaintProduct Product {get; set;}
    public int Quantity {get; set;}
    public decimal TotalPrice {get; set;}

    public Order (int id, PaintProduct product, int quantity)
    {
        Id = id;
        CreatedAt = DateTime.Now;
        Product = product;
        Quantity = quantity;
        TotalPrice = 0.00m;
    }

    public void DisplayOrder()
    {
        Product.DisplayInfo();
        System.Console.WriteLine($"Order id: {Id}, Quantity : {Quantity}, Order Created at: {CreatedAt}");
    }
    public decimal GetTotalPrice()
    {
        return Product.Price*Quantity;
    }
}
