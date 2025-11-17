using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;

namespace Tpist
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Inserisci il macht");
            string input=Console.ReadLine();
            Console.WriteLine("inserisci l'espressione da anzallizare");
            string regepr =Console.ReadLine();

            regesp regesp = new regesp();
            string res = regesp.resul(input, regepr);
            Console.WriteLine("la stringa che hai inserito fa " + res);
            Console.ReadKey();
        }
    }
}
