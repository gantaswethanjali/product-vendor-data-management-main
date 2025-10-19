using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using MySql.Data.MySqlClient;
using System.Data.SqlClient;
namespace ArshadWindowForm
{
    public partial class Form1 : Form
    {
        
        public Form1()
        {
            
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
  
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            string username = textBox1.Text;
            string password = textBox2.Text;
            string mysqlcon = "server=127.0.0.1;user=root;database=mysql;password=";
            MySqlConnection mySqlConnection = new MySqlConnection(mysqlcon);
            mySqlConnection.Open();
            string query = "SELECT * FROM users";
            // Create a MySqlCommand object
            using (MySqlCommand cmd = new MySqlCommand(query, mySqlConnection))
            {
                try
                {
                    string user, pwd;
                    var dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        user = dr.GetString("username");
                        pwd = dr.GetString("password");
                        if (username == user && password == pwd)
                        {
                            this.Hide();
                            VendorForm f = new VendorForm();
                            f.Show();
                            break;
                        }
                    }
                    if (string.IsNullOrEmpty(textBox1.Text.Trim()))
                    {
                       errorProvider1.SetError(textBox1, "Username is required");
                       return;
                    }
                    else if (string.IsNullOrEmpty(textBox2.Text.Trim()))
                    {
                       errorProvider2.SetError(textBox2, "Password is required");
                       return;
                    }
                    else
                    {
                       errorProvider3.SetError(button1, "Please Enter correct details");
                       return;
                    }
                }
                
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
                finally { mySqlConnection.Close(); }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Signin s = new Signin();
            s.Show();
            
        }
    }
}
