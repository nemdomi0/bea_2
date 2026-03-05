using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bea_2
{
    class BejaroTippelo : GepiJatekos, ITippelo
    {
        int aktualis;

        public void jatekndul(int aktualis,int felsohatar)
        {
            base.jatekndul(aktualis, felsoHatar);
            this.aktualis = aktualis-2;
        }

        public override int KovetkezoTipp()
        {
            return aktualis++;
        }
    }
}
