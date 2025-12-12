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
using DevExpress.ClipboardSource.SpreadsheetML;

namespace Enterprise_Resource_Management.FormPages
{
	public partial class GetEmployeInfo: DevExpress.XtraEditors.XtraForm
	{
        SqlConnection baglanti = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");

        public GetEmployeInfo()
		{
            InitializeComponent();
		}

        private void GetEmployeeInfo_Load(object sender, EventArgs e)
        {
            baglanti.Open();
            string sorgu = "Select  employeeId, employeName, employeSurname, employeAge, employeGender, employeDateOfBirth,employePhoneNumber, employeMail  from Tbl_Employees";
            SqlCommand query = new SqlCommand(sorgu, baglanti);
            SqlDataAdapter adptr = new SqlDataAdapter(query);
            DataTable tbl = new DataTable();
            adptr.Fill(tbl);
            dataGridViewGeneralTable.DataSource = tbl;
            baglanti.Close();
        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            baglanti.Open();
            
            string name = textBoxSpecificName.Text.Trim();
            string surname = textBoxSpecificSurname.Text.Trim();

            string sorgu = "SELECT employeeId, employeName, employeSurname, employeAge, employeGender, employeDateOfBirth,employePhoneNumber, employeMail  " +
                           "FROM Tbl_Employees " +
                           "WHERE employeName = @name AND employeSurname = @surname";

           
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@name", name);
            komut.Parameters.AddWithValue("@surname", surname);

            SqlDataAdapter adapter = new SqlDataAdapter(komut);
            DataTable tablo = new DataTable();

           
            adapter.Fill(tablo);
           
            if (tablo.Rows.Count > 0)
            {
                // Kayıt bulundu, tabloyu göster
                dataGridViewSpecificPerson.DataSource = tablo;
            }
            else
            {
                // Kayıt yok, kullanıcıya mesaj ver
                MessageBox.Show("Aradığınız kullanıcı veritabanında bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dataGridViewSpecificPerson.DataSource = null; // önceki sonuçları da temizle
            }
            baglanti.Close();
        }

        
    }
}