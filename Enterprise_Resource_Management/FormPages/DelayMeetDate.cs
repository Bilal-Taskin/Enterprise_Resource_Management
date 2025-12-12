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
using DevExpress.Internal.WinApi.Windows.UI.Notifications;
using DevExpress.XtraScheduler.Native;

namespace Enterprise_Resource_Management.FormPages
{
    public partial class DelayMeetDate : DevExpress.XtraEditors.XtraForm
    {
        int id;
        public DelayMeetDate(int selectedId) //hangi id li toplantının erteleneceği belirlenir
        {
            InitializeComponent();
            id = selectedId;
        }
        
        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");
        
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            
           string query = "UPDATE Tbl_MeetInfos SET meetDate = @yeniTarih WHERE meetId = @id";
            cnt.Open();

            
            //toplantı olan bir tairhe ertelemeyi engellemek için
            
            SqlCommand checker = new SqlCommand("Select COUNT(*) from Tbl_MeetInfos where  meetDate = @meetDate", cnt);

            DateTime selectedDate1 = dateTimePickerDelay.Value;
            selectedDate1 = new DateTime(selectedDate1.Year, selectedDate1.Month, selectedDate1.Day, selectedDate1.Hour, selectedDate1.Minute, 0, 0); // milisaniyeyi sıfırlar
            checker.Parameters.AddWithValue("@meetDate", selectedDate1);


            int isThere = (int)checker.ExecuteScalar();


            // aynı tarihte toplantı yok ise
            if (isThere == 0)
            {

                DialogResult resualt = MessageBox.Show("Erteleme işlemini onaylıyor musun", "Onaylama", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resualt == DialogResult.Yes)
                {
                   

                    SqlCommand request = new SqlCommand(query, cnt);

                    DateTime selectedDate2 = dateTimePickerDelay.Value;
                    selectedDate2 = new DateTime(selectedDate2.Year, selectedDate2.Month, selectedDate2.Day, selectedDate2.Hour, selectedDate2.Minute, 0, 0);

                    request.Parameters.AddWithValue("@yeniTarih", selectedDate2);
                    request.Parameters.AddWithValue("@id", Convert.ToInt32(id));
                    request.ExecuteNonQuery();

                    cnt.Close();
                    MessageBox.Show("Erteleme işlemi başarılı");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Erteleme işlemi iptal");
                    this.Close();
                    cnt.Close();
                }
            }
            else
            {
                MessageBox.Show("İlgili tarih ve saatte toplantı mevcut");
                dateTimePickerDelay.Value = dateTimePickerDelay.MinDate;
                cnt.Close();
            }



        }
    }
}