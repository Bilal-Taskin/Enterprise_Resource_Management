using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Enterprise_Resource_Management.FormPages
{
    public partial class CriticProduct: UserControl
    {
        public CriticProduct()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Yeni açılacak form
            stockStatusUpdate updt = new stockStatusUpdate();

            // MDI ana formu bul
            Form mdiParent = Application.OpenForms["MainPage1"]; // Ana MDI formun adı

            if (mdiParent != null)
            {
                // Formu MDI Parent içine yerleştir
                updt.MdiParent = mdiParent;
                updt.WindowState = FormWindowState.Maximized;
                updt.Show();

                // Bu UserControl'ün bulunduğu ana formu (CriticalProducts) kapat
                Form parentForm = this.FindForm(); // UserControl'ün ait olduğu formu bulur
                if (parentForm != null && parentForm.Name == "CriticalProducts")
                {
                    parentForm.Close(); // Formu kapat
                }
            }
            else
            {
                MessageBox.Show("MDI Parent (MainPage1) bulunamadı.");
            }
        }


    


}
}
