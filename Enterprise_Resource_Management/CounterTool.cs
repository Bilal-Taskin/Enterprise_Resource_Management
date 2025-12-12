using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enterprise_Resource_Management
{
   public static class CounterTool
    {

        private static int _counter = 0;
         public static int GetNext()
        {
            _counter++;
            return _counter;
        }
    }
}
