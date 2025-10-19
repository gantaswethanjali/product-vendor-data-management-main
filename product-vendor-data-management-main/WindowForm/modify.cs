using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.X500;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tulpep.NotificationWindow;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace ArshadWindowForm
{
    public partial class modify : Form
    {
        
        
        public modify(int id)
        {
            
            InitializeComponent();
            ids.Text = id.ToString();
            
            string mysqlcon = "server=127.0.0.1;user=root;database=mysql;password=";
            MySqlConnection mySqlConnection = new MySqlConnection(mysqlcon);
            mySqlConnection.Open();
            string query = "Select * from vendorinformation where refno = '" + id + "'";
            try
            {
                
                using (MySqlCommand cmd = new MySqlCommand(query, mySqlConnection))
                {

                    bool temp = false;
                    MySqlDataReader rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        name.Text = rdr.GetString(1);
                        sname.Text = rdr.GetString(2);
                        cwebsite.Text = rdr.GetString(3);
                        tos.Text = rdr.GetString(4);
                        desc.Text = rdr.GetString(5);
                        fs.Text = rdr.GetString(17);
                        establish.Text = (rdr.GetInt32(6)).ToString();
                        lc.Text = rdr.GetString(7);
                        contact.Text = rdr.GetString(9);
                        address.Text = rdr.GetString(10);
                        noe.Text = rdr.GetString(11);
                        cloud.Text = rdr.GetString(18);
                        dta.Text = rdr.GetString(20);
                        service.Text = rdr.GetString(12);
                        ldd.Text = rdr.GetString(13);
                        lrd.Text = rdr.GetString(14);
                        area.Text = rdr.GetString(15);
                        modules.Text = rdr.GetString(16);
                        ai.Text = rdr.GetString(19);
                        cities.Text = rdr.GetString(8);
                        temp = true;
                    }
                    if (temp == false)
                    {
                        MessageBox.Show("not found");
                        this.Hide();
                        VendorForm p =new VendorForm();
                        p.Show();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally { mySqlConnection.Close(); }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            int no = int.Parse(ids.Text);
            string user = name.Text;
            string software = sname.Text;
            string website = cwebsite.Text;
            string type = tos.Text;
            string description = desc.Text;
            string fservice = fs.Text;
            int establishment = int.Parse(establish.Text);
            string country = lc.Text;
            string cnumber = contact.Text;
            string addre = address.Text;
            string numofemploy = noe.Text;
            string cl = cloud.Text;
            string doc = dta.Text;
            string serv = service.Text;
            string date = ldd.Text;
            string review = lrd.Text;
            string barea = area.Text;
            string module = modules.Text;
            string additional = ai.Text;
            string lcity = cities.Text;

            string mysqlcon = "server=127.0.0.1;user=root;database=mysql;password=";
            MySqlConnection mySqlConnection = new MySqlConnection(mysqlcon);
            mySqlConnection.Open();
            
            try
            {
                if (string.IsNullOrEmpty(name.Text.Trim()))
                {
                    user = null;
                }
                if (string.IsNullOrEmpty(sname.Text.Trim()))
                {
                    software = null;
                }
                if (string.IsNullOrEmpty(cwebsite.Text.Trim()))
                {
                    website = null;
                }
                if (string.IsNullOrEmpty(tos.Text.Trim()))
                {
                    type = null;
                }
                if (string.IsNullOrEmpty(address.Text.Trim()))
                {
                    addre = null;
                }
                if (string.IsNullOrEmpty(desc.Text.Trim()))
                {
                    description = null;
                }
                if (string.IsNullOrEmpty(fs.Text.Trim()))
                {
                    fservice = null;
                }
                if (string.IsNullOrEmpty(establish.Text.Trim()))
                {
                    establishment = 0;
                }
                if (string.IsNullOrEmpty(lc.Text.Trim()))
                {
                    country = null;
                }
                if (string.IsNullOrEmpty(contact.Text.Trim()))
                {
                    cnumber = null;
                }
                if (string.IsNullOrEmpty(noe.Text.Trim()))
                {
                    numofemploy = null;
                }
                if (string.IsNullOrEmpty(cloud.Text.Trim()))
                {
                    cl = null;
                }
                if (string.IsNullOrEmpty(dta.Text.Trim()))
                {
                    doc = null;
                }
                if (string.IsNullOrEmpty(service.Text.Trim()))
                {
                    serv = null;
                }
                if (string.IsNullOrEmpty(ldd.Text.Trim()))
                {
                    date = null;
                }
                if (string.IsNullOrEmpty(lrd.Text.Trim()))
                {
                    review = null;
                }
                if (string.IsNullOrEmpty(area.Text.Trim()))
                {
                    barea = null;
                }
                if (string.IsNullOrEmpty(modules.Text.Trim()))
                {
                    module = null;
                }
                if (string.IsNullOrEmpty(ai.Text.Trim()))
                {
                    additional = null;
                }
                if (string.IsNullOrEmpty(cities.Text.Trim()))
                {
                    lcity = null;
                }
                
                    string querys = "UPDATE vendorinformation SET `Company Name` = '" + user + "', `Software Name` = '" + software + "',`Company Website`='" + website + "', `Type of Software`='" + type + "',`Description`='" + description + "', `Company Established` = '"+establishment+"' , `Location Cities` = '" + lcity+ "', `Contact Telephone No.` = '" + cnumber+ "', `address` = '" + addre+ "', `No. of Employees` = '" + numofemploy+ "', `Internal Professional Services` = '" + serv+ "', `Last Demo date` = '" + date+ "', `Last Reviewed Date` = '" + review+ "', `Business Areas` = '" + barea+ "', `Modules` = '" + module+ "', `Financial Services Client Types` = '" + fservice+ "', `Cloud` = '" + cl+ "', `Additional Information` = '" + additional+ "', `Document to attach?` = '" + doc+ "'  WHERE refno = '" + no+ "'";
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

                            popup.ContentText = "A Vendor has been modified!";
                            popup.ContentColor = Color.White;
                            popup.ContentFont = new Font("Century Gothic", 12);
                            popup.Popup();
                            this.Hide();
                            VendorForm f = new VendorForm();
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

        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void sname_TextChanged(object sender, EventArgs e)
        {

        }

        private void modify_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string mysqlcon = "server=127.0.0.1;user=root;database=mysql;password=";
            MySqlConnection mySqlConnection = new MySqlConnection(mysqlcon);
            mySqlConnection.Open();

            int id = int.Parse(ids.Text);
            try
            {
                string query = "Delete from vendorinformation where refno = '" + id + "'";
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

                        popup.ContentText = "A Vendor has been deleted!";
                        popup.ContentColor = Color.White;
                        popup.ContentFont = new Font("Century Gothic", 12);
                        popup.Popup();
                        this.Hide();
                        VendorForm f = new VendorForm();
                        f.Show();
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
    }
}
