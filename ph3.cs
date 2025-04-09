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
    public partial class ph3 : Form
    {
        public ph3()
        {
            InitializeComponent();
        }

        private void ph3_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            next2 nextForm = new next2();
            nextForm.Show();
            this.Hide();
        }
    }
}
