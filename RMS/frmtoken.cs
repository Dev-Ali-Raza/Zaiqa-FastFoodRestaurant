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
using Microsoft.Reporting.WinForms;
using System.IO;
using System.Drawing.Printing;
using System.Drawing.Imaging;

namespace RMS
{
    public partial class frmtoken : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBConnection dbcon = new DBConnection();
        SqlDataReader dr;

        private static List<Stream> m_streams;
        private static int m_currentPageIndex = 0;
        frmPOS fpos;
        public frmtoken(frmPOS frpos)
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
            fpos = frpos;
        }

        private void frmtoken_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
           
        }

        public void loadReportt1()
        {
            ReportDataSource rptdatasource;
            try
            {


                DataSet1 ds = new DataSet1();
                SqlDataAdapter da = new SqlDataAdapter();

                cn.Open();
                da.SelectCommand = new SqlCommand("select top 1 p.pname,c.qty from tblsale as c inner join tblProduct as p on c.pcode = p.pcode where invoiceno like '" + fpos.txtInvoiceNo.Text + "' ORDER BY pname", cn);
                da.Fill(ds.Tables["dtSold"]);
                cn.Close();
                this.reportViewer1.LocalReport.DataSources.Clear();
                this.reportViewer1.LocalReport.ReportPath = Application.StartupPath + @"\Reports\Report3.rdlc";
                ReportDataSource rds = new ReportDataSource("DataSet1", ds.Tables["dtSold"]);
                reportViewer1.LocalReport.DataSources.Add(rds);
                reportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.Normal);
               




            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException.Message);
                cn.Close();
            }
        }
      
        public void loadReportt2()
        {
            ReportDataSource rptdatasource;
            try
            {

                DataSet1 ds = new DataSet1();
                SqlDataAdapter da = new SqlDataAdapter();

                cn.Open();
                da.SelectCommand = new SqlCommand("SELECT * FROM ( SELECT ROW_NUMBER() OVER(ORDER BY pname) AS RowNum, p.pname, c.qty from tblsale as c inner join tblProduct as p on c.pcode = p.pcode where invoiceno like '" + fpos.txtInvoiceNo.Text + "') sub WHERE RowNum = 2 ", cn);
                da.Fill(ds.Tables["dtSold"]);
                cn.Close();
                if (ds.Tables["dtSold"].Rows.Count >= 1)
                {

                    LocalReport localReport = new LocalReport();
                    localReport.ReportPath = Application.StartupPath + @"\Reports\Report3.rdlc";
                    localReport.DataSources.Add(new ReportDataSource("DataSet1", ds.Tables["dtSold"]));
                    PrintToPrinter(localReport);
                }
               

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                cn.Close();
            }
        }

        public void loadReportt3()
        {
            ReportDataSource rptdatasource;
            try
            {
                
                DataSet1 ds = new DataSet1();
                SqlDataAdapter da = new SqlDataAdapter();

                cn.Open();
                da.SelectCommand = new SqlCommand("SELECT * FROM ( SELECT ROW_NUMBER() OVER(ORDER BY pname) AS RowNum, p.pname, c.qty from tblsale as c inner join tblProduct as p on c.pcode = p.pcode where invoiceno like '" + fpos.txtInvoiceNo.Text + "') sub WHERE RowNum = 3 ", cn);
                da.Fill(ds.Tables["dtSold"]);
                cn.Close();
                if (ds.Tables["dtSold"].Rows.Count >= 1)
                {
                    LocalReport localReport = new LocalReport();
                    localReport.ReportPath = Application.StartupPath + @"\Reports\Report3.rdlc";
                    localReport.DataSources.Add(new ReportDataSource("DataSet1", ds.Tables["dtSold"]));
                    PrintToPrinter(localReport);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                cn.Close();
            }
        }

        public void loadReportt4()
        {
            ReportDataSource rptdatasource;
            try
            {

                DataSet1 ds = new DataSet1();
                SqlDataAdapter da = new SqlDataAdapter();

                cn.Open();
                da.SelectCommand = new SqlCommand("SELECT * FROM ( SELECT ROW_NUMBER() OVER(ORDER BY pname) AS RowNum, p.pname, c.qty from tblsale as c inner join tblProduct as p on c.pcode = p.pcode where invoiceno like '" + fpos.txtInvoiceNo.Text + "') sub WHERE RowNum = 4 ", cn);
                da.Fill(ds.Tables["dtSold"]);
                cn.Close();
                if (ds.Tables["dtSold"].Rows.Count >= 1)
                {
                    LocalReport localReport = new LocalReport();
                    localReport.ReportPath = Application.StartupPath + @"\Reports\Report3.rdlc";
                    localReport.DataSources.Add(new ReportDataSource("DataSet1", ds.Tables["dtSold"]));
                    PrintToPrinter(localReport);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                cn.Close();
            }
        }

        public void loadReportt5()
        {
            ReportDataSource rptdatasource;
            try
            {

                DataSet1 ds = new DataSet1();
                SqlDataAdapter da = new SqlDataAdapter();

                cn.Open();
                da.SelectCommand = new SqlCommand("SELECT * FROM ( SELECT ROW_NUMBER() OVER(ORDER BY pname) AS RowNum, p.pname, c.qty from tblsale as c inner join tblProduct as p on c.pcode = p.pcode where invoiceno like '" + fpos.txtInvoiceNo.Text + "') sub WHERE RowNum = 5 ", cn);
                da.Fill(ds.Tables["dtSold"]);
                cn.Close();
                if (ds.Tables["dtSold"].Rows.Count >= 1)
                {
                    LocalReport localReport = new LocalReport();
                    localReport.ReportPath = Application.StartupPath + @"\Reports\Report3.rdlc";
                    localReport.DataSources.Add(new ReportDataSource("DataSet1", ds.Tables["dtSold"]));
                    PrintToPrinter(localReport);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                cn.Close();
            }
        }

        public void loadReportt6()
        {
            ReportDataSource rptdatasource;
            try
            {

                DataSet1 ds = new DataSet1();
                SqlDataAdapter da = new SqlDataAdapter();

                cn.Open();
                da.SelectCommand = new SqlCommand("SELECT * FROM ( SELECT ROW_NUMBER() OVER(ORDER BY pname) AS RowNum, p.pname, c.qty from tblsale as c inner join tblProduct as p on c.pcode = p.pcode where invoiceno like '" + fpos.txtInvoiceNo.Text + "') sub WHERE RowNum = 6 ", cn);
                da.Fill(ds.Tables["dtSold"]);
                cn.Close();
                if (ds.Tables["dtSold"].Rows.Count >= 1)
                {
                    LocalReport localReport = new LocalReport();
                    localReport.ReportPath = Application.StartupPath + @"\Reports\Report3.rdlc";
                    localReport.DataSources.Add(new ReportDataSource("DataSet1", ds.Tables["dtSold"]));
                    PrintToPrinter(localReport);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                cn.Close();
            }
        }

        public void loadReportt7()
        {
            ReportDataSource rptdatasource;
            try
            {

                DataSet1 ds = new DataSet1();
                SqlDataAdapter da = new SqlDataAdapter();

                cn.Open();
                da.SelectCommand = new SqlCommand("SELECT * FROM ( SELECT ROW_NUMBER() OVER(ORDER BY pname) AS RowNum, p.pname, c.qty from tblsale as c inner join tblProduct as p on c.pcode = p.pcode where invoiceno like '" + fpos.txtInvoiceNo.Text + "') sub WHERE RowNum = 7 ", cn);
                da.Fill(ds.Tables["dtSold"]);
                cn.Close();
                if (ds.Tables["dtSold"].Rows.Count >= 1)
                {
                    LocalReport localReport = new LocalReport();
                    localReport.ReportPath = Application.StartupPath + @"\Reports\Report3.rdlc";
                    localReport.DataSources.Add(new ReportDataSource("DataSet1", ds.Tables["dtSold"]));
                    PrintToPrinter(localReport);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                cn.Close();
            }
        }

        public void loadReportt8()
        {
            ReportDataSource rptdatasource;
            try
            {

                DataSet1 ds = new DataSet1();
                SqlDataAdapter da = new SqlDataAdapter();

                cn.Open();
                da.SelectCommand = new SqlCommand("SELECT * FROM ( SELECT ROW_NUMBER() OVER(ORDER BY pname) AS RowNum, p.pname, c.qty from tblsale as c inner join tblProduct as p on c.pcode = p.pcode where invoiceno like '" + fpos.txtInvoiceNo.Text + "') sub WHERE RowNum = 8 ", cn);
                da.Fill(ds.Tables["dtSold"]);
                cn.Close();
                if (ds.Tables["dtSold"].Rows.Count >= 1)
                {
                    LocalReport localReport = new LocalReport();
                    localReport.ReportPath = Application.StartupPath + @"\Reports\Report3.rdlc";
                    localReport.DataSources.Add(new ReportDataSource("DataSet1", ds.Tables["dtSold"]));
                    PrintToPrinter(localReport);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                cn.Close();
            }
        }

        public void loadReportt9()
        {
            ReportDataSource rptdatasource;
            try
            {

                DataSet1 ds = new DataSet1();
                SqlDataAdapter da = new SqlDataAdapter();

                cn.Open();
                da.SelectCommand = new SqlCommand("SELECT * FROM ( SELECT ROW_NUMBER() OVER(ORDER BY pname) AS RowNum, p.pname, c.qty from tblsale as c inner join tblProduct as p on c.pcode = p.pcode where invoiceno like '" + fpos.txtInvoiceNo.Text + "') sub WHERE RowNum = 9 ", cn);
                da.Fill(ds.Tables["dtSold"]);
                cn.Close();
                if (ds.Tables["dtSold"].Rows.Count >= 1)
                {
                    LocalReport localReport = new LocalReport();
                    localReport.ReportPath = Application.StartupPath + @"\Reports\Report3.rdlc";
                    localReport.DataSources.Add(new ReportDataSource("DataSet1", ds.Tables["dtSold"]));
                    PrintToPrinter(localReport);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                cn.Close();
            }
        }

        public void loadReportt10()
        {
            ReportDataSource rptdatasource;
            try
            {

                DataSet1 ds = new DataSet1();
                SqlDataAdapter da = new SqlDataAdapter();

                cn.Open();
                da.SelectCommand = new SqlCommand("SELECT * FROM ( SELECT ROW_NUMBER() OVER(ORDER BY pname) AS RowNum, p.pname, c.qty from tblsale as c inner join tblProduct as p on c.pcode = p.pcode where invoiceno like '" + fpos.txtInvoiceNo.Text + "') sub WHERE RowNum = 10 ", cn);
                da.Fill(ds.Tables["dtSold"]);
                cn.Close();
                if (ds.Tables["dtSold"].Rows.Count >= 1)
                {
                    LocalReport localReport = new LocalReport();
                    localReport.ReportPath = Application.StartupPath + @"\Reports\Report3.rdlc";
                    localReport.DataSources.Add(new ReportDataSource("DataSet1", ds.Tables["dtSold"]));
                    PrintToPrinter(localReport);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                cn.Close();
            }
        }

     
        public static void PrintToPrinter(LocalReport report)
        {
            Export(report);

        }

        public static void Export(LocalReport report, bool print = true)
        {
            


            string deviceInfo =
                $@"<DeviceInfo>
                    <OutputFormat>EMF</OutputFormat>
                      <PageWidth>8.5in</PageWidth>
                <PageHeight>11in</PageHeight>
                  <MarginTop>0.2in</MarginTop>
                <MarginLeft>0.2in</MarginLeft>
                <MarginRight>0in</MarginRight>
                <MarginBottom>0.2in</MarginBottom>
                </DeviceInfo>";



            Warning[] warnings;
            m_streams = new List<Stream>();
            report.Render("Image", deviceInfo, CreateStream, out warnings);
            foreach (Stream stream in m_streams)
                stream.Position = 0;

            if (print)
            {
                Print();
            }
        }


        public static void Print()
        {
            if (m_streams == null || m_streams.Count == 0)
                throw new Exception("Error: no stream to print.");
            PrintDocument printDoc = new PrintDocument();
            if (!printDoc.PrinterSettings.IsValid)
            {
                throw new Exception("Error: cannot find the default printer.");
            }
            else
            {
                printDoc.PrintPage += new PrintPageEventHandler(PrintPage);
                m_currentPageIndex = 0;
                printDoc.Print();
            }
        }

        public static Stream CreateStream(string name, string fileNameExtension, Encoding encoding, string mimeType, bool willSeek)
        {
            Stream stream = new MemoryStream();
            m_streams.Add(stream);
            return stream;
        }

        public static void PrintPage(object sender, PrintPageEventArgs ev)
        {
            Metafile pageImage = new
               Metafile(m_streams[m_currentPageIndex]);

            // Adjust rectangular area with printer margins.
            Rectangle adjustedRect = new Rectangle(
                ev.PageBounds.Left - (int)ev.PageSettings.HardMarginX,
                ev.PageBounds.Top - (int)ev.PageSettings.HardMarginY,
                ev.PageBounds.Width,
                ev.PageBounds.Height);

            // Draw a white background for the report
            ev.Graphics.FillRectangle(Brushes.White, adjustedRect);

            // Draw the report content
            ev.Graphics.DrawImage(pageImage, adjustedRect);

            // Prepare for the next page. Make sure we haven't hit the end.
            m_currentPageIndex++;
            ev.HasMorePages = (m_currentPageIndex < m_streams.Count);
        }

        public static void DisposePrint()
        {
            if (m_streams != null)
            {
                foreach (Stream stream in m_streams)
                    stream.Close();
                m_streams = null;
            }
        }

    }
}

  