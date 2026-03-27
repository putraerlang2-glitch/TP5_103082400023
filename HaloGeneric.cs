using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jurnal_Pendahuluan_5
{
        class HaloGeneric
        {
            public void SapaUser<T>(T user)
            {
                Console.WriteLine("Halo user " + user);
            }
        }
    }

