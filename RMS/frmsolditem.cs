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
    public partial class frmsolditem : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBConnection dbcon = new DBConnection();
        SqlDataReader dr;

        public frmsolditem()
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
            date1.Value = DateTime.Now;
            date2.Value = DateTime.Now;
            LoadRecord();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        public void LoadRecord()
        {
            dataGridView1.Rows.Clear();
            double total = 0;
            cn.Open();
            int i = 0;
            cm = new SqlCommand("select c.id,c.invoiceno,  c.pcode,p.pname,c.price,c.qty,c.total,c.sdate from tblsale as c inner join tblProduct as p on c.pcode = p.pcode where sdate between '" + date1.Value + "' and '" + date2.Value + "' order by id asc", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i += 1;
                total += double.Parse(dr["total"].ToString());
                dataGridView1.Rows.Add(i, dr["id"].ToString(),dr["invoiceno"].ToString(), dr["pcode"].ToString(), dr["pname"].ToString(), dr["price"].ToString(), dr["qty"].ToString(), dr["total"].ToString(),dr["sdate"].ToString());
            }
            dr.Close();
            cn.Close();
            txttotal.Text = total.ToString("#,##0.00");
        }

        private void date1_ValueChanged(object sender, EventArgs e)
        {
            LoadRecord();
        }

        private void date2_ValueChanged(object sender, EventArgs e)
        {
            LoadRecord();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = dataGridView1.Columns[e.ColumnIndex].Name;
            if (colName == "cancel")
            {
                if (MessageBox.Show("Remove this item?", "Delete Item", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {

                    cn.Open();
                  /**  cm = new SqlCommand("insert into tblcancel(invoiceno,pcode,price,qty,total,sdate)Values(@invoiceno,@pcode,@price,@qty,@total,@sdate)",cn);
                    cm.Parameters.AddWithValue("@invoiceno", dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString());
                    cm.Parameters.AddWithValue("@pcode", dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString());
                    cm.Parameters.AddWithValue("@price", dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString());
                    cm.Parameters.AddWithValue("@qty", dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString());
                    cm.Parameters.AddWithValue("@total", dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString());
                    cm.Parameters.AddWithValue("@sdate", dataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString());
                    cm.ExecuteNonQuery();**/
                    cm = new SqlCommand("update tblProduct set qty = qty + "+int.Parse(dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString())+ " where pcode = '" + dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString() + "'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("delete from tblsale where id like '" + dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString() + "'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    MessageBox.Show("Successfully Deleted!");
                    LoadRecord();
                }
            }
        }

        private void btnprintsold_Click(object sender, EventArgs e)
        {
            frmReportSold fr = new frmReportSold(this);
            fr.loadReport();
            fr.ShowDialog();
        }


        private void btndelete_Click_1(object sender, EventArgs e)
        {
            DeleteInvoice fr = new DeleteInvoice();
            fr.ShowDialog();
            
        }
    }
}
