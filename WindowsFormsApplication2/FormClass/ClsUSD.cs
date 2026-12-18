using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Collections.Generic;
using System.Web.Script.Serialization;

namespace WindowsFormsApplication2
{
    class ClsUSD
    {
        public double GETUSD()
        {
            double inrRate = 0;

            string url = "https://open.er-api.com/v6/latest/USD"; 




            using (WebClient client = new WebClient())
            {
                try
                {
                    string json = client.DownloadString(url);

                    // Deserialize JSON using JavaScriptSerializer
                    var serializer = new JavaScriptSerializer();
                    var data = serializer.Deserialize<ExchangeRates>(json);

                    // Extract INR exchange rate

                    double ONEINR = 0;
                    double ONEUSD = 0;
                    double ONESAR = 0;
                    double ONECONVERT = 0;





                    inrRate = data.rates["USD"];


                    //if (data.rates.ContainsKey("INR"))
                    //{
                    //    ONEINR = Convert.ToDouble(string.Format("1 USD = {0} INR", inrRate));

                    //    Console.WriteLine(string.Format("1 USD = {0} INR", inrRate)); // ✅ Supported in VS2008


                    //}


                }
                catch (WebException ex)
                {
                    Console.WriteLine("Error fetching data: " + ex.Message);
                }
            }


            return inrRate;
        }

    }
}
