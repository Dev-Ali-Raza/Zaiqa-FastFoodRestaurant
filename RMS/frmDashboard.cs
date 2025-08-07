using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Windows.Forms.DataVisualization.Charting;

namespace RMS
{
    public partial class frmDashboard : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBConnection dbcon = new DBConnection();
        SqlDataReader dr;
        public frmDashboard()
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
            loadchart();
        }

        public void loadchart()
        {
            cn.Open();
            SqlDataAdapter da = new SqlDataAdapter("select CAST(sdate AS DATE) sdate, isnull(sum(total),0.0) as total from tblsale group by CAST(sdate AS DATE)", cn);
            DataSet ds = new DataSet();

            da.Fill(ds, "Sales");
            chart1.DataSource = ds.Tables["Sales"];
            Series s1 = chart1.Series["Series1"];
            

            s1.Name = "SALES";
            var chart = chart1;
           
           
            
            chart1.Series[s1.Name].XValueType = ChartValueType.DateTime;
            DateTime minDate = DateTime.Now;
            minDate = minDate.AddDays(-10);

            DateTime maxDate = DateTime.Now;
            maxDate = maxDate.AddDays(+1);
            chart1.ChartAreas[0].AxisX.Minimum = minDate.ToOADate();
            chart1.ChartAreas[0].AxisX.Maximum = maxDate.ToOADate();

            chart1.Series[s1.Name].XValueMember = "sdate";
            chart1.Series[s1.Name].YValueMembers = "TOTAL";
            chart1.Series[0].IsValueShownAsLabel = true;
          

            cn.Close();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            
        }

        private void frmDashboard_Load(object sender, EventArgs e)
        {
            
        }
    }
}
