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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Tulpep.NotificationWindow;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Net;
using System.Net.Mail;


namespace ArshadWindowForm
{

    public partial class Add : Form
    {

        public Add()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int establishment;
            bool n = int.TryParse(establish.Text,out establishment);
            string user = name.Text;
            string software = sname.Text;
            string website = cwebsite.Text;
            string type = tos.Text;
            string description = desc.Text;
            string fservice = fs.Text;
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
                    errorProvider1.SetError(name, "name is required");
                    return;
                }
                else if (string.IsNullOrEmpty(sname.Text.Trim()))
                {
                    errorProvider2.SetError(sname, "Software Name is required");
                    return;
                }
                else if (string.IsNullOrEmpty(cwebsite.Text.Trim()))
                {
                    errorProvider3.SetError(cwebsite, "Website is required");
                    return;
                }
                else if (string.IsNullOrEmpty(tos.Text.Trim()))
                {
                    errorProvider4.SetError(tos, "contact is required");
                    return;
                }
                else if (string.IsNullOrEmpty(address.Text.Trim()))
                {
                    errorProvider5.SetError(address, "address is required");
                    return;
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
                else if (n == true)
                {
                    establishment = int.Parse(establish.Text);
                }
                else
                {
                    errorProvider2.SetError(establish, "Please enter only numeric values");
                    return;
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
                
                    string query = "INSERT INTO `vendorinformation` (`RefNo`, `Company Name`, `Software Name`, `Company Website`, `Type of Software`, `Description`, `Company Established`, `Location Countries`, `Location Cities`, `Contact Telephone No.`, `Address`, `No. of Employees`, `Internal Professional Services`, `Last Demo date`, `Last Reviewed Date`, `Business Areas`, `Modules`, `Financial Services Client Types`, `Cloud`, `Additional Information`, `Document to attach?`) VALUES ('"+null+"','"+user+"','"+software+"','"+website+"','"+type+"','"+description+"','"+establishment+"','"+country+"','"+lcity+"','"+cnumber+"','"+addre+"','"+numofemploy+"','"+service+"','"+date+"','"+review+"','"+barea+"','"+module+"','"+fservice+"','"+cl+"','"+additional+"','"+doc+"')";
                    // Create a MySqlCommand object
                    using (MySqlCommand cmd = new MySqlCommand(query, mySqlConnection))
                    {
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            
                            Console.WriteLine("Row added successfully!");
                            MessageBox.Show("Row added successfully!");
                            PopupNotifier popup = new PopupNotifier();
                            popup.BodyColor = Color.FromArgb(40,167,69);
                            popup.TitleText = "Message";
                            popup.TitleColor = Color.White;
                            popup.TitleFont = new Font("Century Gothic", 12);

                            popup.ContentText = "A new Vendor has been added!";
                            popup.ContentColor = Color.White;
                            popup.ContentFont = new Font("Century Gothic", 12);
                            popup.Popup();
                            MailMessage mailMessage = new MailMessage();
                            mailMessage.From = new MailAddress("gswethanjali@gmail.com");
                            mailMessage.To.Add("swethanjaliganta1999@gmail.com");
                            mailMessage.Subject = "Data Entry";
                            mailMessage.Body = "New Vendor added";
                            SmtpClient smtpClient = new SmtpClient();
                            smtpClient.Host = "smtp.gmail.com";
                            smtpClient.Port = 587;
                            smtpClient.UseDefaultCredentials = false;
                            smtpClient.Credentials = new NetworkCredential("gswethanjali@gmail.com", "toaa khzr proh ettm");
                            smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                            smtpClient.EnableSsl = true;
                            smtpClient.Send(mailMessage);
                            this.Hide();
                            VendorForm f = new VendorForm();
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

        private void name_TextChanged(object sender, EventArgs e)
        {
         }

        private void Add_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
                    
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            mod m = new mod();
            m.Show();
        }   
    }
}
