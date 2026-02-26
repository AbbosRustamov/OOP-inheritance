using System;

namespace OOPInheritance;
public class ElectronicItems
{
    protected string brand;
    protected double price;

    public ElectronicItems(string brand, double price)
    {
        this.brand = brand;
        this.price = price;
    }

    public virtual void ShowInfo()
    {
        System.Console.WriteLine($"Brand: {brand}");
        System.Console.WriteLine($"Price: {price}");
    }
}