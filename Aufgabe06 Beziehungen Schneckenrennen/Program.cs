using Aufgabe06_Beziehungen_Schneckenrennen.Klassen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aufgabe06_Beziehungen_Schneckenrennen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Rennschnecke snail1 = new Rennschnecke("Uschnecko Bolt", 3);
            Rennschnecke snail2 = new Rennschnecke("Bastian Schleimsteiger", 3);
            Rennschnecke snail3 = new Rennschnecke("Lance SlimeStrong", 3);
            Rennschnecke snail4 = new Rennschnecke("Glitschko", 3);

            Rennen rennen = new Rennen("Hocken-Schleimring", 10);
            rennen.AddRennschnecke(snail1);
            rennen.AddRennschnecke(snail2);
            rennen.AddRennschnecke(snail3);
            rennen.AddRennschnecke(snail4);

            Console.WriteLine(rennen.Ausgabe());
            if (rennen.ErmittleGwinner() == null)
            {
                rennen.Durchführen();
                Console.WriteLine(snail1.GetWeg());
                Console.WriteLine(snail2.GetWeg());
                Console.WriteLine(snail3.GetWeg());
                Console.WriteLine(snail4.GetWeg());

            }

        }
    }
}
