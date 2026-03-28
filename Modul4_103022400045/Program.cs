using Modul4_103022400045;
using System;

class Program
{
    static void Main(string[] args)
    {

        Console.WriteLine("=== Kode Paket ===");
        KodePaket kp = new KodePaket();
        Console.WriteLine(kp.getKodePaket("Basic"));
        Console.WriteLine(kp.getKodePaket("Standard"));
        Console.WriteLine(kp.getKodePaket("Premium"));
        Console.WriteLine(kp.getKodePaket("Unlimited"));
        Console.WriteLine(kp.getKodePaket("Gaming"));
        Console.WriteLine(kp.getKodePaket("Streaming"));
        Console.WriteLine(kp.getKodePaket("Family"));
        Console.WriteLine(kp.getKodePaket("Business"));
        Console.WriteLine(kp.getKodePaket("Student"));
        Console.WriteLine(kp.getKodePaket("Traveler"));


        Console.WriteLine("\n=== Mesin Kopi ===");
        MesinKopi mk = new MesinKopi();
        mk.ChangeState(MesinKopi.State.STANDBY);
        mk.ChangeState(MesinKopi.State.BREWING);
        mk.ChangeState(MesinKopi.State.STANDBY);
        mk.ChangeState(MesinKopi.State.MAINTENANCE);
        mk.ChangeState(MesinKopi.State.STANDBY);
        mk.ChangeState(MesinKopi.State.OFF);

    }
}