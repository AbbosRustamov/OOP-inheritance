using System;

namespace OOPInheritance;
public class MobilePhones : Phones
{
    private bool hasInternet;

    public MobilePhones(string brand, double price, int batteryCapacity, bool hasInternet)
           : base(brand, price, batteryCapacity)
    {
        this.hasInternet = hasInternet;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        System.Console.WriteLine($"Internet Support: {hasInternet}");
    }

}