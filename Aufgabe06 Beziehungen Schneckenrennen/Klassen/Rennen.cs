using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Aufgabe06_Beziehungen_Schneckenrennen.Klassen
{
    internal class Rennen
    {
        private string _name;
        private int _teilnehmerAnzahl;
        private List<Rennschnecke> _schneggen;
        private int _rennstrecke;
        private bool _gewinner=false;


        public Rennen(string name, int renntsrecke)
        {
            _name = name;
            _rennstrecke = renntsrecke;
            _schneggen=new List<Rennschnecke>();
        }

        public string GetRennName()
        {
            return _name;
        }

        public void AddRennschnecke(Rennschnecke schnail)
        {
            if (schnail != null)
            {
                _schneggen.Add(schnail);
            }
        }

        public string Ausgabe()
        {
            return $"Name: {_name}\nTeilnehmer: {_schneggen.Count}\nStreckenlänge: {_rennstrecke} Km";
        }

        public string ErmittleGwinner()
        {
                foreach (Rennschnecke s in _schneggen)
                {
                    if (s.GetWeg() > _rennstrecke)
                    {
                        Console.WriteLine($"Der Sieger ist: {s.GetName()}");
                        return s.GetName();
                    }
                    
                }
                return null;
            }

        public void LasseSchneckeKriechen()
        {
            
            foreach(Rennschnecke s in _schneggen)
            {
                s.Krieche();
                if (s.GetWeg() > _rennstrecke)
                {
                    _gewinner = true;
                    break;
                }
            }
            
        }

        public void Durchführen()
        {
            while (!_gewinner)
            {
                LasseSchneckeKriechen();
            }
            ErmittleGwinner();
        }

        public bool IstRennteilnehmer(string schneggen_name)
        {
            foreach(Rennschnecke s in _schneggen)
            {
                if (s.GetName() == schneggen_name)
                {
                    return true;
                }
            }
            return false;
        }



    }
}
