using System;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormQuickReport : Form
    {
        public FormQuickReport()
        {
            InitializeComponent();
        }

        private void btnRunReport_Click(object sender, EventArgs e)
        {
            // Dữ liệu minh họa cho Buổi 4 (sẽ kết nối Stored Procedure ở Buổi 5)
            lblTotalOrders.Text = "24";
            lblTotalRevenue.Text = "12,450,000 đ";
            lblBestSeller.Text = "Sữa tươi Vinamilk 1L";
        }
    }
}
