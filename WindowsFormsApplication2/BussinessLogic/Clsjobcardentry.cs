using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
namespace WindowsFormsApplication2
{
    class Clsjobcardentry
    {

        public long Jid;
        public string name= "";
        public string Work= "";
        public string iqama= "";
        public string note= "";
        public string country= "";
        public string mobile= "";
        public string Whatsapp= "";
        public string email= "";
        public string countryname = "";
        DBTask _Dbtask = new DBTask();


        public void Inserjobcarddtails()
        {
            object[,] objArg = new object[10, 2]
              {
                {"@Jid",Jid},
                {"@name",name},
                {"@Work",Work},
                {"@iqama",iqama},
                {"@note",note},
                {"@country",country},
                {"@countryname",countryname},
                {"@mobile",mobile},
                {"@Whatsapp",Whatsapp},
                {"@email",email}

              

              };
            CommonClass._Dbtask.ExecuteNonQuery_SP("Inserjobcarddtails", objArg);
            return;
        }


        public string Getfeild(string Field,string where)
        {
            string Sql = "Select " + Field + " From Tbljobcarddetails Where JId = '" + where + "'";
            return _Dbtask.ExecuteScalar(Sql);
        }


       








    }
}
