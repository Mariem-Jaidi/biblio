using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace biblio
{
    public partial class ph2 : Form
    {
        public ph2()
        {
            InitializeComponent();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            // Navigate back to the next2 form
            next2 nextForm = new next2();
            nextForm.Show();
            this.Close();
        }
    }
}
