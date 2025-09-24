using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aufgabe06_Beziehungen_Schneckenrennen.Klassen
{
    internal class Wettbüro
    {
        private string _rennen;
        private int _faktor;
        
        public Wettbüro(Rennen rennen, int faktor)
        {
            _rennen = rennen.GetRennName();
            _faktor = faktor;
        }

        public void WetteAnnehmen(string schneckenName, int wettEinsatz, string spieler)
        {

        }


    }
}
