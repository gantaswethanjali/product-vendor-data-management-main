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
    public partial class productmod : Form
    {
        public productmod()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            int ids = int.Parse(id.Text);
            productModify m = new productModify(ids);
            m.Show();
        }
    }
}
