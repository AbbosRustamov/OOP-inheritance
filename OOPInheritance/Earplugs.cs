using System;

namespace OOPInheritance;
public class Earplugs : SoundSystems
{
    private bool isWireless;

    public Earplugs(string brand, double price, int power, bool isWireless)
           : base(brand, price, power)
    {
        this.isWireless = isWireless;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        System.Console.WriteLine($"Wireless: {isWireless}");
    }
}