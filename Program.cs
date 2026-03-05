using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bea_2
{
    class Program
    {
        static void Main(string[] args)
        {
            Teszt1();
        }
        public static void Teszt1()
        {
            BejaroTippelo b1 = new BejaroTippelo();
           // VeletlenTippelo v1 = new VeletlenTippelo();
            SzamKitalaloJatek sim = new SzamKitalaloJatek(0,5);
            sim.VersenyzoFelvetele(b1);
           // sim.VersenyzoFelvetele(v1);

            sim.Jatek();


        }


    }
}
