using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Enterprise_Resource_Management.FormPages;
using System.Data.SqlClient;
using System.Security.Cryptography.X509Certificates;


namespace Enterprise_Resource_Management
{
    public partial class Kategoributtonalrı : UserControl
    {
        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");
       
       //  public FlowLayoutPanel flowLayoutPanelStokStatusMain { get; set; }
       // public FlowLayoutPanel flowLayoutPanelStockStatusMenu { get; set; }
       
        public Kategoributtonalrı()
        {
            InitializeComponent();
        }




        
        //private void StokStatusUpdateButtonsClick(object sender, EventArgs e)
        //{
        //    Button clickedButton = (Button)sender;
        //    int id = (int)clickedButton.Tag;

        //    updateCart(id);
        //}

        //public void updateCart(int id)
        //{
             
            
        //    cnt.Open();

           
        //   // flowLayoutPanelStokStatusMain.Controls.Clear();

        //    string query = $"Select p.productName, p.productAmount, p.productBrand, p.productModel, p.productImage from Tbl_Products p  INNER JOIN Tbl_ProductCategory c on p.productCategorId = c.CategoryId where  p.productCategorId={id}";//product id'yi buraya manuel girmek hi sağlıklı değil bunu düzelt

        //    SqlCommand products = new SqlCommand(query, cnt);



        //    SqlDataReader read = products.ExecuteReader();

        //    while (read.Read())
        //    {
                
        //        StockStatusCleaning cleaning = new StockStatusCleaning();


        //        cleaning.lblStockStatusUpdateName.Text = read["productName"].ToString();
        //        cleaning.lblStockStatusUpdateModel.Text = read["productModel"].ToString();
        //        cleaning.lblStockStatusUpdateBrand.Text = read["productBrand"].ToString();
        //        cleaning.progressBarQuantity.Value = Convert.ToInt32(read["productAmount"]);

        //        if (System.IO.File.Exists(read["productImage"].ToString()))
        //        {
        //            cleaning.pictureBoxStokStatusUpdate.Image = Image.FromFile(read["productImage"].ToString());
        //        }
        //        else
        //        {
        //            cleaning.pictureBoxStokStatusUpdate.Image = Image.FromFile(@"C:\Users\MONSTER\OneDrive\Resimler\Images\no_Photo.png");
        //        }

        //        flowLayoutPanelStokStatusMain.Controls.Add(cleaning);
                
        //    }

        //    cnt.Close();



        //}

        //private void stockStatusUpdate_Load(object sender, EventArgs e)
        //{
        //    cnt.Open();
        //    string query = "SELECT * FROM Tbl_ProductCategory";
        //    SqlCommand btnCommand = new SqlCommand(query, cnt);
        //    SqlDataReader read = btnCommand.ExecuteReader();

        //    while (read.Read())
        //    {
        //        // CategoryId'yi oku
        //        int categoryId = read.GetInt32(0); // veya read["CategoryId"] kullanabilirsin

        //        // Yeni buton oluştur
        //        Kategoributtonalrı btns = new Kategoributtonalrı();

        //        // Tag'ine ID'yi ata
        //        btns.Tag = categoryId;
        //        btns.Name = categoryId.ToString() + " button";
        //        // Görünür metni isteğe göre ayarla (örneğin "Kategori 1")
        //        btns.Text = categoryId.ToString() + " button";
        //        btns.Click += new EventHandler(StokStatusUpdateButtonsClick);

        //        // Panel'e ekle
        //        flowLayoutPanelStockStatusMenu.Controls.Add(btns);
        //        Console.WriteLine(btns.Tag);
        //    }

        //    read.Close();
        //    cnt.Close();

        //}
    }
}
