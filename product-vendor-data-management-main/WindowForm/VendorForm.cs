using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Data.SqlClient;

namespace ArshadWindowForm
{
    public partial class VendorForm : Form
    {
        public VendorForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            
            
        }

        private void VendorForm_Load(object sender, EventArgs e)
        {
            try
            {
                string mysqlcon = "server=127.0.0.1;user=root;database=mysql;password=";
                MySqlConnection mySqlConnection = new MySqlConnection(mysqlcon);
                mySqlConnection.Open();
                string query = "SELECT * FROM vendorinformation";
                // Create a MySqlCommand object
                using (MySqlCommand cmd = new MySqlCommand(query, mySqlConnection))
                {
                   MySqlDataAdapter adapter = new MySqlDataAdapter(query, mySqlConnection);
                   DataTable dt = new DataTable();
                   adapter.Fill(dt);
                   dataGridView1.DataSource = dt;
                }
                        
            }
        
            

            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
           

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            ProductForm f1 = new ProductForm();
            f1.Show();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Add f1 = new Add();
            f1.Show();

        }

    }
}
