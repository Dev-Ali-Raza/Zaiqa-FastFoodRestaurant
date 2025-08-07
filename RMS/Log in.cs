using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using System.Data.SqlClient;
using RMS;

namespace IPROJECT
{
    public partial class Log_in : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBConnection dbcon = new DBConnection();
        SqlDataReader dr;

        public Log_in()
        { 
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());

        }
  

        private void btn_login_Click(object sender, EventArgs e)
        {

            
        }

        private void Log_in_Load(object sender, EventArgs e)
        {
            txtname.Focus();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            bool check = checkBox1.Checked;

            switch (check)
            {
                case true:
                    txtpassword.UseSystemPasswordChar = false;
                    break;
                default:
                    txtpassword.UseSystemPasswordChar = true;
                    break;

            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Log_in_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to close this?", "CLOSE APPLICATION", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
                System.Environment.Exit(0);
            }
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            string username,role = ""; 
            try
            {
                bool f = false;
                cn.Open();
                cm = new SqlCommand("select * from tbllogin where username = @username and password = @password", cn);
                cm.Parameters.AddWithValue("@username", txtname.Text);
                cm.Parameters.AddWithValue("@password", txtpassword.Text);
                dr = cm.ExecuteReader();
                dr.Read();
                if(dr.HasRows)
                {
                    f = true;
                    username = dr["username"].ToString();
                    role = dr["role"].ToString();
                }
                else
                {
                    f = false;
                }
                dr.Close();
                cn.Close();

                if(role == "Cashier")
                {
                    frmPOS fp = new frmPOS();
                    fp.txtrole.Text = txtname.Text.ToString();
                    
                    fp.Show();
                     
                    this.Hide();
                    txtname.Clear();
                    txtpassword.Clear();
                }
                else if(role == "System Administrator")
                {
                    btnstock bt = new btnstock();
                    bt.txtrole1.Text = txtname.Text.ToString();
                    bt.Show();
                    this.Hide();
                    txtname.Clear();
                    txtpassword.Clear();
                }
                else
                {
                    MessageBox.Show("INCORRECT USER OR PASS", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtname.Focus();

                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
                cn.Close();
            }
           
        }

        private void txtname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtpassword.Focus();
            }
        }

        private void txtpassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnlogin.Focus();
            }
        }
    }
    }
    

