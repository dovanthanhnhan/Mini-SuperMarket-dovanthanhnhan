using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    partial class FormQuickReport
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelFilter;
        private Label lblDate;
        private DateTimePicker dtpReportDate;
        private Button btnRunReport;

        private FlowLayoutPanel flowKpi;
        private Panel cardOrders;
        private Label lblTotalOrders;
        private Panel cardRevenue;
        private Label lblTotalRevenue;
        private Panel cardBestSeller;
        private Label lblBestSeller;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelFilter = new Panel();
            this.lblDate = new Label();
            this.dtpReportDate = new DateTimePicker();
            this.btnRunReport = new Button();
            this.flowKpi = new FlowLayoutPanel();

            this.panelFilter.SuspendLayout();
            this.SuspendLayout();

            // panelFilter
            this.panelFilter.BackColor = Color.White;
            this.panelFilter.Dock = DockStyle.Top;
            this.panelFilter.Height = 65;
            this.panelFilter.Padding = new Padding(20, 15, 20, 15);

            this.lblDate.AutoSize = true;
            this.lblDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblDate.Location = new Point(20, 22);
            this.lblDate.Text = "Chọn ngày xem báo cáo:";

            this.dtpReportDate.Font = new Font("Segoe UI", 10F);
            this.dtpReportDate.Format = DateTimePickerFormat.Short;
            this.dtpReportDate.Location = new Point(200, 18);
            this.dtpReportDate.Size = new Size(160, 25);

            this.btnRunReport.BackColor = Color.FromArgb(41, 100, 180);
            this.btnRunReport.FlatAppearance.BorderSize = 0;
            this.btnRunReport.FlatStyle = FlatStyle.Flat;
            this.btnRunReport.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnRunReport.ForeColor = Color.White;
            this.btnRunReport.Location = new Point(380, 16);
            this.btnRunReport.Size = new Size(140, 32);
            this.btnRunReport.Text = "Xem báo cáo";
            this.btnRunReport.Click += new System.EventHandler(this.btnRunReport_Click);

            this.panelFilter.Controls.Add(this.btnRunReport);
            this.panelFilter.Controls.Add(this.dtpReportDate);
            this.panelFilter.Controls.Add(this.lblDate);

            // flowKpi
            this.flowKpi.Dock = DockStyle.Fill;
            this.flowKpi.Padding = new Padding(20);

            this.cardOrders = CreateKpiCard("TỔNG SỐ HÓA ĐƠN", "0", Color.FromArgb(41, 100, 180), out this.lblTotalOrders);
            this.cardRevenue = CreateKpiCard("TỔNG DOANH THU", "0 đ", Color.FromArgb(22, 130, 62), out this.lblTotalRevenue);
            this.cardBestSeller = CreateKpiCard("MẶT HÀNG BÁN CHẠY NHẤT", "---", Color.FromArgb(217, 119, 6), out this.lblBestSeller);

            this.flowKpi.Controls.Add(this.cardOrders);
            this.flowKpi.Controls.Add(this.cardRevenue);
            this.flowKpi.Controls.Add(this.cardBestSeller);

            // FormQuickReport
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(244, 245, 247);
            this.ClientSize = new Size(1050, 660);
            this.Controls.Add(this.flowKpi);
            this.Controls.Add(this.panelFilter);
            this.Name = "FormQuickReport";
            this.Text = "Báo cáo Doanh thu Nhanh";

            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            this.ResumeLayout(false);
        }

        private Panel CreateKpiCard(string title, string initialValue, Color bgColor, out Label valueLabel)
        {
            var card = new Panel
            {
                BackColor = bgColor,
                Size = new Size(310, 150),
                Margin = new Padding(0, 0, 20, 20),
                Padding = new Padding(18)
            };

            var lblTitle = new Label
            {
                Text = title,
                ForeColor = Color.WhiteSmoke,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 30
            };

            valueLabel = new Label
            {
                Text = initialValue,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            card.Controls.Add(valueLabel);
            card.Controls.Add(lblTitle);
            return card;
        }
    }
}
