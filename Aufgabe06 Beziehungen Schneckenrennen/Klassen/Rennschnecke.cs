using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aufgabe06_Beziehungen_Schneckenrennen.Klassen
{
    internal class Rennschnecke
    {
        private string _name;
        private int _max_g;
        private int _weg;

        public Rennschnecke(string n, int g)
        {
            _name = n;
            _max_g = g;
        }

        public int GetWeg()
        {
            return _weg;
        }

        public string GetName()
        {
            return _name;
        }

        public void Krieche()
        {
            Random strecke = new Random();
            _weg+=strecke.Next(0,_max_g);
        }

        public string Ausgabe()
        {
            return $"Name: {_name}\nGeschwindigkeit: {_max_g}\nWeg zurückhelegt: {_weg}";
        }

    }
}
