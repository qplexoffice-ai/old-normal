using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WindowsFormsApplication2
{
    class Clscommisionrateset
    {


        public long id;
        public long slno;
         public double fromamt = 0;
        public double Toamt = 0;
        public double Rate = 0;
        public double KSAamt = 0;
        public double Convertamt = 0;
        public double Profit = 0;
        public DateTime Date;
        DBTask _Dbtask = new DBTask();

        public void insertcommissionrateset()
        {
            object[,] ObjArg = new object[6, 2]
            {
            {"@id",id},
            {"@slno",slno},
            {"@Date",Date},
            {"@fromamt",fromamt},
            {"@Toamt",Toamt},  
            {"@Rate",Rate}
           
            
        };
            _Dbtask.ExecuteNonQuery_SP("insertcommissionrateset", ObjArg);
            return;
        }

        public double getcommission(double ksa)
        {
            double rate = 0;
            rate = _Dbtask.znlldoubletoobject(_Dbtask.ExecuteScalar("SELECT RATE  from Tblcommissionrateset WHERE " + ksa + "  BETWEEN fromamt AND toamt    and date=(select max(date) from  Tblcommissionrateset)      "));
            return rate;
        }
        public double getcommissionMaxamt(double ksa)
        {
            double maxamt = 0;
            maxamt = _Dbtask.znlldoubletoobject(_Dbtask.ExecuteScalar("SELECT Toamt  from Tblcommissionrateset WHERE " + ksa + "  BETWEEN fromamt AND toamt    and date=(select max(date) from  Tblcommissionrateset)      "));
            return maxamt;
        }

    }
}
