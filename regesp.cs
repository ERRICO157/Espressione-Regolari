using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace Tpist
{
    internal class regesp
    {
        /**
         * Metodo che restituisce se un astringa machta con una espressione regolar
         * @param string 
         */
        public string resul(string input, string regex)
        {
            string res;
            Match result = Regex.Match(input,  regex);
            if (result.Success)
            {
                res = "macht";
            }
            else
            {
                res = "mismacht";
            }
            return res;
        }
    }


   
}
