using MySql.Data.MySqlClient;
using Org.BouncyCastle.Crypto;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tulpep.NotificationWindow;

namespace ArshadWindowForm
{
    public partial class productadd : Form
    {
        public productadd()
        {
            InitializeComponent();
        }

        private void name_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            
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
                    comp = null;    
                }
                if (string.IsNullOrEmpty(vid.Text.Trim()))
                {
                    errorProvider1.SetError(vid, "Vendor is required");
                    return;
                }
                string query = "INSERT INTO productinformation (productid, softwarename, typeofsoftware, description, rating, company, vendor) VALUES ( '" + null + "', '" + product + "', '" + type + "', '" + desc + "', '" + rate + "', '" + comp + "', '" + v + "')";
                    // Create a MySqlCommand object
                    using (MySqlCommand cmd = new MySqlCommand(query, mySqlConnection))
                    {
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            Console.WriteLine("Row added successfully!");
                            MessageBox.Show("Row added successfully!");
                            PopupNotifier popup = new PopupNotifier();
                            popup.BodyColor = Color.FromArgb(40, 167, 69);
                            popup.TitleText = "Message";
                            popup.TitleColor = Color.White;
                            popup.TitleFont = new Font("Century Gothic", 12);

                            popup.ContentText = "A Product has been added!";
                            popup.ContentColor = Color.White;
                            popup.ContentFont = new Font("Century Gothic", 12);
                            popup.Popup();
                            this.Hide();
                            ProductForm f = new ProductForm();
                            f.Show();
                        }
                        else
                        {
                            Console.WriteLine("Failed to add row to the database.");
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

        private void productadd_Load(object sender, EventArgs e)
        {

        }
    }
}
