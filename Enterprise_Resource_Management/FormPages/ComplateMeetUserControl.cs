using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.Data.SqlClient;
using DevExpress.XtraScheduler.Native;

namespace Enterprise_Resource_Management.FormPages
{
    public partial class ComplateMeetUserControl : DevExpress.XtraEditors.XtraUserControl
    {
        
        public ComplateMeetUserControl()
        {
            InitializeComponent();
            
        }
        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult resualt = MessageBox.Show("Silme işlemini onaylıyor musun", "Onaylama", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (resualt == DialogResult.Yes)
            {
                string query = "delete from Tbl_MeetInfos where meetDate=@meetDate";

                cnt.Open();
                SqlCommand request = new SqlCommand(query, cnt);

                request.Parameters.AddWithValue("@meetDate", dateTimePickerMeetDate.Value);

                
                request.ExecuteNonQuery();
                cnt.Close();

                MessageBox.Show("Silme işlemi başarılı");
                this.Hide();
            }
            else
            {
                MessageBox.Show("Silme işlemi iptal");
            }
        }

        private void btnDelay_Click(object sender, EventArgs e)
        {
            int selecteID  = (int)numericUpDownMeetId.Value;
            DelayMeetDate chooseDate = new DelayMeetDate(selecteID);

            chooseDate.dateTimePickerDelay.MinDate = DateTime.Now;
            chooseDate.dateTimePickerDelay.Value = DateTime.Now;
            
            
            
            chooseDate.ShowDialog();
            



        }

        private void btnCopmlate_Click(object sender, EventArgs e)
        {
            int selecteID = (int)numericUpDownMeetId.Value;
            AddMeetNotes note = new AddMeetNotes(selecteID);
            note.ShowDialog();
        }

       
    }
}
