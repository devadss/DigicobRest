using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DigiCobREST
{
    public class ComManagerClass
    {
        public static string getRandomNo()
        {
            Random rnd = new Random();
            int num = rnd.Next(111111, 999999);
            return num.ToString();
        }
    }
}