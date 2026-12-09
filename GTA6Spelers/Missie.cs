using System;
using System.Collections.Generic;
using System.Text;

namespace GTA6Spelers
{
    internal class Missie
    {
        int Beloning { get; set; }
        string Missienaam { get; set; }
        int Speeltijd { get; set; }

        string LangeOfKorteMisse()
        {
            if (speeltijd > 25)
            {
                return "Lang";
            }
            else
            {
                return "Kort";
            }
        }

        Missie(string missienaam, int speeltijd, int beloning)
        {
            missienaam = Missienaam;
            speeltijd = Speeltijd;
            beloning = Beloning;

        }


    }
}
