using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WindowsFormsApplication2
{
    class Clscollectiondetails
    {
        public long slno;
    public   string vno="";
      public DateTime  Date;
       public   string  Client="";
     public   string  FAX="";
      public double  SKSAamt=0;
     public double   SConvertamt=0;
     public double SProfit = 0;
      public   string   Homeid="";
      public double SINRamt = 0;
      public double SINRvalue = 0;
      DBTask _Dbtask = new DBTask();


      public void Insertcollectiondetails()
        {
            object[,] ObjArg = new object[11, 2]
            {               
                            {"@slno",slno},
                            {"@vno",vno},
                            {"@Date",Date},
                            {"@Client",Client},
                            {"@FAX",FAX},
                            {"@SKSAamt",SKSAamt},
                            {"@SConvertamt",SConvertamt},
                            {"@SProfit",SProfit},
                            {"@SINRvalue",SINRvalue},
                            {"@SINRamt",SINRamt},
                            {"@Homeid",Homeid}

                             };
            _Dbtask.ExecuteNonQuery_SP("Insertcollectiondetails", ObjArg);
            return;
        }




    }
}
