using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.X509;
using Tulpep.NotificationWindow;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace ArshadWindowForm
{
    public partial class productModify : Form
    {
        public productModify(int id)
        {
            InitializeComponent();
            ids.Text = id.ToString();

            string mysqlcon = "server=127.0.0.1;user=root;database=mysql;password=";
            MySqlConnection mySqlConnection = new MySqlConnection(mysqlcon);
            mySqlConnection.Open();
            string query = "Select * from productinformation where productid = '" + id + "'";
            try
            {

                using (MySqlCommand cmd = new MySqlCommand(query, mySqlConnection))
                {

                    bool temp = false;
                    MySqlDataReader rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        name.Text = rdr.GetString(1);
                        description.Text = rdr.GetString(3);
                        tos.Text = rdr.GetString(2);
                        rating.Text = rdr.GetString(4);
                        company.Text = rdr.GetString(5);
                        vid.Text = rdr.GetString(6);
                        temp = true;
                    }
                    if (temp == false)
                        MessageBox.Show("not found");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally { mySqlConnection.Close(); }
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int id = int.Parse(ids.Text);
            string mysqlcon = "server=127.0.0.1;user=root;database=mysql;password=";

            MySqlConnection mySqlConnection = new MySqlConnection(mysqlcon);
            mySqlConnection.Open();
            try
            {
                string query = "Delete from productinformation where productid ='" + id + "' ";
                using (MySqlCommand cmd = new MySqlCommand(query, mySqlConnection))
                {
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        Console.WriteLine("Row deleted successfully!");
                        MessageBox.Show("Row deleted successfully!");
                        PopupNotifier popup = new PopupNotifier();
                        popup.BodyColor = Color.FromArgb(220, 53, 69);
                        popup.TitleText = "Message";
                        popup.TitleColor = Color.White;
                        popup.TitleFont = new Font("Century Gothic", 12);

                        popup.ContentText = "A Product has been deleted!";
                        popup.ContentColor = Color.White;
                        popup.ContentFont = new Font("Century Gothic", 12);
                        popup.Popup();
                        this.Hide();
                        ProductForm f1 = new ProductForm();
                        f1.Show();
                    }
                    else
                    {
                        Console.WriteLine("Failed to delete row to the database.");
                        MessageBox.Show("Error");
                    }

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally { mySqlConnection.Close(); }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            int id = int.Parse(ids.Text);
            string product = name.Text;
            string desc = description.Text;
            string type = tos.Text;
            string rate = rating.Text;
            string comp = company.Text;
            int v = int.Parse(vid.Text);
            string mysqlcon = "server=127.0.0.1;user=root;database=mysql;password=";
            MySqlConnection mySqlConnection = new MySqlConnection(mysqlcon);
            mySqlConnection.Open();

            try
            {
                if (string.IsNullOrEmpty(name.Text.Trim()))
                {
                    product = null;
                }
                if (string.IsNullOrEmpty(description.Text.Trim()))
                {
                    desc = null;
                }
                if (string.IsNullOrEmpty(tos.Text.Trim()))
                {
                    type = null;
                }
                if (string.IsNullOrEmpty(rating.Text.Trim()))
                {
                    rate = null;
                }
                if (string.IsNullOrEmpty(company.Text.Trim()))
                {
                    comp = null;
                }

                string querys = "UPDATE productinformation SET `softwarename` = '" + product + "', `typeofsoftware` = '" + type + "',`description`='" + desc + "', `rating`= '" + rate + "',`company`='" + comp + "', `vendor` = '" + v + "' WHERE `productid` = '" + int.Parse(ids.Text) + "' ";
                // Create a MySqlCommand object
                using (MySqlCommand cmd = new MySqlCommand(querys, mySqlConnection))
                {
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        Console.WriteLine("Row modified successfully!");
                        MessageBox.Show("Row modified successfully!");
                        PopupNotifier popup = new PopupNotifier();
                        popup.BodyColor = Color.FromArgb(255, 193, 7);
                        popup.TitleText = "Message";
                        popup.TitleColor = Color.White;
                        popup.TitleFont = new Font("Century Gothic", 12);

                        popup.ContentText = "A Product has been modified!";
                        popup.ContentColor = Color.White;
                        popup.ContentFont = new Font("Century Gothic", 12);
                        popup.Popup();
                        this.Hide();
                        ProductForm f = new ProductForm();
                        f.Show();
                    }
                    else
                    {
                        Console.WriteLine("Failed to modified row to the database.");
                        MessageBox.Show("Error");
                    }

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally { mySqlConnection.Close(); }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
