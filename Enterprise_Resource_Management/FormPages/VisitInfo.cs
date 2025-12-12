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
using System.Reflection;
using DevExpress.Pdf.Native.BouncyCastle.Asn1.Cms;

namespace Enterprise_Resource_Management.FormPages
{
    public partial class VisitInfo : DevExpress.XtraEditors.XtraForm
    {
        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");
        public VisitInfo()
        {
            InitializeComponent();
        }

        public void LoadGridView()
        {
            cnt.Open();
            SqlCommand query = new SqlCommand("Select  v.visitorName ,v.visitaDate, v.visitHour, b.businessName, b.businessManager  from  Tbl_VisitInfo v Inner join Tbl_BusinessesInThePlaza b on b.businessId = v.visitBussinesId ORDER BY v.visitaDate DESC, v.visitHour DESC ", cnt);
            SqlDataAdapter adptr = new SqlDataAdapter(query);
            DataTable tbl = new DataTable();
            adptr.Fill(tbl);
            dataGridViewVisitRecords.DataSource = tbl;

            cnt.Close();
        }

        private void VisitInfo_Load(object sender, EventArgs e)
        {
            cnt.Open();

            SqlCommand instutiton = new SqlCommand("select businessName from Tbl_BusinessesInThePlaza ", cnt);
            SqlDataReader read1 = instutiton.ExecuteReader();


            comboBoxInstutitonName.Items.Clear();


            while (read1.Read())
            {

                var item = read1["businessName"].ToString();

                if (!string.IsNullOrWhiteSpace(item))
                {

                    comboBoxInstutitonName.Items.Add(item);

                }
            }
            read1.Close();
            cnt.Close();




            LoadGridView();

        }



        private void comboBoxInstutitonName_SelectedIndexChanged(object sender, EventArgs e)
        {

            try
            {
                if (cnt.State != ConnectionState.Open)
                {
                     cnt.Open();
                }
                  
             
                SqlCommand requestRead = new SqlCommand("select businessVisitStart, businessVisitEnd from Tbl_BusinessesInThePlaza where businessName=@businessName", cnt);
            string InstutitonName = comboBoxInstutitonName.Text;
            requestRead.Parameters.AddWithValue("@businessName", InstutitonName);

            if (!string.IsNullOrWhiteSpace(InstutitonName))
            {
                SqlDataReader read = requestRead.ExecuteReader();

                read.Read();
                TimeSpan visitStarted = (TimeSpan)read["businessVisitStart"];
                TimeSpan visitEnded = (TimeSpan)read["businessVisitEnd"];
                read.Close();
                DateTime visitStart = DateTime.Today.Add(visitStarted);
                DateTime visitEnd = DateTime.Today.Add(visitEnded);


                dateTimePickerMeetHour.Value = DateTime.Now;
                dateTimePickerEndTime.Value = visitEnd;
                dateTimePickerStartTime.Value = visitStart;

                cnt.Close();
            }

            cnt.Close();

        }
            catch (Exception ex)
            {
                MessageBox.Show("Hata meydana geldi", ex.Message);
            }



}

        private void bntVisitAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(textBoxVisitorName.Text) && comboBoxInstutitonName.SelectedIndex != -1)
            {
                cnt.Open();

                SqlCommand checker = new SqlCommand("SELECT COUNT(*) FROM Tbl_VisitInfo v INNER JOIN Tbl_BusinessesInThePlaza b ON v.visitBussinesId = b.businessId WHERE v.visitHour = @visitHour AND b.businessName = @businessName", cnt);
                TimeSpan rawTime = dateTimePickerMeetHour.Value.TimeOfDay;

                //Milisaniyeyi sıfırla
                TimeSpan onlyHourMinute2 = new TimeSpan(rawTime.Hours, rawTime.Minutes, 0);
                checker.Parameters.AddWithValue("@visitHour", onlyHourMinute2);
                checker.Parameters.AddWithValue("@businessName", comboBoxInstutitonName.SelectedItem);


                int isThere = (int)checker.ExecuteScalar();

                if (isThere == 0)
                {



                    SqlCommand requestRead = new SqlCommand("select businessVisitStart, businessVisitEnd from Tbl_BusinessesInThePlaza where businessName=@businessName", cnt);
                    requestRead.Parameters.AddWithValue("@businessName", comboBoxInstutitonName.SelectedItem);

                    //burada yapılanlar sadece databasde ile uı arasındaki veri tipi uyumsuluğunu engellemek için
                    SqlDataReader read = requestRead.ExecuteReader();
                    read.Read();
                    TimeSpan visitStarted = (TimeSpan)read["businessVisitStart"];
                    TimeSpan visitEnded = (TimeSpan)read["businessVisitEnd"];
                    read.Close();
                    DateTime visitStart = DateTime.Today.Add(visitStarted);
                    DateTime visitEnd = DateTime.Today.Add(visitEnded);
                    

                    if (DateTime.Now >= visitStart && DateTime.Now <= visitEnd)
                    {
                        string queryAddition = "insert into Tbl_VisitInfo (visitorName, visitaDate,  visitHour, visitBussinesId)  select @visitorName,@visitaDate,@visitHour, b.businessId from Tbl_BusinessesInThePlaza b where b.businessName = @businessName";

                        SqlCommand addVisit = new SqlCommand(queryAddition, cnt);

                        //Sadece saat ve dakika kısmını al, saniye ve tarih gereksizse bugünün tarihi ile birleştir
                        DateTime nowMinuteHour = DateTime.Now;

                        DateTime onlyHourMinute = DateTime.Today.AddHours(nowMinuteHour.Hour).AddMinutes(nowMinuteHour.Minute);

                        DateTime onlyDate = DateTime.Today;

                        addVisit.Parameters.AddWithValue("@visitorName", textBoxVisitorName.Text);
                        addVisit.Parameters.AddWithValue("@visitaDate", onlyDate);
                        addVisit.Parameters.AddWithValue("@visitHour", onlyHourMinute);
                        addVisit.Parameters.AddWithValue("@businessName", comboBoxInstutitonName.Text);

                        addVisit.ExecuteNonQuery();
                        
                        MessageBox.Show("Ziyaretiniz başarıyla oluşturuldu", "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        Clean();
                        cnt.Close();

                            LoadGridView();


                    }
                    else
                    {
                        MessageBox.Show("Şu an ilgili kurumun ziyaret saatleri aralığında değiliz");
                        Clean();
                        cnt.Close();
                    }

                  
                }
                else
                {
                    MessageBox.Show("Bu saate ilgili kurumda başka bir ziyaret mevcut Lütfen birazdan tekrar deneyin");
                    Clean();
                    cnt.Close();
                }
                
            }

            else
            {
                MessageBox.Show("Lütfen ilgili alanları doldurun");
                Clean();
                cnt.Close();
            }
            }


            catch (Exception ex)
            {
                MessageBox.Show("Hata meydana geldi", ex.Message);
            }
        }




        private void Clean()
        {
            textBoxVisitorName.Text = "";
            dateTimePickerMeetHour.Value = DateTime.Today;
            dateTimePickerStartTime.Value = DateTime.Today;
            dateTimePickerEndTime.Value = DateTime.Today;
            comboBoxInstutitonName.SelectedIndex = -1;
        }
    }
}




