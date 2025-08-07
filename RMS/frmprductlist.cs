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
using System.IO;

namespace RMS
{
    public partial class frmprductlist : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBConnection dbcon = new DBConnection();
        SqlDataReader dr;
        public frmprductlist()
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            frmProduct f = new frmProduct(this);
            f.btnSave.Enabled = true;
            f.btnUpdate.Enabled = false;
            f.ShowDialog();

        }

        public void LoadRecords()
        {
            int i = 0;
            dataGridView1.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("select pcode,pname,costprice,sellprice,qty from tblProduct where pname like '%" + txtSearch.Text + "%'", cn);
            dr = cm.ExecuteReader();
            while(dr.Read())
            {
                i++;
                dataGridView1.Rows.Add(i,dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString());
            }
            cn.Close();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadRecords();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = dataGridView1.Columns[e.ColumnIndex].Name;
            if(colName == "Edit")
            {
                frmProduct fm = new frmProduct(this);
                fm.txtcode.Enabled = false;
                fm.txtname.Focus();
                fm.btnSave.Enabled = false;
                fm.btnUpdate.Enabled = true;
                fm.txtcode.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                fm.txtname.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                fm.txtcostprice.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
                fm.txtsellprice.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
                fm.ShowDialog();
            }
            else if (colName == "Delete")
            {
                if(MessageBox.Show("Are you sure you want to delete this record?","Delete Record",MessageBoxButtons.YesNo , MessageBoxIcon.Question)==DialogResult.Yes)
                {
                    
                    cn.Open();
                    cm = new SqlCommand("delete from tblStockIn where pcode like '" + dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString() + "'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();
                 
                  

                    cn.Open();
                    cm = new SqlCommand("delete from tblProduct where pcode like '" + dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString() + "'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    
                    LoadRecords();
                }
            }
        }
    }
}
