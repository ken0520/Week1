using System;

namespace PaintManagementSystem.Models;

public class PaintSpecification
{
    public string Color {get; set;}
    public int SizeInLiters {get; set;}

    public PaintSpecification(string color, int sizeInLiters)
    {
        Color = color;
        SizeInLiters = sizeInLiters;
    }

    public void DisplaySpecification ()
    {
        System.Console.WriteLine($"Paint specification : Paint color : {Color} Size/Liters : {SizeInLiters}");
    }
}
