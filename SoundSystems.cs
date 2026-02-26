using System;

namespace OOPInheritance;
public class SoundSystems : ElectronicItems
{
    protected int power;

    public SoundSystems(string brand, double price, int power)
           : base(brand, price)
    {
        this.power = power;
    }

    public void ShowInfo()
    {
        base.ShowInfo();
        System.Console.WriteLine($"Power: {power} W");
    }
}