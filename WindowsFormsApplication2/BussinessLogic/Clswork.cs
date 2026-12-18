using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data;

namespace WindowsFormsApplication2
{
    class Clswork
    {

        public long wid;
        public string work = "";


        public void Insertwork()
        {
            object[,] objArg = new object[2, 2]
              {
                {"@Wid",wid},
                {"@Work",work}
              };
            CommonClass._Dbtask.ExecuteNonQuery_SP("Insertwork", objArg);
            return;
        }

        public void Fillwork(ComboBox Cmb)
        {

            try
            {
                Generalfunction.fillDatainCombowithQuery(Cmb, "Wid", "Work", "Tblwork", "SELECT Work,Wid FROM Tblwork  order by Work asc");
                Cmb.SelectedValue = 0;
            }
            catch
            {
            }
        }

    }
}
