using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WindowsFormsApplication2
{
    class ClsOdercollection
    {

       public long vno;
       public DateTime Date;
       
        public double KSAamt = 0;
          public double Convertamt = 0;
          public double Profit = 0;
          public string SARrate = "";

          DBTask _Dbtask = new DBTask();

          public void Insertodercollection()
        {
            object[,] ObjArg = new object[6, 2]
            {
            {"@vno",vno},
            {"@Date",Date},
            {"@KSAamt",KSAamt},  
            {"@Convertamt",Convertamt},
            {"@Profit",Profit},
            {"@SARrate",SARrate}
            
        };
            _Dbtask.ExecuteNonQuery_SP("Insertodercollection", ObjArg);
            return;
        }



    }
}
