using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ArshadWindowForm
{
    public partial class mod : Form
    {
        public mod()
        {
            InitializeComponent();
        }

        private void mod_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            int ids = int.Parse(id.Text);
            modify m = new modify(ids);
            m.Show();
        }
    }
}
