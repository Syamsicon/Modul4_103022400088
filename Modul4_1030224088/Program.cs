// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;

class KodePaket 
{
    public string getKodePaket(string namaPaket) 
    {
        Dictionary<string, string> table = new Dictionary<string, string> { };
        table.Add("Basic", "P201");
        table.Add("Standard", "P202");
        table.Add("Premium", "P203");
        table.Add("Unlimited", "P204");
        table.Add("Gaming", "P205");
        table.Add("Streming", "P206");
        table.Add("Family", "P207");
        table.Add("Business", "P208");
        table.Add("Student", "P209");
        table.Add("Traveler", "P210");

        return table[namaPaket];
    }
}

class program
{
    static void Main(string[] args) 
    {
        KodePaket kp = new KodePaket();
        Console.WriteLine("paket Basic : " + kp.getKodePaket("Basic"));
        Console.WriteLine("paket Standard : " + kp.getKodePaket("Standard"));
        Console.WriteLine("paket Premium : " + kp.getKodePaket("Premium"));
        Console.WriteLine("paket Unlimited : " + kp.getKodePaket("Unlimited"));
        Console.WriteLine("paket Gaming : " + kp.getKodePaket("Gaming"));
        Console.WriteLine("paket Streming : " + kp.getKodePaket("Streming"));
        Console.WriteLine("paket Family : " + kp.getKodePaket("Family"));
        Console.WriteLine("paket Business : " + kp.getKodePaket("Business"));
        Console.WriteLine("paket Student : " + kp.getKodePaket("Student"));
        Console.WriteLine("paket Traveler : " + kp.getKodePaket("Traveler"));
    }
}