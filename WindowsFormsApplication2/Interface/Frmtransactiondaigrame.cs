using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Collections;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Windows.Forms.DataVisualization.Charting;
using System.Windows.Forms;

namespace WindowsFormsApplication2
{
    public partial class Frmtransactiondaigrame : Form
    {
        public Frmtransactiondaigrame()
        {
            InitializeComponent();
        }
        private Chart pieChart;
        DBTask _dbtask = new DBTask();
        public string tod = "";
        public string todend = "";
        public double cashamt = 0;double bank = 0;double credit = 0;
        public void chart()
        {
            
           //string tod = DateTime.Now.ToString("MM/dd/yyyy 00:00:00");
           // string todend = DateTime.Now.ToString("MM/dd/yyyy 23:59:59");


            string Wheredate = "";
            Wheredate = "issuedate between  '" + tod + "'  and  '" + todend + "' ";
         
            cashamt = CommonClass._Businessissue.totcashamtbysaleee("AND  " + Wheredate);
         
            bank = CommonClass._Businessissue.totcrdamtbysale("AND  " + Wheredate);

            //cashamt = CommonClass._Businessissue.getsaleamtbymapyment("0", tod, todend);
            credit = CommonClass._Businessissue.getsaleamtbymapyment("1", tod, todend);
            //bank = CommonClass._Businessissue.getsaleamtbymapyment("2", tod, todend);



            this.Text = "Today Sales";
            this.Width = 485;
            this.Height = 397;

            Chart chart = new Chart();
            chart.Dock = DockStyle.Left;
            this.Controls.Add(chart);

            ChartArea chartArea = new ChartArea();
            chart.ChartAreas.Add(chartArea);

            Series series = new Series
            {
                ChartType = SeriesChartType.Pie,
                IsValueShownAsLabel = true
            };

            // ✅ Category 1
            DataPoint dp1 = new DataPoint();
            dp1.YValues = new double[] { cashamt };
            dp1.LegendText = "Cash";
            dp1.Label = "#PERCENT";
            dp1.Color = Color.PaleGreen;
          
            series.Points.Add(dp1);

            // ✅ Category 2
            DataPoint dp2 = new DataPoint();
            dp2.YValues = new double[] { credit };
            dp2.LegendText = "Credit";
            dp2.Label = "#PERCENT";
            dp2.Color = Color.LightSalmon;
            series.Points.Add(dp2);

            // ✅ Category 3
            DataPoint dp3 = new DataPoint();
            dp3.YValues = new double[] { bank };
            dp3.LegendText = "Bank";
            dp3.Label = "#PERCENT";
            dp3.Color = Color.DeepSkyBlue;
            series.Points.Add(dp3);

            chart.Series.Add(series);




            //lblamt.Text = "Cash:" + _dbtask.SetintoDecimalpoint(cashamt) + "   , " + "Credit:" + _dbtask.SetintoDecimalpoint(credit) + "   , " + "Bank:" + _dbtask.SetintoDecimalpoint(bank);
            
            
            lbl1.Text = "Cash:" + _dbtask.SetintoDecimalpoint(cashamt);
            lbl2.Text = "Credit:" + _dbtask.SetintoDecimalpoint(credit);
            lbl3.Text = "Bank:" + _dbtask.SetintoDecimalpoint(bank);








        }


        private void Frmtransactiondaigrame_Load(object sender, EventArgs e)
        {
            chart();



        }
    }
}
