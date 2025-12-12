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
using System.Drawing.Drawing2D;
using System.Data.SqlClient;

namespace Enterprise_Resource_Management.FormPages
{
	public partial class LoginPage: DevExpress.XtraEditors.XtraForm
	{

        bool m = false; //password hidden or not
        public LoginPage()
		{
            InitializeComponent();
		}

        private void textBoxUserName_Click(object sender, EventArgs e)
        {
            this.textBoxLiUserName.Text = "";
            
        }

        private void textBoxPAssword_Click(object sender, EventArgs e)
        {
            this.textBoxLiPAssword.Text = "";
        }
    
        private void label1_Click(object sender, EventArgs e)
        {
            SignUpPage signUp = new SignUpPage();
            this.Hide();
            signUp.ShowDialog();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            LoginSignUp LogSıgn = new LoginSignUp();
            this.Hide();
            LogSıgn.ShowDialog();
        }
        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");
        private void btnLogIn_Click(object sender, EventArgs e)
        {
           if(!string.IsNullOrWhiteSpace(textBoxLiPAssword.Text) && textBoxLiUserName.Text!="User Name" && textBoxLiPAssword.Text!="Password" && !string.IsNullOrWhiteSpace(textBoxLiUserName.Text)) { 
            
                cnt.Open();
            
            SqlCommand checker = new SqlCommand("Select COUNT(*) from Tbl_Employees where employeUserName = @employeUserName AND employeePassword = @employeePassword", cnt);

            checker.Parameters.AddWithValue("@employeUserName", textBoxLiUserName.Text.ToLower());
            checker.Parameters.AddWithValue("@employeePassword", textBoxLiPAssword.Text.ToLower());

            int isThere = (int)checker.ExecuteScalar();

            
            SqlCommand statusId = new SqlCommand("select employeeId ,employeeStatusId from Tbl_Employees where employeUserName = @employeUserName",cnt);
            
            statusId.Parameters.AddWithValue("@employeUserName", textBoxLiUserName.Text.ToLower());
            
            SqlDataReader read = statusId.ExecuteReader();
            
            read.Read();
            int status = Convert.ToInt32(read["employeeStatusId"]);
            int Id = Convert.ToInt32(read["employeeId"]);//kullanıcının id'sini alma
            read.Close();

            if (isThere == 1 && status == 2)
            {
                MainPage1 mainpg = new MainPage1();
                this.Hide();
                mainpg.ShowDialog();
            }
            else if(isThere == 1 && status != 2)
            {
                EmployeerMainPage employee = new EmployeerMainPage(Id);
                this.Hide();
                employee.ShowDialog();
            }
            else { 
                MessageBox.Show("Wrong user name or password");

                cnt.Close();
            }
            }
            else
            {
                MessageBox.Show("Please fill the areas");

                cnt.Close();
            }

        }
    }
}