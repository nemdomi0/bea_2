using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bea_2
{
    interface ITippelo : IJatekos
    {
        void jatekndul(int alsoHatar, int felsoHatar);
        int KovetkezoTipp();
    
    }
}
