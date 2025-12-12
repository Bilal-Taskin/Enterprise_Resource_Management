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
using System.Data.SqlClient;
using DevExpress.XtraEditors.Filtering.Templates;

namespace Enterprise_Resource_Management.FormPages
{
    public partial class SignUpPage : DevExpress.XtraEditors.XtraForm
    {


        public SignUpPage()
        {
            InitializeComponent();
        }
        private int calculateAge()
        {

            int age = DateTime.Now.Year - dateTimePickerDateOfBirth.Value.Year;
            return age;

        }
        public string determineGender()
        {
            if (radioButtonFemale.Checked)
                return radioButtonFemale.Text;

            else
                return radioButtonMale.Text;


        }

        public void emptyTextBoxes()
        {
            textBoxSuUserName.Text = "";
            textBoxSuSurname.Text = "";
            textBoxSuName.Text = "";
            textBoxSuPassword.Text = "";
            textBoxSuPasswordVerify.Text = "";
            dateTimePickerDateOfBirth.Value = dateTimePickerDateOfBirth.MinDate;
            radioButtonFemale.Checked = true;
            textBoxSuEmail.Text = "";
            textBoxSuPhoneNumber.Text = "";
            comboBoxStatusName.SelectedIndex = -1;
        }

        private void pictureBoxSuCancel_Click(object sender, EventArgs e)
        {
            LoginSignUp logSign = new LoginSignUp();
            this.Hide();
            logSign.ShowDialog();

        }

        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");

        private void btnSuConfirm_Click(object sender, EventArgs e)
        {
            try
            {
                //bütün alanların doluluğu kontrol edilir
                if (textBoxSuName.Text != "" && textBoxSuSurname.Text != "" && textBoxSuUserName.Text != "" && textBoxSuPassword.Text != "" && textBoxSuPasswordVerify.Text != "" && textBoxSuEmail.Text != "" && textBoxSuPhoneNumber.Text != "")
                {

                    //şifrelerin eşlemesi kontrol edilir
                    if (!string.IsNullOrWhiteSpace(textBoxSuPassword.Text) && !string.IsNullOrWhiteSpace(textBoxSuPasswordVerify.Text) && textBoxSuPassword.Text.ToLower() == textBoxSuPasswordVerify.Text.ToLower())
                    {
                        cnt.Open();

                        SqlCommand checker = new SqlCommand("Select COUNT(*) from Tbl_Employees where  employeName = @employeName AND employeSurname = @employeSurname", cnt);


                        checker.Parameters.AddWithValue("@employeName", textBoxSuName.Text.ToLower());
                        checker.Parameters.AddWithValue("@employeSurname", textBoxSuSurname.Text.ToLower());

                        int isThere = (int)checker.ExecuteScalar();


                        //kayıtın databasde önceden olup olmadığına bakılır
                        if (isThere == 0)
                        {

                            SqlCommand checker2 = new SqlCommand("Select COUNT(*) from Tbl_Employees where employeUserName = @employeUserName ", cnt);
                            checker2.Parameters.AddWithValue("@employeUserName", textBoxSuUserName.Text.ToLower());

                            int userNameChecker = (int)checker2.ExecuteScalar();


                            if (userNameChecker == 0)
                            {


                                SqlCommand checkPasword = new SqlCommand("Select COUNT(*) from Tbl_ManagerPassword where  password = @password ", cnt);
                                checkPasword.Parameters.AddWithValue("@password", textBoxSuPassword.Text);
                                int isTherePassword = (int)checkPasword.ExecuteScalar();


                                if (comboBoxStatusName.SelectedIndex != 1)
                                {

                                    SqlCommand record = new SqlCommand("insert into Tbl_Employees (employeName, employeSurname, employeUserName, employeAge, employeGender, employeDateOfBirth, employeePassword, employePhoneNumber, employeMail, employeeStatusId, employeeSalary) values (@employeName,@employeSurname,@employeUserName, @employeAge, @employeGender,@employeDateOfBirth, @employeePassword, @employePhoneNumber, @employeMail, @employeeStatusId, @employeeSalary)", cnt);


                                    record.Parameters.AddWithValue("@employeName", textBoxSuName.Text.ToLower());
                                    record.Parameters.AddWithValue("@employeSurname", textBoxSuSurname.Text.ToLower());
                                    record.Parameters.AddWithValue("@employeUserName", textBoxSuUserName.Text.ToLower());
                                    record.Parameters.AddWithValue("@employeAge", calculateAge());
                                    record.Parameters.AddWithValue("@employeGender", determineGender());
                                    record.Parameters.AddWithValue("@employeDateOfBirth", dateTimePickerDateOfBirth.Value);
                                    record.Parameters.AddWithValue("@employeePassword", textBoxSuPassword.Text.ToLower());
                                    record.Parameters.AddWithValue("@employePhoneNumber", textBoxSuPhoneNumber.Text);
                                    record.Parameters.AddWithValue("@employeMail", textBoxSuEmail.Text);
                                    record.Parameters.AddWithValue("@employeeStatusId", comboBoxStatusName.SelectedIndex + 1);
                                    record.Parameters.AddWithValue("@employeeSalary",0);

                                    record.ExecuteNonQuery();




                                    MessageBox.Show("Sign up is complated");
                                    emptyTextBoxes();
                                    cnt.Close();


                                }
                                else if (comboBoxStatusName.SelectedIndex == 1 && isTherePassword == 1)
                                {

                                    SqlCommand record = new SqlCommand("insert into Tbl_Employees (employeeSalary ,employeName, employeSurname, employeUserName, employeAge, employeGender, employeDateOfBirth, employeePassword, employePhoneNumber, employeMail, employeeStatusId) values (0 ,@employeName,@employeSurname,@employeUserName, @employeAge, @employeGender,@employeDateOfBirth, @employeePassword, @employePhoneNumber, @employeMail, @employeeStatusId)", cnt);


                                    record.Parameters.AddWithValue("@employeName", textBoxSuName.Text.ToLower());
                                    record.Parameters.AddWithValue("@employeSurname", textBoxSuSurname.Text.ToLower());
                                    record.Parameters.AddWithValue("@employeUserName", textBoxSuUserName.Text.ToLower());
                                    record.Parameters.AddWithValue("@employeAge", calculateAge());
                                    record.Parameters.AddWithValue("@employeGender", determineGender());
                                    record.Parameters.AddWithValue("@employeDateOfBirth", dateTimePickerDateOfBirth.Value);
                                    record.Parameters.AddWithValue("@employeePassword", textBoxSuPassword.Text.ToLower());
                                    record.Parameters.AddWithValue("@employePhoneNumber", textBoxSuPhoneNumber.Text);
                                    record.Parameters.AddWithValue("@employeMail", textBoxSuEmail.Text);
                                    record.Parameters.AddWithValue("@employeeStatusId", comboBoxStatusName.SelectedIndex + 1);
                                    

                                    record.ExecuteNonQuery();




                                    MessageBox.Show("Sign up is complated");

                                    SqlCommand deletePAssword = new SqlCommand("Delete from Tbl_ManagerPassword where password = @password", cnt);
                                    deletePAssword.Parameters.AddWithValue("@password", textBoxSuPassword.Text);
                                    deletePAssword.ExecuteNonQuery();

                                    emptyTextBoxes();

                                    cnt.Close();

                                }
                                else if (comboBoxStatusName.SelectedIndex == 1 && isTherePassword == 0)
                                {
                                    MessageBox.Show("Menajer kaydı için uyumsuz şifre");
                                    cnt.Close();
                                    textBoxSuPasswordVerify.Text = "";
                                    textBoxSuPassword.Text = "";
                                }







                            }




                            else //kullanılamayıcak kullanıcı adı için kullanılır
                            {
                                MessageBox.Show("This username is used by another user.");
                                textBoxSuUserName.Text = "";
                                textBoxSuUserName.Focus();
                                cnt.Close();

                            }




                        }


                        else
                        { //var olan hesap için kullanılılır
                            MessageBox.Show("Your account already exist");
                            emptyTextBoxes();
                            cnt.Close();


                        }
                    }
                    else //eşleşmeyen şifreler için kullanılır
                    {
                        MessageBox.Show("Passwords can't matched, try again.");
                        textBoxSuPassword.Text = "";
                        textBoxSuPasswordVerify.Text = "";
                        textBoxSuPassword.Focus();
                        cnt.Close();

                    }

                }
                else //doldurulmamış texboxlar için kullanılır
                {
                    MessageBox.Show("Please fill all of the fields");
                    this.Show();
                    cnt.Close();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata meydana geldi", ex.Message);
            }

            cnt.Close();
            }







        private void SignUpPage_Load(object sender, EventArgs e)
        {
            cnt.Open();

            SqlCommand status = new SqlCommand("select statusName from Tbl_EmployeeStatus ", cnt);
            SqlDataReader read1 = status.ExecuteReader();


            comboBoxStatusName.Items.Clear();


            while (read1.Read())
            {

                var item = read1["statusName"].ToString();

                if (!string.IsNullOrWhiteSpace(item))
                {

                    comboBoxStatusName.Items.Add(item);

                }
            }
            read1.Close();
            cnt.Close();
        }
    }
}