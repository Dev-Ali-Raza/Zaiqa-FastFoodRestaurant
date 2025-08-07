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

namespace RMS
{
    public partial class FrmRecords : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBConnection dbcon = new DBConnection();
        SqlDataReader dr;
        public FrmRecords()
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
            date1.Value = DateTime.Now;
            date2.Value = DateTime.Now;
        }

        private void date2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void date1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        public void loadrecords()
        {
            int i = 0;
            dataGridView1.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("select pcode,pname,sum(qty) as qty from vwsolditem where sdate between '"+date1.Value+"'and'"+date2.Value+"' group by pcode,pname ",cn);
            dr = cm.ExecuteReader();
            while(dr.Read())
            {
                i++;
                dataGridView1.Rows.Add(i, dr["pcode"].ToString(), dr["pname"].ToString(), dr["qty"].ToString());

            }
            dr.Close();
            cn.Close();
        }

        public void loadrecordsPROFIT()
        {
            int i = 0;
            datagridprofit.Rows.Clear();
            double total = 0;
            cn.Open();
            cm = new SqlCommand("select pcode,pname,(sum(qty)*costprice) as cp ,(sum(qty)*sellprice) as sp,(sum(qty)*sellprice)-(sum(qty)*costprice) as profit from vwsolditem where sdate between '" + dt1.Value + "'and'" + dt2.Value + "' group by pcode,pname,costprice,sellprice", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i++;
                total += double.Parse(dr["profit"].ToString());
                datagridprofit.Rows.Add(i, dr["pcode"].ToString(), dr["pname"].ToString(), dr["cp"].ToString(),dr["sp"].ToString(),dr["profit"].ToString());

            }

            txttotal.Text = total.ToString("#,##0.00");
            dr.Close();
            cn.Close();
        }

        private void btnloaddata_Click(object sender, EventArgs e)
        {
            loadrecords();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void btnprofitload_Click(object sender, EventArgs e)
        {
            loadrecordsPROFIT();
        }
    }
}
