using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;

namespace DigiCobREST
{
    public class Recharge
    {
        public int CheckWalletBalance(int amount)
        {
            var requestt = (HttpWebRequest)WebRequest.Create("http://2.ponnusonline.com/webApi/getBalance.php?uid=616e76696e&pin=8ca06014476a17d500265f1bcef22e39");
            var response = (HttpWebResponse)requestt.GetResponse();
            var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();
            if (int.Parse(responseString) < amount)
                return 1;
            else
                return 0;
        }
    }
}