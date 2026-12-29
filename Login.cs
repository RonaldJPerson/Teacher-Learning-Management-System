using System;
using System.Windows.Forms;

namespace Assignemt_4._3
{
    public partial class Form1Login : Form
    {
        public Form1Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            using (var lms = new LMS())
            {
                Hide();
                lms.ShowDialog(this);
                Close();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
