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
using DevExpress.Pdf.Native.BouncyCastle.Asn1.Ocsp;
using DevExpress.Pdf.Native.BouncyCastle.Utilities.Collections;

namespace Enterprise_Resource_Management.FormPages
{
	public partial class AddMeetNotes: DevExpress.XtraEditors.XtraForm
	{
        int id;
        public AddMeetNotes(int selectedId)
		{
            InitializeComponent();
            id = selectedId;
		}

        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");
        private void btnNoteConfirm_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBoxMeetNote.Text)) {
                
                DialogResult resualt = MessageBox.Show("Toplantı tamamlama işlemini  onaylıyor musun", "Onaylama", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resualt == DialogResult.Yes)
                {
                    cnt.Open();

                    using (SqlCommand request1 = new SqlCommand("UPDATE Tbl_MeetInfos SET meetNotes = @meetNotes, meetSituation = 1 WHERE meetId = @meetId", cnt))
                    {

                        request1.Parameters.AddWithValue("@meetNotes", textBoxMeetNote.Text);
                        request1.Parameters.AddWithValue("@meetId", id);
                        request1.ExecuteNonQuery();

                        
                    }

                    cnt.Close();
                    MessageBox.Show("Topnatı tamamlandı");
                    this.Close();
                    ComplateMeetUserControl complate = new ComplateMeetUserControl();
                    complate.btnCopmlate.Enabled = false;
                    complate.btnDelay.Enabled = false;
                    complate.btnDelete.Enabled = false;
  
                }
                else
                {
                    MessageBox.Show("Not eklenmedi");
                    this.Close();
                }
        }
            else
            {
                MessageBox.Show("Lütfen not ekleyini");
            } 
        }
    }
}