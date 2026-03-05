using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bea_2
{

    class SzamKitalaloJatek
    {
        static int MAX_VERSENYZO = 5;
        ITippelo[] versenyzok = new ITippelo[MAX_VERSENYZO];
        int versenyzoN;

        int alsoHatar;
        int felsoHatar;
        int cel;

        public SzamKitalaloJatek(int alsoHatar, int felsoHatar)
        {
            this.alsoHatar = alsoHatar;
            this.felsoHatar = felsoHatar;
        }

        public void VersenyzoFelvetele(ITippelo tippelo)
        {
            versenyzok[versenyzoN] = tippelo;
            versenyzoN++;
        }

        public void VersenyIndul()
        {
            Random rnd = new Random();
            cel = rnd.Next(alsoHatar, felsoHatar);
            Console.WriteLine("a cel: "+cel);
            foreach (ITippelo item in versenyzok)
            {
                if (item != null)
                {
                    item.jatekndul(alsoHatar, felsoHatar);
                }
            }
        }
        bool MindenkiTippel()
        {
            bool vissza = false;
            bool[] nyertesek = new bool[versenyzoN];
            for (int i = 0; i < versenyzoN; i++)
            {
                if (versenyzok[i].KovetkezoTipp() == cel)
                {
                    nyertesek[i] = true;
                    vissza = true;
                }
                else
                {
                    nyertesek[i] = false;
                }
            }
            for (int i = 0; i < versenyzoN; i++)
            {
                if (nyertesek[i])
                {
                    versenyzok[i].Nyert();
                }
                else
                {
                    versenyzok[i].Veszitett();
                }
            }

            return vissza;



        }
        public void Jatek()
        {
            VersenyIndul();
            while (!MindenkiTippel()) { }

        }

    }
}
