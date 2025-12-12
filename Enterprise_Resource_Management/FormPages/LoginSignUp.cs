using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace Enterprise_Resource_Management.FormPages
{
	public partial class LoginSignUp: DevExpress.XtraEditors.XtraForm
	{
        public LoginSignUp()
		{
            InitializeComponent();
		}

        private void pCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoginPage lgnPage = new LoginPage();
            this.Hide();
            lgnPage.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SignUpPage signUp = new SignUpPage();
            this.Hide();
            signUp.ShowDialog();
        }
    }
}