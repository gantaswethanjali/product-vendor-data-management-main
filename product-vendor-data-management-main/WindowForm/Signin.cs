using MySql.Data.MySqlClient;
using Org.BouncyCastle.Crypto;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace ArshadWindowForm
{
    public partial class Signin : Form
    {
        public Signin()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void Signin_Load(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = username.Text;
            string pwd = password.Text;
            string emailid = email.Text;
            string confirmpwd = confirm.Text;
            string mysqlcon = "server=127.0.0.1;user=root;database=mysql;password=";
            MySqlConnection mySqlConnection = new MySqlConnection(mysqlcon);
            mySqlConnection.Open();
            try
            {
                if (string.IsNullOrEmpty(username.Text.Trim()))
                {
                    errorProvider1.SetError(username, "username is required");
                    return;
                }
                else if (string.IsNullOrEmpty(email.Text.Trim()))
                {
                    errorProvider2.SetError(email, "email is required");
                    return;
                }
                else if (string.IsNullOrEmpty(password.Text.Trim()))
                {
                    errorProvider3.SetError(password, "password is required");
                    return;
                }
                else if (string.IsNullOrEmpty(confirm.Text.Trim()))
                {
                    errorProvider4.SetError(confirm, "Password is required");
                    return;
                }
                else if (pwd.Length < 8 || pwd.Length >= 20)
                {
                    errorProvider3.SetError(password, "password should be atleast 8 character long");
                    return;
                }
                else if (confirmpwd != pwd)
                {
                    errorProvider4.SetError(confirm, "It should match the password");
                    return;
                }
                else
                {
                    string query = "INSERT INTO users (username, password, confirmPassword, email) VALUES('" + name + "','" + pwd + "', '" + confirmpwd + "', '" + emailid + "')";                    // Create a MySqlCommand object
                    using (MySqlCommand cmd = new MySqlCommand(query, mySqlConnection))
                    {
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            Console.WriteLine("Row added successfully!");
                            MessageBox.Show("Row added successfully!");
                            this.Hide();
                            Form1 f = new Form1();
                            f.Show();
                        }
                        else
                        {
                            Console.WriteLine("Failed to add row to the database.");
                            MessageBox.Show("Error");
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally { mySqlConnection.Close(); }
        }
    }
}
