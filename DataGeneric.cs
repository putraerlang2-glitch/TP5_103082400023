using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jurnal_Pendahuluan_5
{

         class DataGeneric<T>
        {
            private T data;

            public DataGeneric(T data)
            {
                this.data = data;
            }
            public void printData()
            {
                Console.WriteLine("Data: " + data);
            }
        }
    }

