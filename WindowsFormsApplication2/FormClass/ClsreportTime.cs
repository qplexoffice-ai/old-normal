using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WindowsFormsApplication2
{
    class ClsreportTime
    {
        public DateTime Dtfrom;
        public DateTime Dtto;


        DBTask _Dbtask = new DBTask();
        public void InsertReportTime()
        {
            object[,] ObjArg = new object[2, 2]
            {
            {"@FrTime",Dtfrom},
            {"@FrTo",Dtto}
        };
            _Dbtask.ExecuteNonQuery_SP("InsertReportTime", ObjArg);
            return;
        }

        public void DefaultInsert()
        {
            Dtfrom = DateTime.Now.AddDays(-1);
            Dtto = DateTime.Now.AddDays(1);

            //String HH = Dtfrom.ToString("MM/dd/yyyy hh:mm tt");
            //CommonClass._reportTime.Dtfrom = Convert.ToDateTime(HH);

            //String MM = Dtto.ToString("MM/dd/yyyy hh:mm tt");
            //CommonClass._reportTime.Dtto = Convert.ToDateTime(MM);
            //CommonClass._reportTime.InsertReportTime();



            InsertReportTime();
        }
    }
}
