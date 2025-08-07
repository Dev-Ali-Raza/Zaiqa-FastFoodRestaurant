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
    public partial class frmProduct : Form
    {
        
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBConnection dbcon = new DBConnection();
        frmprductlist plist;
        SqlDataReader dr;
       
        public frmProduct(frmprductlist fm)
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
            plist = fm;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                MemoryStream ms = new MemoryStream();
                pictureBox2.BackgroundImage.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                Byte[] arrImage = ms.GetBuffer();
                if(MessageBox.Show("Are you sure you want to add this product?","Save Product",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)
                {

                    cn.Open();
                    cm = new SqlCommand("INSERT INTO tblProduct(pcode,pname,costprice,sellprice,image) VALUES (@pcode,@pname,@costprice,@sellprice,@image)", cn);
                    cm.Parameters.AddWithValue("@pcode" , txtcode.Text);
                    cm.Parameters.AddWithValue("@pname", txtname.Text);
                    cm.Parameters.AddWithValue("@costprice", txtcostprice.Text);
                    cm.Parameters.AddWithValue("@sellprice", txtsellprice.Text);
                    cm.Parameters.AddWithValue("@image", arrImage);
                    cm.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("Product has been Successfully Saved. ");
                    clear();
                    plist.LoadRecords();

                }
            }
            catch(Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }

        }
        public void clear()
        {
            txtcode.Clear();
            txtname.Clear();
            txtcostprice.Clear();
            txtsellprice.Clear();
            txtcode.Focus();
           
            btnSave.Enabled = true;
            btnUpdate.Enabled = false;

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                MemoryStream ms = new MemoryStream();
                pictureBox2.BackgroundImage.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                Byte[] arrImage = ms.GetBuffer();
                if (MessageBox.Show("Are you sure you want to Update this product?", "Update Product", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {

                    cn.Open();
                    cm = new SqlCommand("UPDATE tblProduct SET pname=@pname,costprice=@costprice,sellprice=@sellprice,image=@image where pcode like @pcode", cn);
                    cm.Parameters.AddWithValue("@pcode", txtcode.Text);
                    cm.Parameters.AddWithValue("@pname", txtname.Text);
                    cm.Parameters.AddWithValue("@costprice", txtcostprice.Text);
                    cm.Parameters.AddWithValue("@sellprice", txtsellprice.Text);
                    cm.Parameters.AddWithValue("@image", arrImage);
                    cm.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("Product has been Successfully Update. ");
                    clear();
                    plist.LoadRecords();
                    this.Dispose();

                }
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            clear();
        }

        private void txtsellprice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 46)
            {

            }
            else if (e.KeyChar == 8)
            {

            }
            else if ((e.KeyChar < 48) || (e.KeyChar > 57))
            {
                e.Handled = true;
            }

        }

        private void txtcostprice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == 46)
            {

            }
            else if(e.KeyChar == 8)
            {

            }
            else if ((e.KeyChar < 48) || (e.KeyChar > 57))
            {
                e.Handled = true;
            }
        }
        private void getdata()
        {
            cn.Open();
            cm = new SqlCommand("select image from tblProduct where pcode = '"+txtcode.Text+"'", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                long len = dr.GetBytes(0, 0, null, 0, 0);
                byte[] array = new byte[System.Convert.ToInt32(len) + 1];
                dr.GetBytes(0, 0, array, 0, System.Convert.ToInt32(len));
               

                MemoryStream ms = new MemoryStream(array);
                Bitmap bitmap = new Bitmap(ms);
                pictureBox2.BackgroundImage = bitmap;

                
                

             
            }
            dr.Close();
            cn.Close();
        }


        private void txtcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtname.Focus();
            }
        }

        private void txtname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtcostprice.Focus();
            }
        }

        private void txtcostprice_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtsellprice.Focus();
            }
        }

        private void txtsellprice_KeyDown(object sender, KeyEventArgs e)
        {
            
            if (e.KeyCode == Keys.Enter)
            {
                if (btnSave.Enabled == true)
                {
                    btnSave.Focus();
                }
                else
                {
                    btnUpdate.Focus();
                }
            }
        }

        private void btngetimage_Click(object sender, EventArgs e)
        {
            try
            {
                openFileDialog1.Filter = "Image files (*.jpg)|*.jpg|(*.png) |*.png";
                openFileDialog1.ShowDialog();
                pictureBox2.BackgroundImage = Image.FromFile(openFileDialog1.FileName);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void frmProduct_Load(object sender, EventArgs e)
        {
            getdata();
        }
    }
}
