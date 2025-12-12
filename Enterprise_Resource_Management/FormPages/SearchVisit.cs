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

namespace Enterprise_Resource_Management.FormPages
{
    public partial class SearchVisit : DevExpress.XtraEditors.XtraForm
    {
        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");

        public SearchVisit()
        {
            InitializeComponent();
        }

        private void SearchVisit_Load(object sender, EventArgs e)
        {
            cnt.Open();

            SqlCommand instutiton = new SqlCommand("select businessName from Tbl_BusinessesInThePlaza ", cnt);
            SqlDataReader read1 = instutiton.ExecuteReader();


            comboBoxInstutionName.Items.Clear();


            while (read1.Read())
            {

                var item = read1["businessName"].ToString();

                if (!string.IsNullOrWhiteSpace(item))
                {

                    comboBoxInstutionName.Items.Add(item);

                }
            }
            read1.Close();


            DataTable table = new DataTable();
            SqlDataAdapter adapter = new SqlDataAdapter("SELECT v.visitorName, v.visitaDate, v.visitHour, b.businessName, b.businessFloor, b.businessManager FROM Tbl_VisitInfo v INNER JOIN Tbl_BusinessesInThePlaza b ON v.visitBussinesId = b.businessId ORDER BY v.visitaDate DESC, v.visitHour DESC", cnt);
           
            adapter.Fill(table);
            dataGridViewRecords.DataSource = table;




        }

        private void comboBoxInstutionName_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedBusiness = comboBoxInstutionName.Text;

            if (!string.IsNullOrEmpty(selectedBusiness))
            {
                DataTable filteredTable = new DataTable();

                SqlDataAdapter adapter = new SqlDataAdapter(@"
        SELECT 
            v.visitorName, 
            v.visitaDate, 
            v.visitHour, 
            b.businessName, 
            b.businessFloor, 
            b.businessManager
        FROM Tbl_VisitInfo v
        INNER JOIN Tbl_BusinessesInThePlaza b ON v.visitBussinesId = b.businessId
        WHERE b.businessName = @businessName", cnt);

                adapter.SelectCommand.Parameters.AddWithValue("@businessName", selectedBusiness);

                // Her ihtimale karşı önce grid'i temizle
                dataGridViewRecords.DataSource = null;
                dataGridViewRecords.Columns.Clear();

                adapter.Fill(filteredTable);
                dataGridViewRecords.DataSource = filteredTable;

                dataGridViewRecords.Columns["visitorName"].HeaderText = "Ziyaretçi Adı";
                dataGridViewRecords.Columns["visitaDate"].HeaderText = "Ziyaret Tarihi";
                dataGridViewRecords.Columns["visitHour"].HeaderText = "Ziyaret Saati";
                dataGridViewRecords.Columns["businessName"].HeaderText = "Kurum Adı";
                dataGridViewRecords.Columns["businessFloor"].HeaderText = "Kat";
                dataGridViewRecords.Columns["businessManager"].HeaderText = "Yetkili";
            }
        }
    }
}