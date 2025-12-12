using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Security.Cryptography;
using DevExpress.Xpo.DB.Helpers;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
//using Enterprise_Resource_Management.Resources;

namespace Enterprise_Resource_Management.FormPages
{
    public partial class StokStatusElektronicTools : UserControl
    {

        string selectedBillPath = "";

       SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");
       
        public StokStatusElektronicTools()
        {
            InitializeComponent();

        }

        private void btnAddBill_Click(object sender, EventArgs e)
        {
            OpenFileDialog billFile = new OpenFileDialog();
            billFile.Filter = "PDF Dosyaları (*.pdf)|*.pdf";

            if (billFile.ShowDialog() == DialogResult.OK)
            {
                selectedBillPath = billFile.FileName;
                MessageBox.Show("Fatura seçildi: " + selectedBillPath, "Bilgi");
                textBoxBillPath.Text = billFile.FileName;
            }
            else
            {
                MessageBox.Show("Fatura seçilmedi. İşlem iptal edildi.", "İptal");
                return;
            }

        }

        private void btnAddIncomingQuantity_Click(object sender, EventArgs e)
        {
            string queryUpdate = "Update Tbl_Products  set productAmount = productAmount + @IncomingQuantity where productId = @productId and (productAmount + @IncomingQuantity) <= productUpperBound ";
            string queryBill = "Insert into Tbl_Bills (billCutOffDate, billFile, billProductId, billCategoriesId,billName, billDescription) Values (@billCutOffDate, @billFile, @billProductId, @billCategoriesId, @billName ,@billDescription)    ";
            string queryChecker = "Select productAmount, productUpperBound from Tbl_Products where productId = @productId";




            try
            {
                cnt.Open();

            SqlCommand checker = new SqlCommand("Select COUNT(*) from Tbl_Bills where  billName = @billName", cnt);

            checker.Parameters.AddWithValue("@billName", textBoxBillName.Text.ToLower());

            int isThere = (int)checker.ExecuteScalar();

                if (isThere == 0)
                {


               
                    if (string.IsNullOrWhiteSpace(textBoxBillPath.Text))
                    {
                        cnt.Close();
                        MessageBox.Show("Fatura girilmeden ürün girişi yapılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;

                    }



                    SqlCommand check = new SqlCommand(queryChecker, cnt);
                    check.Parameters.AddWithValue("@productId", numericUpDownStockStatusProductId.Value);
                    SqlDataReader read = check.ExecuteReader();

                    read.Read();

                    int a = Convert.ToInt32(numericUpDowIncomingProductQuantity.Value) + Convert.ToInt32(read["productAmount"]);
                    int UpperBound = Convert.ToInt32(read["productUpperBound"]);
                    read.Close();


                    DialogResult resualt = MessageBox.Show("Ekleme işlemini onaylıyor musunuz", "Onaylama", MessageBoxButtons.YesNo, MessageBoxIcon.Question);



                    if (a < UpperBound)
                    {

                        if (resualt == DialogResult.Yes)
                        {


                            using (SqlCommand update = new SqlCommand(queryUpdate, cnt))
                            {
                                using (SqlCommand addBill = new SqlCommand(queryBill, cnt))
                                {

                                    addBill.Parameters.AddWithValue("@billCutOffDate", DateTime.Now);
                                    addBill.Parameters.AddWithValue("@billFile", selectedBillPath);
                                    addBill.Parameters.AddWithValue("@billProductId", numericUpDownStockStatusProductId?.Value);
                                    addBill.Parameters.AddWithValue("@billCategoriesId", 3);
                                    addBill.Parameters.AddWithValue("@billDescription", textBoxBillDescription.Text);
                                    addBill.Parameters.AddWithValue("@billName", textBoxBillName.Text.ToLower());

                                    update.Parameters.AddWithValue("@productId", numericUpDownStockStatusProductId?.Value);
                                    update.Parameters.AddWithValue("@IncomingQuantity", numericUpDowIncomingProductQuantity?.Value);


                                    update.ExecuteNonQuery();

                                    addBill.ExecuteNonQuery();

                                    MessageBox.Show("Başarıyla eklendi");


                                    SqlCommand updateScreen = new SqlCommand("Select productAmount from Tbl_Products where productId = @productId", cnt);
                                    updateScreen.Parameters.AddWithValue("@productId", numericUpDownStockStatusProductId?.Value);
                                    SqlDataReader read2 = updateScreen.ExecuteReader();
                                    read2.Read();
                                    lblStockStatusUpdateQurrentQuantity.Text = read2["productAmount"].ToString();
                                    read2.Close();


                                    cnt.Close();
                                    clear();

                                }

                            }
                        }
                        
                        
                        else
                        {
                           MessageBox.Show("İşlem iptal");
                           cnt.Close();
                        }







                    }
                    else
                    {
                        MessageBox.Show("Ürün üst  sınırını geçemezsiniz. Ürün üst sınırı: " + UpperBound);
                        cnt.Close();
                        
                        
                    }

                }
                else
                {
                    MessageBox.Show("Aynı fatura ismine sahip bir fatura mevcut. Lütfen fatura ismini değiştirin ");
                    textBoxBillName.Text = "";
                    cnt.Close();
                }






            }
            catch
            {
                MessageBox.Show("Hata meydana geldi");
            }



        }


        private void KontrolEt()
        {
            bool doluMu = !string.IsNullOrWhiteSpace(textBoxBillName.Text) && !string.IsNullOrWhiteSpace(textBoxBillDescription.Text);
            btnAddIncomingQuantity.Enabled = doluMu;



        }

        private void textBoxBillDescription_TextChanged(object sender, EventArgs e)
        {
            KontrolEt();
        }

        private void textBoxBillName_TextChanged(object sender, EventArgs e)
        {
            KontrolEt();

        }

        public void clear()
        {
            textBoxBillDescription.Text = "";
            textBoxBillName.Text = "";
            textBoxBillPath.Text = "";
            numericUpDowIncomingProductQuantity.Value = numericUpDowIncomingProductQuantity.Minimum;
        }
    }
}

