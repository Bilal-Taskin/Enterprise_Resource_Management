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
using DevExpress.Xpo.DB.Helpers;
using DevExpress.XtraEditors.Filtering.Templates;

namespace Enterprise_Resource_Management.FormPages
{
    public partial class CreateMeet : DevExpress.XtraEditors.XtraForm
    {
        public CreateMeet()
        {
            InitializeComponent();
        }


        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");




        private void CreateMeet_Load(object sender, EventArgs e)
        {
            dateNavigatorCalender.EditValue = DateTime.Now;

            dateTimePickerCreateMeet.MinDate = DateTime.Now;
            dateTimePickerCreateMeet.Value = DateTime.Now;

            cnt.Open();

            SqlCommand rooms = new SqlCommand("select roomName from Tbl_MeetRooms ", cnt);
            SqlDataReader read1 = rooms.ExecuteReader();


            comboBoxMeetRoom.Items.Clear();


            while (read1.Read())
            {

                var item = read1["roomName"].ToString();

                if (!string.IsNullOrWhiteSpace(item))
                {

                    comboBoxMeetRoom.Items.Add(item);

                }
            }
            read1.Close();


            SqlCommand meetOwner = new SqlCommand("select employeName from Tbl_Employees where employeeStatusId = 2", cnt);
            SqlDataReader read2 = meetOwner.ExecuteReader();


            comboBoxWhoCreateMeet.Items.Clear();


            while (read2.Read())
            {

                var item = read2["employeName"].ToString();

                if (!string.IsNullOrWhiteSpace(item))
                {

                    comboBoxWhoCreateMeet.Items.Add(item);

                }
            }
            read2.Close();


            SqlCommand command = new SqlCommand("select employeName from Tbl_Employees where employeeStatusId = 1", cnt);

            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                var name = reader["employeName"].ToString();
                if (!string.IsNullOrWhiteSpace(name))
                {
                    checkedListBoxMeetParticipant.Items.Add(name);
                }
            }

            reader.Close();
            cnt.Close();
        }

        private void btnCreateMeet_Click(object sender, EventArgs e)
        {
            try
            {

            if (checkedListBoxMeetParticipant.SelectedIndex != -1 && !string.IsNullOrWhiteSpace(textBoxCreateMeetDescription.Text) && !string.IsNullOrWhiteSpace(textBoxBaşlık.Text) && comboBoxMeetRoom.SelectedIndex != -1 && comboBoxWhoCreateMeet.SelectedIndex != -1)
            {
                cnt.Open();

                SqlCommand checker = new SqlCommand("Select COUNT(*) from Tbl_MeetInfos where  meetDate = @meetDate", cnt);

                DateTime selected = dateTimePickerCreateMeet.Value;
                selected = new DateTime(selected.Year, selected.Month, selected.Day, selected.Hour, selected.Minute, 0, 0); // milisaniyeyi sıfırlar

                checker.Parameters.AddWithValue("@meetDate", selected);

                int isThere = (int)checker.ExecuteScalar();

                //databasdeki fatura isimlerinin benzersiz olmasını sağlamak

                if (isThere == 0)
                {



                    string query = @"
                        INSERT INTO Tbl_MeetInfos 
                        (meetDate, meetCaption, meetDescription, meetOwner, meetParticipant, meetSituation, meetCreateDate, meetRoomId)
                        SELECT 
                        @meetDate, 
                        @meetCaption, 
                        @meetDescription, 
                        @meetOwner, 
                        @meetParticipant, 
                        @meetSituation, 
                        @meetCreateDate,
                        c.roomId
                        FROM Tbl_MeetRooms c 
                        WHERE c.roomName = @roomName";


                    SqlCommand request = new SqlCommand(query, cnt);

                    DateTime selected2 = dateTimePickerCreateMeet.Value;
                    selected2 = new DateTime(selected.Year, selected.Month, selected.Day, selected.Hour, selected.Minute, 0, 0);

                    request.Parameters.AddWithValue("@meetDate", selected2);
                    request.Parameters.AddWithValue("@roomName", comboBoxMeetRoom.SelectedItem);
                    request.Parameters.AddWithValue("@meetDescription", textBoxCreateMeetDescription.Text);
                    request.Parameters.AddWithValue("@meetOwner", comboBoxWhoCreateMeet.SelectedItem);
                    request.Parameters.AddWithValue("@meetSituation", 2);
                    request.Parameters.AddWithValue("@meetCaption", textBoxBaşlık.Text);
                    request.Parameters.AddWithValue("@meetCreateDate", DateTime.Now);

                    string selectedParticipants = string.Join(", ", checkedListBoxMeetParticipant.CheckedItems.Cast<object>());
                    request.Parameters.AddWithValue("@meetParticipant", selectedParticipants);


                    request.ExecuteNonQuery();
                    cnt.Close();
                    MessageBox.Show("Toplantı oluşturma başarılı");
                        
                        textBoxBaşlık.Text = "";
                        textBoxCreateMeetDescription.Text = "";
                        dateTimePickerCreateMeet.Value = DateTime.Now;
                        for (int i = 0; i < checkedListBoxMeetParticipant.Items.Count; i++)
                        {
                            checkedListBoxMeetParticipant.SetItemChecked(i, false);
                        }

                    }
                else
                {
                    MessageBox.Show("İlgili tarihite zaten bir toplantı mevcut");
                    dateTimePickerCreateMeet.Value = dateTimePickerCreateMeet.MinDate;
                    cnt.Close();
                }
            }
            else
            {
                MessageBox.Show("Please fill all of the areas");
                cnt.Close();
            }
                }


            catch
            {
                MessageBox.Show("Lütfen tekrar deneyiniz");
            }



        }

        private void btnAddRoom_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBoxNewRoom.Text))
            {
                cnt.Open();
                SqlCommand checker = new SqlCommand("Select COUNT(*) from Tbl_MeetRooms  where  roomName = @roomName", cnt);
                checker.Parameters.AddWithValue("@roomName", textBoxNewRoom.Text);
                int isThere = (int)checker.ExecuteScalar();

                //databasdeki fatura isimlerinin benzersiz olmasını sağlamak

                if (isThere == 0)
                {

                    SqlCommand request = new SqlCommand("insert into Tbl_MeetRooms (roomName) select @roomName", cnt);
                    request.Parameters.AddWithValue("@roomName", textBoxNewRoom.Text);
                    request.ExecuteNonQuery();
                    cnt.Close();
                    MessageBox.Show("Yeni oda kaydedildi");
                }
                else
                {
                    MessageBox.Show("İsmini girmiş olduğunuz oda zaten kayıtlı");
                    textBoxNewRoom.Text = "";
                }
            }
            else
            {
                MessageBox.Show("Oda adının giriniz");
            }

        }
    }
}