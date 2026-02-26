using System;

namespace OOPInheritance;
public class CordPhones : Phones
{
    private double cordLenght;

    public CordPhones(string brand, double price, int batteryCapacity, double cordLenght)
           : base(brand, price, batteryCapacity)
    {
        this.cordLenght = cordLenght;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        System.Console.WriteLine($"Cord Lenght: {cordLenght} meters");
    }
}