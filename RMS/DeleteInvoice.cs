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
    public partial class DeleteInvoice : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBConnection dbcon = new DBConnection();
        SqlDataReader dr;
        public DeleteInvoice()
        {
            InitializeComponent();

            cn = new SqlConnection(dbcon.MyConnection());
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Remove this Bill?", "Delete Items", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DataSet ds = new DataSet();
                
                cn.Open();
                cm = new SqlCommand("select qty,pcode from tblsale where invoiceno like '" + txtinvoiceno.Text + "'", cn);
                SqlDataAdapter da = new SqlDataAdapter(cm);
                da.Fill(ds);
                DataTable table = ds.Tables[0]; // Get the data table.
                for(int i = 0;i<table.Rows.Count;i++)
                {
                    int qty = int.Parse(table.Rows[i]["qty"].ToString());
                    string pcode = table.Rows[i]["pcode"].ToString();
                    cm = new SqlCommand("update tblProduct set qty = qty + " + qty + " where pcode = '" + pcode + "'", cn);
                    cm.ExecuteNonQuery();
                
                }
                cn.Close();



                 cn.Open();
                cm = new SqlCommand("delete from tblsale where invoiceno like '" + txtinvoiceno.Text + "'", cn);
                cm.ExecuteNonQuery();
                cn.Close();

                MessageBox.Show("Successfully Deleted!");
                this.Dispose();
                
            }
        }

        private void DeleteInvoice_Load(object sender, EventArgs e)
        {
            txtinvoiceno.Focus();
        }

        private void txtinvoiceno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSave.Focus();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
