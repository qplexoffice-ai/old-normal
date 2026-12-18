using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Collections.Generic;
using System.Web.Script.Serialization;

namespace WindowsFormsApplication2
{
    class ClSCURRENCY
    {

        public double ConvertCurrency()
        {

           double inrRate =0;

            string url = "https://api.frankfurter.app/latest?from=USD&to=INR,SAR"; 

            
            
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
                double ONEUSD=0;
                double ONESAR=0;
                double ONECONVERT=0;
              inrRate = data.rates["INR"];


               
                
                //double sarr = data.rates["SAR"];
                
                
                //if (data.rates.ContainsKey("INR"))
                //{
                //    ONEINR =Convert.ToDouble( string.Format("1 USD = {0} INR", inrRate));
                    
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



        public double GETSAR()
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





                    inrRate = data.rates["SAR"];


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

        public double GETUSD()
        {
            double inrRate = 0;

            string url = "https://api.frankfurter.app/latest?from=USD&to=SAR"; 

           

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


                    if (data.rates.ContainsKey("INR"))
                    {
                        ONEINR = Convert.ToDouble(string.Format("1 USD = {0} INR", inrRate));

                        Console.WriteLine(string.Format("1 USD = {0} INR", inrRate)); // ✅ Supported in VS2008


                    }


                }
                catch (WebException ex)
                {
                    Console.WriteLine("Error fetching data: " + ex.Message);
                }
            }


            return inrRate;
        }



    }
        
            
            //from = "SAR"; to = "INR";
            //var uriString = string.Format("https://open.er-api.com/v6/latest/USD", from, to);
            //    //"https://open.er-api.com/v6/latest/USD";
            //    //string.Format("http://finance.yahoo.com/d/quotes.csv?s={0}{1}=X&f=l1", from, to);
            //string response = new WebClient().DownloadString(uriString);
            //return decimal.Parse(response, System.Globalization.CultureInfo.InvariantCulture);

            //double VAL = 0;
            //VAL =Convert.ToDouble( decimal.Parse(response, System.Globalization.CultureInfo.InvariantCulture));
        
      

   
}
