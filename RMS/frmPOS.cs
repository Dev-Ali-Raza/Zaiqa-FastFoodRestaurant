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
    public partial class frmPOS : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBConnection dbcon = new DBConnection();
        SqlDataReader dr;

        private PictureBox pic;
        private Label price;
        private Label productname;
        private Button button;
        frmPOS fpos;
        double cashh , change , total;
        public frmPOS()
        {
            InitializeComponent();
            txtdate.Text = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt");
            
            cn = new SqlConnection(dbcon.MyConnection());
        }

        private void getdata()
        {
            cn.Open();
            cm = new SqlCommand("select image,pname,pcode,sellprice from tblProduct", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                long len = dr.GetBytes(0, 0, null, 0, 0);
                byte[] array = new byte[System.Convert.ToInt32(len) + 1];
                dr.GetBytes(0, 0, array, 0, System.Convert.ToInt32(len));
                pic = new PictureBox();
                pic.Width = 200;
                pic.Height = 200;
                pic.BackgroundImageLayout = ImageLayout.Stretch;
                pic.BorderStyle = BorderStyle.FixedSingle;
                pic.Tag = dr["pcode"].ToString();

                price = new Label();
                price.Text = dr["sellprice"].ToString();
                price.Width = 50;
                price.BackColor = Color.FromArgb(255, 121, 121);
                price.TextAlign = ContentAlignment.MiddleCenter;


                productname = new Label();
                productname.Text = dr["pname"].ToString();
                productname.BackColor = Color.FromArgb(46, 134, 222);
                //productname.TextAlign = ContentAlignment;
                //productname.Width = 200;
                productname.Dock = DockStyle.Bottom;

                MemoryStream ms = new MemoryStream(array);
                Bitmap bitmap = new Bitmap(ms);
                pic.BackgroundImage = bitmap;

                pic.Controls.Add(productname);
                pic.Controls.Add(price);
                flowLayoutPanel1.Controls.Add(pic);

                pic.Cursor = Cursors.Hand;
                pic.Click += new EventHandler(onclick);
                
            }
            dr.Close();
            cn.Close();
        }

        public void onclick(object sender, EventArgs e)
        {
             String tag = ((PictureBox)sender).Tag.ToString();
            cn.Open();
            cm = new SqlCommand("SELECT * from tblProduct where pcode like '" + tag + "'", cn);
            dr = cm.ExecuteReader();
            dr.Read();
            if (dr.HasRows)
            {
                frmqty fq = new frmqty(this);
                fq.productDetails(dr["pcode"].ToString(), double.Parse(dr["sellprice"].ToString()), txtInvoiceNo.Text, dr["catergory"].ToString() , txtrole.Text);
                dr.Close();
                cn.Close();
                fq.ShowDialog();
            }
            else
            {
                dr.Close();
                cn.Close();
            }



        }
        private void frmPOS_Load(object sender, EventArgs e)
        {


            Left = Top = 0;
            Width = Screen.PrimaryScreen.WorkingArea.Width;
            Height = Screen.PrimaryScreen.WorkingArea.Height;


            getusername();
            getproductname();
            getdata();
            getinvoiceNo();
            txtproductname.Focus();
            LoadRecord();

     


        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            cn.Open();
            cm = new SqlCommand("select role from tbllogin where username like '"+ txtrole.Text.ToString() +"' " , cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataTable ds = new DataTable();
            da.Fill(ds);
            cn.Close();


            if (ds.Rows[0][0].ToString() == "Cashier")
            {

                if (MessageBox.Show("Do you want to close this?", "CLOSE APPLICATION", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    this.Close();
                    System.Environment.Exit(0);
                }
            }
            else
            {

                btnstock bt = new btnstock();
                bt.txtrole1.Text = txtrole.Text.ToString();
                this.Close();
                bt.Show();
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        public void getinvoiceNo()
        {
            try
            {
                string sdate = DateTime.Now.ToString("yyyyMMdd");
                string invoiceno;

                cn.Open();
                cm = new SqlCommand("Select top 1 invoiceno from tblsale order by id desc ", cn);
                dr = cm.ExecuteReader();
                dr.Read();
                if (dr.HasRows)
                {
                    invoiceno = dr[0].ToString();

                    txtInvoiceNo.Text = (int.Parse(invoiceno) + 1).ToString();
                }
                else
                {
                    invoiceno = "1";
                    txtInvoiceNo.Text = invoiceno;
                }
                dr.Close();
                cn.Close();
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }
        private void getproductname()
        {
            cn.Open();
            cm = new SqlCommand("SELECT pname from tblProduct", cn);
            dr = cm.ExecuteReader();
            AutoCompleteStringCollection MyCollection = new AutoCompleteStringCollection();
            while (dr.Read())
            {
                MyCollection.Add(dr.GetString(0));
            }
            txtproductname.AutoCompleteCustomSource = MyCollection;
            cn.Close();
        }

     

        private void txtproductname_Click(object sender, EventArgs e)
        {

        }

        private void txtproductname_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtproductname_MouseClick(object sender, MouseEventArgs e)
        {
            
        }

        private void txtproductname_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    if (txtproductname.Text == string.Empty)
                    {
                        txtcash.Focus();
                    }
                    else
                    {
                        
                        cn.Open();
                        cm = new SqlCommand("SELECT * from tblProduct where pname like '" + txtproductname.Text + "'", cn);
                        dr = cm.ExecuteReader();
                        dr.Read();
                        if (dr.HasRows)
                        {
                            frmqty fq = new frmqty(this);
                            fq.productDetails(dr["pcode"].ToString(), double.Parse(dr["sellprice"].ToString()), txtInvoiceNo.Text,dr["catergory"].ToString(), txtrole.Text);
                            dr.Close();
                            cn.Close();
                            fq.ShowDialog();
                        }
                        else
                        {
                            dr.Close();
                            cn.Close();
                        }
                    }

                }
                catch (Exception ex)
                {
                    cn.Close();
                    MessageBox.Show(ex.Message);
                }
            }
        }

        public void loadcart()
        {
            try
            {
                dataGridView1.Rows.Clear();
                int i = 0;
                double total = 0;
                int item = 0;
                cn.Open();
                cm = new SqlCommand("select c.id,c.pcode,p.pname,c.price,c.qty,c.total from tblsale as c inner join tblProduct as p on c.pcode = p.pcode where invoiceno like '"+ txtInvoiceNo.Text+"'",cn);
                dr = cm.ExecuteReader();
                while(dr.Read())
                {
                    i++;
                    total += Double.Parse(dr["total"].ToString());
                    item += int.Parse(dr["qty"].ToString());
                    dataGridView1.Rows.Add(i,dr["id"].ToString(),dr["pcode"].ToString(), dr["pname"].ToString(), dr["price"].ToString(), dr["qty"].ToString(), dr["total"].ToString());
                    
                }
                dr.Close();
                txtiteam.Text = item.ToString();
                txttotal.Text =double.Parse( total.ToString()).ToString("#,##0.00");
                cn.Close();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
                cn.Close();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = dataGridView1.Columns[e.ColumnIndex].Name;
            if (colName == "Delete")
            {
                if (MessageBox.Show("Remove this item?", "Delete Item", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {

                    cn.Open();
                    cm = new SqlCommand("delete from tblsale where id like '" + dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString() + "'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();
                    loadcart();
                    LoadRecord();
                }
            }
        }

        

        private void txtcash_TextChanged(object sender, EventArgs e)
        {
            if (txtcash.Text == string.Empty)
            {
                txtchange.Text = "0";
            }
            else
            {
                double total = double.Parse(txttotal.Text);
                double cash = double.Parse(txtcash.Text);
                double subtract = cash - total;
                txtchange.Text = subtract.ToString("#,##0.00");
            }
           
        }

        private void txtcash_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtcash_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (double.Parse(txtchange.Text) > -1)
                {
                    btnprint.Focus();
                }
            }
        }

        private void btnprint_Click(object sender, EventArgs e)
        {
            try
            {
                    if (cname.Text == "Takeaway")
                    {

                    if ((double.Parse(txtchange.Text) < -1) || (txtcash.Text == string.Empty))
                    {
                        MessageBox.Show("Please enter correct Amount");
                        return;
                    }

                    for (int i = 0; i < dataGridView1.Rows.Count; i++)
                        {
                            cn.Open();
                            cm = new SqlCommand("Update tblProduct set qty=qty -" + int.Parse(dataGridView1.Rows[i].Cells[5].Value.ToString()) + " where pcode = '" + dataGridView1.Rows[i].Cells[2].Value.ToString() + "'", cn);
                            cm.ExecuteNonQuery();
                            cn.Close();
                        }

                        frmReport fm = new frmReport(this);
                        double cash = double.Parse(txtcash.Text);
                        fm.loadReport1(cash, txtchange.Text);
                        fm.BringToFront();
                        fm.ShowDialog();

                        total = double.Parse(txttotal.Text);
                        cashh = double.Parse(txtcash.Text);
                        change = double.Parse(txtchange.Text);
                        // fm.loadReport2();
                        //fm.loadReportbbq();
                        // fm.loadReportroll();
                        // fm.loadReportcold();
                        // fm.loadReportmix();
                    }
                    else
                    {
                    if (metroTextBox1.Text != string.Empty)
                    {
                        cn.Open();
                        cm = new SqlCommand("select * from tblCustomer where mobile like '" + metroTextBox1.Text + "'", cn);
                        DataTable dt = new DataTable();
                        SqlDataAdapter sa = new SqlDataAdapter(cm);
                        sa.Fill(dt);
                        cn.Close();
                        if (dt.Rows.Count == 0)
                        {
                            cn.Open();
                            cm = new SqlCommand("INSERT INTO tblCustomer(cname,mobile,houseno,address,nearby) VALUES (@cname,@mobile,@houseno,@address,@nearby)", cn);
                            cm.Parameters.AddWithValue("@cname", cname1.Text);
                            cm.Parameters.AddWithValue("@mobile", metroTextBox1.Text);
                            cm.Parameters.AddWithValue("@houseno", chouse.Text);
                            cm.Parameters.AddWithValue("@address", caddress.Text);
                            cm.Parameters.AddWithValue("@nearby", cnearby.Text);
                            cm.ExecuteNonQuery();
                            cn.Close();
                        }

                        for (int i = 0; i < dataGridView1.Rows.Count; i++)
                        {
                            cn.Open();
                            cm = new SqlCommand("Update tblProduct set qty=qty -" + int.Parse(dataGridView1.Rows[i].Cells[5].Value.ToString()) + " where pcode = '" + dataGridView1.Rows[i].Cells[2].Value.ToString() + "'", cn);
                            cm.ExecuteNonQuery();
                            cn.Close();
                        }

                        frmReport fm = new frmReport(this);

                        fm.loadReport3();
                        fm.ShowDialog();




                        /**     frmtoken ft = new frmtoken(this);
                            ft.loadReportt1();
                           
                            ft.ShowDialog();
                            
                            
                             ft.loadReportt2();
                              ft.loadReportt3();
                              ft.loadReportt4();
                              ft.loadReportt5();
                              ft.loadReportt6();
                              ft.loadReportt7();
                              ft.loadReportt8();
                              ft.loadReportt9();
                              ft.loadReportt10();**/
                        cname1.Clear();
                        chouse.Clear();
                        caddress.Clear();
                        cnearby.Clear();
                        metroTextBox1.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Please Fill Customer Details For Delivery");
                        return;
                    }
                    }
                    this.Focus();
                    getinvoiceNo();
                    LoadRecord();
                    loadcart();
                    txtcash.Clear();
                    txtproductname.Focus();
                   

                
            }
            catch(Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.RowCount > 0)
            {
                cn.Open();
                cm = new SqlCommand("Update tblSale set price=@price,qty=@qty where id = '" + this.dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString() + "'", cn);
                cm.Parameters.AddWithValue("@price", this.dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString());
                cm.Parameters.AddWithValue("@qty", double.Parse(this.dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString()));
                cm.ExecuteNonQuery();
                cn.Close();


                loadcart();
                LoadRecord();
                txtproductname.Focus();
            }
        }

        public void getusername()
        {
            cn.Open();
            cm = new SqlCommand("select username from tbllogin order by username", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataSet ds = new DataSet();
            da.Fill(ds);
            cm.ExecuteNonQuery();
            cn.Close();
            username.ValueMember = "username";
            username.DisplayMember = "username";
            username.DataSource = ds.Tables[0];
            username.Enabled = true;

        }

        public void LoadRecord()
        {
            if (username.Text != "Total Sale")
            {
                double total = 0;
                cn.Open();
                cm = new SqlCommand("select total from tblsale where sdate = '" + DateTime.Now.ToShortDateString() + "' and name = '" + this.username.GetItemText(this.username.SelectedItem) + "' ", cn);
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    total += double.Parse(dr["total"].ToString());
                }
                dr.Close();
                cn.Close();
                Sale.Text = total.ToString("#,##0.00");
            }
            else
            {
                double total = 0;
                cn.Open();
                cm = new SqlCommand("select total from tblsale where sdate = '" + DateTime.Now.ToShortDateString() + "' ", cn);
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    total += double.Parse(dr["total"].ToString());
                }
                dr.Close();
                cn.Close();
                Sale.Text = total.ToString("#,##0.00");
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Update this product?", "Update Product", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                cn.Open();
                cm = new SqlCommand("UPDATE tblCustomer SET cname=@cname,houseno=@houseno,address=@address,nearby=@nearby where mobile like @mobile", cn);
                cm.Parameters.AddWithValue("@cname", cname1.Text);
                cm.Parameters.AddWithValue("@mobile", metroTextBox1.Text);
                cm.Parameters.AddWithValue("@houseno", chouse.Text);
                cm.Parameters.AddWithValue("@address", caddress.Text);
                cm.Parameters.AddWithValue("@nearby", cnearby.Text);
                cm.ExecuteNonQuery();
                cn.Close();


            }

        }

        private void metroTextBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                int i = 0;
                cn.Open();
                cm = new SqlCommand("select * from tblCustomer where mobile like '" + metroTextBox1.Text + "'", cn);
                DataTable dt = new DataTable();
                SqlDataAdapter sa = new SqlDataAdapter(cm);
                sa.Fill(dt);
                cn.Close();
                if (dt.Rows.Count == 1)
                {
                    cname1.Text = dt.Rows[0][0].ToString();
                    chouse.Text = dt.Rows[0][2].ToString();
                    caddress.Text = dt.Rows[0][3].ToString();
                    cnearby.Text = dt.Rows[0][4].ToString();
                }
                else
                {
                    cname1.Clear();
                    chouse.Clear();
                    caddress.Clear();
                    cnearby.Clear();
                }
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void username_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRecord();
        }

        private void re_Click(object sender, EventArgs e)
        {
            frmReport fm = new frmReport(this);
            fm.loadReportpre(cashh.ToString(), change.ToString() , total.ToString());
            fm.BringToFront();
            fm.ShowDialog();
        }
    }
    
}
