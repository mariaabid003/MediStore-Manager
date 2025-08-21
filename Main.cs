using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmacyManagement99
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Prescription pn = new Prescription();
            pn.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Pharmacy py = new Pharmacy();
            py.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Patient pt = new Patient();
            pt.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Doctor dr = new Doctor();
            dr.Show();
        }
    }
}
