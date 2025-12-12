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

namespace Enterprise_Resource_Management.FormPages
{
	public partial class AddNewInstitution: DevExpress.XtraEditors.XtraForm
	{
        public AddNewInstitution()
		{
            InitializeComponent();
		}
        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");
        private void AddNewInstitution_Load(object sender, EventArgs e)
        {
            cnt.Open();

            SqlCommand query = new SqlCommand("Select  businessId ,businessName, businessFloor, businessManager, businessVisitStart, businessVisitEnd  from Tbl_BusinessesInThePlaza", cnt);
            SqlDataAdapter adptr = new SqlDataAdapter(query);
            DataTable tbl = new DataTable();
            adptr.Fill(tbl);
            dataGridViewInstitutionInfos.DataSource = tbl;
            cnt.Close();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBoxInstitutionManager.Text) && !string.IsNullOrEmpty(textBoxInstitutionName.Text) && numericUpDownInstitutionFloor.Value != 0 && dateTimePickerVisitEnd.Value != dateTimePickerVisitStar.Value)
            {   cnt.Open();

                SqlCommand checker = new SqlCommand("Select COUNT(*) from Tbl_BusinessesInThePlaza where  businessName = @businessName", cnt);

               

                checker.Parameters.AddWithValue("@businessName", textBoxInstitutionName.Text);

                int isThere = (int)checker.ExecuteScalar();

                //databasdeki fatura isimlerinin benzersiz olmasını sağlamak

                if (isThere == 0)
                {
                    SqlCommand request = new SqlCommand("insert into Tbl_BusinessesInThePlaza (businessName, businessFloor, businessManager, businessVisitStart, businessVisitEnd) select @businessName,@businessFloor,@businessManager,@businessVisitStart,@businessVisitEnd", cnt);
                    
                    

                    request.Parameters.AddWithValue("@businessName", textBoxInstitutionName.Text);
                    request.Parameters.AddWithValue("@businessFloor", numericUpDownInstitutionFloor.Value.ToString());
                    request.Parameters.AddWithValue("@businessManager", textBoxInstitutionManager.Text);
                    request.Parameters.AddWithValue("@businessVisitStart", dateTimePickerVisitStar.Value);
                    request.Parameters.AddWithValue("@businessVisitEnd", dateTimePickerVisitEnd.Value);
                    request.ExecuteNonQuery();

                    cnt.Close();
                    MessageBox.Show("Kaayıt oluşturuldu");
                }
                else { 
                    MessageBox.Show("İligli isimde bir kurum mevcut");
                    textBoxInstitutionName.Text = "";
                }
            }
            else
            {
                MessageBox.Show("Lütfen bütün alanları doldurnuz veya ziyaret başlangıç ve bitiş seçişlerini dikkat edeiniz");
            }
        }
    }
}