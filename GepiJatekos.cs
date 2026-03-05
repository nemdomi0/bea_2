using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bea_2
{
    abstract class GepiJatekos : ITippelo
    {

        protected int alsoHatar;
        protected int felsoHatar;
        protected int nyertDB;
        protected int veszitettDB;


        public void jatekndul(int alsoHatar, int felsoHatar)
        {
            this.alsoHatar = alsoHatar;
            this.felsoHatar = felsoHatar;
        }

        abstract public int KovetkezoTipp();


        public void Nyert()
        {
            ;
            nyertDB++;
            if (this is VeletlenTippelo)
            {
                Console.Write("veletlentippelo ");
            }
            else
            {
                Console.Write("bejaro ");
            }
            Console.WriteLine("curent wins: " + nyertDB);
        }

        public void Veszitett()
        {
            veszitettDB++;
            if (this is VeletlenTippelo)
            {
                Console.Write("veletlentippelo ");
            }
            else
            {
                Console.Write("bejaro ");
            }

            Console.WriteLine("curent losses: " + veszitettDB);
        }
    }
}
