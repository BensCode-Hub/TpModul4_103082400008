using System;
using System.Collections.Generic;
using System.Text;

namespace TpModul4_103082400008
{
    internal class doorMachine
    {
        internal string currentState;

        internal doorMachine()
        {
            currentState = "Terkunci";
            Console.WriteLine("Pintu terkunci");
        }

        internal void ChangeState(string trigger)
        {
           
            if (currentState == "Terkunci")
            {
                if (trigger == "BukaPintu")
                {
                    currentState = "Terbuka";
                    Console.WriteLine("Pintu tidak terkunci");
                }
                else if (trigger == "KunciPintu")
                {
                    currentState = "Terkunci";
                    Console.WriteLine("Pintu terkunci");
                }
            }
           
            else if (currentState == "Terbuka")
            {
                if (trigger == "KunciPintu")
                {
                    currentState = "Terkunci";
                    Console.WriteLine("Pintu terkunci");
                }
                else if (trigger == "BukaPintu")
                {
                    currentState = "Terbuka";
                    Console.WriteLine("Pintu tidak terkunci");
                }
            }
        }
    }
}

