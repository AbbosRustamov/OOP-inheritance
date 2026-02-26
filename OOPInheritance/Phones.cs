using System;

namespace OOPInheritance;
public class Phones : ElectronicItems
{
    protected int batteryCapacity;

    public Phones(string brand, double price, int batteryCapacity)
           : base (brand, price)
    {
        this.batteryCapacity = batteryCapacity;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        System.Console.WriteLine($"Battary: {batteryCapacity} mAh");
    }
}