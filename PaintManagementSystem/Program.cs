// See https://aka.ms/new-console-template for more information
using PaintManagementSystem.Models;
using PaintManagementSystem.Enums;

PaintProduct paintProduct1 = new PaintProduct("BrandA", PaintType.BaseCoat, new PaintSpecification("White",10) , 100.00m);
PaintProduct paintProduct2 = new PaintProduct("BrandB", PaintType.Glossy, new PaintSpecification("Gray",15) , 150.00m);
PaintProduct paintProduct3 = new PaintProduct("BrandC", PaintType.Matte, new PaintSpecification("Blue",20) , 200.00m);

paintProduct1.DisplayInfo();
paintProduct2.DisplayInfo();
paintProduct3.DisplayInfo();

System.Console.WriteLine(new string('=', 50));

Order order1 = new Order(001,paintProduct1,5);

order1.DisplayOrder();
System.Console.WriteLine(order1.GetTotalPrice());