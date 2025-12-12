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
using DevExpress.Utils.Extensions;


namespace Enterprise_Resource_Management.FormPages
{
    public partial class AddBill : DevExpress.XtraEditors.XtraForm
    {
        public AddBill()
        {
            InitializeComponent();
        }

        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");

        


        private void AddBill_Load(object sender, EventArgs e)
        {
            
                cnt.Open();

                SqlCommand categories = new SqlCommand("select billCategoryName from Tbl_BillCategory where billCategoryId != 3", cnt);
                SqlDataReader read = categories.ExecuteReader();


                comboBoxBillCategory.Items.Clear();


                while (read.Read())
                {

                    var item = read["billCategoryName"].ToString();

                    if (!string.IsNullOrWhiteSpace(item))
                    {

                        comboBoxBillCategory.Items.Add(item);

                    }
                }
                read.Close();
                cnt.Close();
            
        }
       
        
        string selectedBillPath;
        private void btnBillFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog billFile = new OpenFileDialog();
            billFile.Filter = "PDF Dosyaları (*.pdf)|*.pdf";

            if (billFile.ShowDialog() == DialogResult.OK)
            {
                selectedBillPath = billFile.FileName;
                MessageBox.Show("Fatura seçildi: " + selectedBillPath, "Bilgi");
                pdfViewerAddBill.DocumentFilePath = billFile.FileName;
            }
            else
            {
                MessageBox.Show("Fatura seçilmedi. İşlem iptal edildi.", "İptal");
                return;
            }
        }


        private void buttonConfirm_Click(object sender, EventArgs e)
        {
           
                if (string.IsNullOrWhiteSpace(textBoxBillDescripton.Text) || string.IsNullOrWhiteSpace(textBoxBillName.Text) || string.IsNullOrWhiteSpace(pdfViewerAddBill.DocumentFilePath)|| comboBoxBillCategory.SelectedIndex == -1)
                {
                    MessageBox.Show("Please fill the all fields");
                }
                else
                {

                    cnt.Open();

                    SqlCommand checker = new SqlCommand("Select COUNT(*) from Tbl_Bills where  billName = @billName", cnt);

                    checker.Parameters.AddWithValue("@billName", textBoxBillName.Text.ToLower());

                    int isThere = (int)checker.ExecuteScalar();

                    //databasdeki fatura isimlerinin benzersiz olmasını sağlamak
                    
                if (isThere == 0)
                    {

                        string query = "insert into Tbl_Bills (billCutOffDate, billFile, billProductId, billName, billDescription, billCategoriesId) select @billCutOffDate,@billFile,@billProductId, @billName, @billDescription, billCategoryId from Tbl_BillCategory  where billCategoryName = @SelectedCategoryBillName ";

                        SqlCommand request = new SqlCommand(query, cnt);

                        request.Parameters.AddWithValue("@billCutOffDate", Convert.ToDateTime(DateTime.Now));
                        request.Parameters.AddWithValue("@billFile", pdfViewerAddBill.DocumentFilePath);
                        request.Parameters.AddWithValue("@SelectedCategoryBillName", comboBoxBillCategory.SelectedItem?.ToString());
                        request.Parameters.AddWithValue("@billProductId", DBNull.Value);
                        request.Parameters.AddWithValue("@billName", textBoxBillName.Text.ToLower());
                        request.Parameters.AddWithValue("@billDescription", textBoxBillDescripton.Text.ToLower());

                        request.ExecuteNonQuery();

                        cnt.Close();
                        MessageBox.Show("Bill added successfully");

                        textBoxBillDescripton.Text = "";
                        textBoxBillName.Text = "";
                        btnBillFile.Text = "Select Bill File";
                         comboBoxBillCategory.SelectedIndex = -1;
                }
                    else
                    {
                        MessageBox.Show("There is an bill with the same name in the database, please change the name of the bill.");
                        textBoxBillName.Text = "";
                        cnt.Close();
                    }
                }
            }
           
        

        private void btnOK_Click(object sender, EventArgs e)
        {
            try { 
            if (textBoxCreateNewBillCategorie.Text != "")
            {
                cnt.Open();
                string query = "insert into Tbl_BillCategory (billCategoryName) select @billCategoryName";

                SqlCommand checker = new SqlCommand("Select COUNT(*) from Tbl_BillCategory  where  billCategoryName = @billCategoryName", cnt);
                checker.Parameters.AddWithValue("@billCategoryName", textBoxCreateNewBillCategorie.Text);
                int isThere = (int)checker.ExecuteScalar();

                //databasdeki fatura isimlerinin benzersiz olmasını sağlamak

                if (isThere == 0)
                {


                    SqlCommand request = new SqlCommand(query, cnt);
                    request.Parameters.AddWithValue("@billCategoryName", textBoxCreateNewBillCategorie.Text);
                    
                    request.ExecuteNonQuery();
                    cnt.Close();
                    MessageBox.Show("New bill categorie created");
                }
                else
                {
                    MessageBox.Show("Bu isimde bir kategori xaten var olduğundan oluşturamazsınız");
                    textBoxCreateNewBillCategorie.Text = "";
                    cnt.Close();
                }


            }
            else
            {
                MessageBox.Show("Enter a bill categorie name", "EROR", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            }
            catch
            {
                MessageBox.Show("Tanımlanamayan bir hata meydana geldi", "EROR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}