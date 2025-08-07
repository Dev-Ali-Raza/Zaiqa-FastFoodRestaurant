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
using System.IO;
using System.Drawing.Printing;
using System.Drawing.Imaging;

namespace RMS
{
    public partial class frmReport : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBConnection dbcon = new DBConnection();
        SqlDataReader dr;
        public static int a;
        private static List<Stream> m_streams;
        private static int m_currentPageIndex = 0;
        string[] name;
        int[] qty;

        frmPOS fpos;
        
        public frmReport(frmPOS frpos)
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
            fpos = frpos;
        }

        private void frmReport_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
            var t = Task.Delay(500); //1 second/1000 ms
            t.Wait();
            btnprint.Focus();
        }

        public void loadReport1(double pcash, string pchange)
        {
            try
            {
             DataSet1 ds = new DataSet1();
             SqlDataAdapter da = new SqlDataAdapter();
              this.reportViewer1.LocalReport.DataSources.Clear();
              this.reportViewer1.LocalReport.ReportPath = Application.StartupPath + @"\Reports\Report1.rdlc";

              cn.Open();
              da.SelectCommand = new SqlCommand("select c.id,c.pcode,p.pname,c.price,c.qty,c.total,c.sdate from tblsale as c inner join tblProduct as p on c.pcode = p.pcode where invoiceno like '" + fpos.txtInvoiceNo.Text + "'", cn);
              da.Fill(ds.Tables["dtSold"]);
              cn.Close();

              ReportParameter InvoiceNo = new ReportParameter("InvoiceNo", "INVOICE NO : " + fpos.txtInvoiceNo.Text);
              ReportParameter ptotal = new ReportParameter("ptotal", fpos.txttotal.Text);
              ReportParameter pCash = new ReportParameter("pcash", pcash.ToString("#,##0.00"));
              ReportParameter pChange = new ReportParameter("pchange", pchange);
              this.reportViewer1.LocalReport.SetParameters(InvoiceNo);
              this.reportViewer1.LocalReport.SetParameters(ptotal);
              this.reportViewer1.LocalReport.SetParameters(pCash);
              this.reportViewer1.LocalReport.SetParameters(pChange);


              ReportDataSource rds = new ReportDataSource("DataSet1", ds.Tables["dtSold"]);
              reportViewer1.LocalReport.DataSources.Add(rds);
              reportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.Normal);
               


                /**
              LocalReport report = new LocalReport();
                string path = Application.StartupPath + @"\Reports\Report1.rdlc";
                report.ReportPath = path;
                report.DataSources.Add(new ReportDataSource("DataSet1", ds.Tables["dtSold"]));
                ReportParameter InvoiceNo = new ReportParameter("InvoiceNo", "INVOICE NO : " + fpos.txtInvoiceNo.Text);
                ReportParameter ptotal = new ReportParameter("ptotal", fpos.txttotal.Text);
                ReportParameter pCash = new ReportParameter("pcash", pcash.ToString("#,##0.00"));
                ReportParameter pChange = new ReportParameter("pchange", pchange);
                report.SetParameters(InvoiceNo);
                report.SetParameters(ptotal);
                report.SetParameters(pCash);
                report.SetParameters(pChange);
               // report.font = new System.Drawing.Font("Arial Rounded MT Bold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));


                PrintToPrinter(report);
                
                //  reportViewer1.LocalReport.SubreportProcessing += new SubreportProcessingEventHandler(Token);
    **/



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException.Message);
                cn.Close();
            }
        }

        public void loadReport3()
        {
            try
            {
                DataSet1 ds = new DataSet1();
                SqlDataAdapter da = new SqlDataAdapter();

                RMSDataSet ds2 = new RMSDataSet();
                SqlDataAdapter da2 = new SqlDataAdapter();
                this.reportViewer1.LocalReport.DataSources.Clear();
                this.reportViewer1.LocalReport.ReportPath = Application.StartupPath + @"\Reports\Report4.rdlc";

                cn.Open();
                da.SelectCommand = new SqlCommand("select c.id,c.pcode,p.pname,c.price,c.qty,c.total,c.sdate from tblsale as c inner join tblProduct as p on c.pcode = p.pcode where invoiceno like '" + fpos.txtInvoiceNo.Text + "'", cn);
                da.Fill(ds.Tables["dtSold"]);
                cn.Close();


                cn.Open();
                da2.SelectCommand = new SqlCommand("select * from tblCustomer where mobile like '" + fpos.metroTextBox1.Text + "'", cn);
                da2.Fill(ds2.Tables["tblCustomer"]);
                cn.Close();

                ReportParameter InvoiceNo = new ReportParameter("InvoiceNo", "INVOICE NO : " + fpos.txtInvoiceNo.Text);
                ReportParameter ptotal = new ReportParameter("ptotal", fpos.txttotal.Text);
                this.reportViewer1.LocalReport.SetParameters(InvoiceNo);
                this.reportViewer1.LocalReport.SetParameters(ptotal);



                ReportDataSource rds = new ReportDataSource("DataSet1", ds.Tables["dtSold"]);
                reportViewer1.LocalReport.DataSources.Add(rds);

                ReportDataSource rds1 = new ReportDataSource("RMSDataSet", ds2.Tables["tblCustomer"]);
                reportViewer1.LocalReport.DataSources.Add(rds1);
                reportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.Normal);




            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException.Message);
                cn.Close();
            }
        }

        public void loadReportpre(string pcash, string pchange , string total)
        {
            try
            {
                DataSet1 ds = new DataSet1();
                SqlDataAdapter da = new SqlDataAdapter();
                this.reportViewer1.LocalReport.DataSources.Clear();
                this.reportViewer1.LocalReport.ReportPath = Application.StartupPath + @"\Reports\Report1.rdlc";
                int invoice = (int.Parse(fpos.txtInvoiceNo.Text) - 1);
                cn.Open();
                da.SelectCommand = new SqlCommand("select c.id,c.pcode,p.pname,c.price,c.qty,c.total,c.sdate from tblsale as c inner join tblProduct as p on c.pcode = p.pcode where invoiceno like '" + invoice + "'", cn);
                da.Fill(ds.Tables["dtSold"]);
                cn.Close();

                ReportParameter InvoiceNo = new ReportParameter("InvoiceNo", "INVOICE NO : " + invoice);
                ReportParameter ptotal = new ReportParameter("ptotal", total);
                ReportParameter pCash = new ReportParameter("pcash", pcash);
                ReportParameter pChange = new ReportParameter("pchange", pchange);
                this.reportViewer1.LocalReport.SetParameters(InvoiceNo);
                this.reportViewer1.LocalReport.SetParameters(ptotal);
                this.reportViewer1.LocalReport.SetParameters(pCash);
                this.reportViewer1.LocalReport.SetParameters(pChange);


                ReportDataSource rds = new ReportDataSource("DataSet1", ds.Tables["dtSold"]);
                reportViewer1.LocalReport.DataSources.Add(rds);
                reportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.Normal);



                /**
              LocalReport report = new LocalReport();
                string path = Application.StartupPath + @"\Reports\Report1.rdlc";
                report.ReportPath = path;
                report.DataSources.Add(new ReportDataSource("DataSet1", ds.Tables["dtSold"]));
                ReportParameter InvoiceNo = new ReportParameter("InvoiceNo", "INVOICE NO : " + fpos.txtInvoiceNo.Text);
                ReportParameter ptotal = new ReportParameter("ptotal", fpos.txttotal.Text);
                ReportParameter pCash = new ReportParameter("pcash", pcash.ToString("#,##0.00"));
                ReportParameter pChange = new ReportParameter("pchange", pchange);
                report.SetParameters(InvoiceNo);
                report.SetParameters(ptotal);
                report.SetParameters(pCash);
                report.SetParameters(pChange);
               // report.font = new System.Drawing.Font("Arial Rounded MT Bold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));


                PrintToPrinter(report);
                
                //  reportViewer1.LocalReport.SubreportProcessing += new SubreportProcessingEventHandler(Token);
    **/



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException.Message);
                cn.Close();
            }
        }


        public void loadReport2()
        {
            
            int i = 0;
            cn.Open();
            cm = new SqlCommand("SELECT p.pname, c.qty from tblsale as c inner join tblProduct as p on c.pcode = p.pcode where invoiceno like '" + fpos.txtInvoiceNo.Text + "' and c.catergory = 'fastfood' ", cn);
            SqlDataAdapter sdr = new SqlDataAdapter(cm);
            DataTable dt = new DataTable();
            sdr.Fill(dt);
            name = new string[dt.Rows.Count];
            qty = new int[dt.Rows.Count];
            if (i < dt.Rows.Count)
            {
                while (i < dt.Rows.Count)
                {

                    name[i] = dt.Rows[i]["pname"].ToString();
                    qty[i] = int.Parse(dt.Rows[i]["qty"].ToString());
                    i++;

                }
            }
            else
            {
                cn.Close();
                return;
            }
            cn.Close();
            Print();
        }

        public void loadReportbbq()
        {

            int i = 0;
            cn.Open();
            cm = new SqlCommand("SELECT p.pname, c.qty from tblsale as c inner join tblProduct as p on c.pcode = p.pcode where invoiceno like '" + fpos.txtInvoiceNo.Text + "' and c.catergory = 'Bbq' ", cn);
            SqlDataAdapter sdr = new SqlDataAdapter(cm);
            DataTable dt = new DataTable();
            sdr.Fill(dt);
            name = new string[dt.Rows.Count];
            qty = new int[dt.Rows.Count];
            if (i < dt.Rows.Count)
            {
                while (i < dt.Rows.Count)
                {

                    name[i] = dt.Rows[i]["pname"].ToString();
                    qty[i] = int.Parse(dt.Rows[i]["qty"].ToString());
                    i++;

                }
            }
            else
            {
                cn.Close();
                return;
            }
            cn.Close();
            Print();
        }

        public void loadReportroll()
        {

            int i = 0;
            cn.Open();
            cm = new SqlCommand("SELECT p.pname, c.qty from tblsale as c inner join tblProduct as p on c.pcode = p.pcode where invoiceno like '" + fpos.txtInvoiceNo.Text + "' and c.catergory = 'roll' ", cn);
            SqlDataAdapter sdr = new SqlDataAdapter(cm);
            DataTable dt = new DataTable();
            sdr.Fill(dt);
            name = new string[dt.Rows.Count];
            qty = new int[dt.Rows.Count];
            if (i < dt.Rows.Count)
            {
                while (i < dt.Rows.Count)
                {

                    name[i] = dt.Rows[i]["pname"].ToString();
                    qty[i] = int.Parse(dt.Rows[i]["qty"].ToString());
                    i++;

                }
            }
            else
            {
                cn.Close();
                return;
            }
            cn.Close();
            Print();
        }

        public void loadReportcold()
        {

            int i = 0;
            cn.Open();
            cm = new SqlCommand("SELECT p.pname, c.qty from tblsale as c inner join tblProduct as p on c.pcode = p.pcode where invoiceno like '" + fpos.txtInvoiceNo.Text + "' and c.catergory = 'colddrink' ", cn);
            SqlDataAdapter sdr = new SqlDataAdapter(cm);
            DataTable dt = new DataTable();
            sdr.Fill(dt);
            name = new string[dt.Rows.Count];
            qty = new int[dt.Rows.Count];
            if (i < dt.Rows.Count)
            {
                while (i < dt.Rows.Count)
                {

                    name[i] = dt.Rows[i]["pname"].ToString();
                    qty[i] = int.Parse(dt.Rows[i]["qty"].ToString());
                    i++;

                }
            }
            else
            {
                cn.Close();
                return;
            }
            cn.Close();
            Print();
        }

        public void loadReportmix()
        {

            int i = 0;
            cn.Open();
            cm = new SqlCommand("SELECT p.pname, c.qty from tblsale as c inner join tblProduct as p on c.pcode = p.pcode where invoiceno like '" + fpos.txtInvoiceNo.Text + "' and c.catergory = 'mix' ", cn);
            SqlDataAdapter sdr = new SqlDataAdapter(cm);
            DataTable dt = new DataTable();
            sdr.Fill(dt);
            name = new string[dt.Rows.Count];
            qty = new int[dt.Rows.Count];
            if (i < dt.Rows.Count)
            {
                while (i < dt.Rows.Count)
                {

                    name[i] = dt.Rows[i]["pname"].ToString();
                    qty[i] = int.Parse(dt.Rows[i]["qty"].ToString());
                    i++;

                }
            }
            else
            {
                cn.Close();
                return;
            }
            cn.Close();
            Print();
        }

        public void Print()
        {
            var doc = new PrintDocument();
            var paperSize = new PaperSize("Custom", 520, 820);
            doc.DefaultPageSettings.PaperSize = paperSize;
            //doc.DefaultPageSettings.PaperSize.Kind = PaperKind.Custom;
            //doc.DefaultPageSettings.PaperSize.Height = 820;
            //doc.DefaultPageSettings.PaperSize.Width = 520;
            doc.PrintPage += new PrintPageEventHandler(ProvideContent);
            //var pd = new PrintDialog();
            //pd.ShowDialog();
            doc.Print();
        }
        
        public void ProvideContent(object sender, PrintPageEventArgs e)
        {
          
            var sb = new StringBuilder();
            const int FIRST_COL_PAD = 5;
            const int SECOND_COL_PAD = 20;
            sb.Append(("QUANTITY").PadLeft(FIRST_COL_PAD));
            sb.AppendLine(("NAME").PadLeft(SECOND_COL_PAD-8));
            sb.AppendLine("-".PadRight(60, '-'));
            for (int i = 0; i < name.Length; i++)
            {
                sb.Append(qty[i].ToString().PadLeft(FIRST_COL_PAD-2));
                sb.AppendLine(name[i].PadLeft(SECOND_COL_PAD));
               
            }
            sb.AppendLine("-".PadRight(60, '-'));
            var printText = new PrintText(sb.ToString(), new Font(System.Drawing.FontFamily.GenericMonospace, 9, System.Drawing.FontStyle.Bold));
            Graphics graphics = e.Graphics;
            int startX = 0;
            int startY = 0;
            int Offset = 20;

            graphics.DrawString(printText.Text, new Font(System.Drawing.FontFamily.GenericMonospace, 10, System.Drawing.FontStyle.Bold),
                                new SolidBrush(System.Drawing.Color.Black), startX, startY + Offset);
            Offset = Offset + 20;
        }
  
        

        private void reportViewer1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
              
                    reportViewer1.PrintDialog();
            }
        }

        private void frmReport_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {

                reportViewer1.PrintDialog();
                this.Dispose();
               
                
            }
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {
            
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void frmReport_MouseClick(object sender, MouseEventArgs e)
        {
            
            if(reportViewer1.PrintDialog() == DialogResult.Yes)
            {
                this.Dispose();
               
            }
        }

        private void reportViewer1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (reportViewer1.PrintDialog() == DialogResult.Yes)
            {
                this.Dispose();

            }
            }

        private void reportViewer1_Enter(object sender, EventArgs e)
        {
            
        }

        private void btnprint_Click(object sender, EventArgs e)
        {
            try
            { 
            this.reportViewer1.PrintDialog();
                if (reportViewer1.PrintDialog() == DialogResult.Yes)
                {
                    this.Dispose();
                }
            }
            catch(Exception ex)
            {

            }
        }
    }
}
