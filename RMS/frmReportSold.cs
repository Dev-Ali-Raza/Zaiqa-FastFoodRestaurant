using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using System.Data.SqlClient;

namespace RMS
{
    public partial class frmReportSold : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBConnection dbcon = new DBConnection();
        SqlDataReader dr;
        frmsolditem fs;
        public frmReportSold(frmsolditem fi)
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
            fs = fi; 
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void frmReportSold_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
        }

        public void loadReport()
        {
            ReportDataSource rptdatasource;
            try
            {
                this.reportViewer1.LocalReport.ReportPath = Application.StartupPath + @"\Reports\Report2.rdlc";
                this.reportViewer1.LocalReport.DataSources.Clear();

                DataSet1 ds = new DataSet1();
                SqlDataAdapter da = new SqlDataAdapter();

                cn.Open();
                da.SelectCommand = new SqlCommand("select c.id,c.invoiceno,  c.pcode,p.pname,c.price,c.qty,c.total from tblsale as c inner join tblProduct as p on c.pcode = p.pcode where sdate between '" + fs.date1.Value + "' and '" + fs.date2.Value + "'", cn);
                da.Fill(ds.Tables["dtSoldReport"]);
                cn.Close();



                ReportParameter date1 = new ReportParameter("dateto", fs.date1.Value.ToShortDateString());
                ReportParameter date2 = new ReportParameter("datefrom", fs.date2.Value.ToShortDateString());
               
                rptdatasource = new ReportDataSource("DataSet1", ds.Tables["dtSoldReport"]);
                reportViewer1.LocalReport.DataSources.Add(rptdatasource);
                reportViewer1.LocalReport.SetParameters(date1);
                reportViewer1.LocalReport.SetParameters(date2);
                reportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout);
                reportViewer1.ZoomMode = ZoomMode.Percent;



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                cn.Close();
            }
        }
    }
}
