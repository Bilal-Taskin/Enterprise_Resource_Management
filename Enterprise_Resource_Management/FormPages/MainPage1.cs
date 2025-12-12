using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraBars;
using System.Data.SqlClient;

namespace Enterprise_Resource_Management.FormPages
{
	public partial class MainPage1: DevExpress.XtraBars.Ribbon.RibbonForm
	{
        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");
        public MainPage1()
		{
            InitializeComponent();
           
		}

        private void ShowFormOnce<T>() where T : Form, new()
        {
            foreach (Form frm in this.MdiChildren)
            {
                if (frm is T)
                {
                    frm.Activate(); // Zaten açıksa öne getir
                    return;
                }
            }

            // Açık değilse yeni örneğini oluştur ve göster
            T form = new T();
            form.MdiParent = this;
            form.Show();
        }

        private void barButtonEmployeeGetInfo_ItemClick(object sender, ItemClickEventArgs e)
        {
            pictureBoxMainPage.Visible = false;
            ShowFormOnce<GetEmployeInfo>();
            
        }

       

        private void barButtonGiveTask_ItemClick(object sender, ItemClickEventArgs e)
        
        {
            
            pictureBoxMainPage.Visible = false;
            ShowFormOnce<GiveTask>(); 
        }

       
        
        private void barButtonItemTaskSituation_ItemClick(object sender, ItemClickEventArgs e)
        {
            pictureBoxMainPage.Visible = false;
            ShowFormOnce<TaskStatus>();
   }

        private void barButtonItemAddProduct_ItemClick(object sender, ItemClickEventArgs e)
        {
            pictureBoxMainPage.Visible = false;
            ShowFormOnce<AddProducts>();

           }

        private void barButtonItemStockStatusUpdate_ItemClick(object sender, ItemClickEventArgs e)
        {
            pictureBoxMainPage.Visible = false;
            ShowFormOnce<stockStatusUpdate>();
        }

        private void barButtonItemRemoveProduct_ItemClick(object sender, ItemClickEventArgs e)
        {

            pictureBoxMainPage.Visible = false;
            ShowFormOnce<DeleteProduct>();

          
        }

        private void barButtonItem8_ItemClick(object sender, ItemClickEventArgs e)
        {
            pictureBoxMainPage.Visible = false;
            ShowFormOnce<CurrentStokSituation>();
            

           
            
        }

        private void barButtonItemAddBill_ItemClick(object sender, ItemClickEventArgs e)
        {
            


            pictureBoxMainPage.Visible = false;
            ShowFormOnce<AddBill>();
            
        }

       

        private void barButtonItem19_ItemClick(object sender, ItemClickEventArgs e)
        {
            pictureBoxMainPage.Visible = false;
            ShowFormOnce<DeleteBill>();
           
        }

        private void barButtonItem18_ItemClick(object sender, ItemClickEventArgs e)
        {
            pictureBoxMainPage.Visible = false;
            ShowFormOnce<ShowBill>();
           
        }

        private void barButtonItem6_ItemClick(object sender, ItemClickEventArgs e)
        {
            pictureBoxMainPage.Visible = false;
            ShowFormOnce<CreateMeet>();
            
        }

        

        private void barButtonItem22_ItemClick(object sender, ItemClickEventArgs e)
        {
            pictureBoxMainPage.Visible = false;
            ShowFormOnce<MeetSituation>();
            
        }

        private void barButtonItem23_ItemClick(object sender, ItemClickEventArgs e)
        {
            pictureBoxMainPage.Visible = false;
            ShowFormOnce<ComplateMeet>();
            
        }

        private void barButtonItemShowComplatedMeet_ItemClick(object sender, ItemClickEventArgs e)
        {
            pictureBoxMainPage.Visible = false;
            ShowFormOnce<ShowComplatedMeet>();
           

        }

        private void barButtonItemAddBusiness_ItemClick(object sender, ItemClickEventArgs e)
        {
            pictureBoxMainPage.Visible = false;
            ShowFormOnce<AddNewInstitution>();
            
        }

        private void barButtonItemAddVisit_ItemClick(object sender, ItemClickEventArgs e)
        {
            pictureBoxMainPage.Visible = false;
            ShowFormOnce<VisitInfo>();
           
        }

        private void barButtonItemVisitorRecord_ItemClick(object sender, ItemClickEventArgs e)
        {
            pictureBoxMainPage.Visible = false;
            ShowFormOnce<SearchVisit>();
           
        }

        private void barButtonItem22_ItemClick_1(object sender, ItemClickEventArgs e)
        {
            pictureBoxMainPage.Visible = false;
            ShowFormOnce<ShowMessage>();
            
        
        }

        private void barButtonItem20_ItemClick(object sender, ItemClickEventArgs e)
        {
            pictureBoxMainPage.Visible = false;
            ShowFormOnce<Salariescs>();
        }

        private void barButtonItem24_ItemClick(object sender, ItemClickEventArgs e)
        {  
            pictureBoxMainPage.Visible = false;
            ShowFormOnce<ShowSpecialManagerPassword>();
        }
    }
    }
