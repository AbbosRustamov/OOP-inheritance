using System;

namespace OOPInheritance;
public class Stereos : SoundSystems
{
    private int speakerCount;

    public Stereos(string brand, double price, int power, int speakerCount)
           : base(brand, price, power)
    {
        this.speakerCount = speakerCount;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        System.Console.WriteLine($"Speakers: {speakerCount}");
    }
}