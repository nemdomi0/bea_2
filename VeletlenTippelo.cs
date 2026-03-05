using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bea_2
{
    class VeletlenTippelo : GepiJatekos
    {
        public override int KovetkezoTipp()
        {
            Console.WriteLine("veletlentipp");
            Random rnd = new Random();
            return rnd.Next(alsoHatar, felsoHatar);
        }
    }
}
