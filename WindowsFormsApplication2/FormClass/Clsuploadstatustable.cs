using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;


namespace WindowsFormsApplication2
{
    internal class Clsuploadstatustable
    {
        public DateTime date;
        public string userr = "";
        public string PC = "";
        public string vno = "";
        public string vtype = "";
        public string Forms = "";
        public string messages = "";
        public string status = "";

        public string Datas = "";

        DataSet Ds = new DataSet();
        DBTask _Dbtask = new DBTask();

        public void insertUploadstatustable()
        {
            object[,] ObjArg = new object[9, 2]
            {
            {"@date",date},
            {"@userr",userr},
            {"@PC",PC},
            {"@vno",vno},
            {"@vtype",vtype},
            {"@Forms",Forms},
            {"@messages",messages},
            {"@Datas",Datas},
            {"@status",status}
            
        };
            _Dbtask.ExecuteNonQuery_SP("insertUploadstatustable", ObjArg);
            return;
        }


    }
}
