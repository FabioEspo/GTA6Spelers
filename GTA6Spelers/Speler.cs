using System;
using System.Collections.Generic;
using System.Text;

namespace GTA6Spelers
{
    internal class Speler
    {
        // properties invullen
        string Achternaam { get; set; }
        string Gamertag { get; set; }
        int iD { get; set; }

        string VolledigeNaam { get; }
        string Voornaam { get; set; }

        List<Missie> missies;

        int AantalKorteMissies()
        {
            int AantalKort = 0;
            return AantalKort;
        }

        int AantalLangeMissies()
        {
            int AantalLang = 0;
            return AantalLang;
        }

        string ToString()
        {
            string Gamertag ="";
            return Gamertag;

        }

        int TotaleBeloning()
        {
            int SomBeloningen = 0;
            return SomBeloningen;
        }
        
        void VerwijderMissie(Missie missie)
        {

        }

        void VoegMissieToe(Missie missie)
        {

        }


    }
}
