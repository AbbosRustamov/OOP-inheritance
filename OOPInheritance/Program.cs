using System;
namespace OOPInheritance;
class Program
{
    static void Main()
    {
        MobilePhones mobile = new MobilePhones("Samsung", 500, 4500, true);
        mobile.ShowInfo();

        System.Console.WriteLine("------------------");

        Stereos stereos = new Stereos("Sony", 1200, 300, 2);
        stereos.ShowInfo();
    }
}