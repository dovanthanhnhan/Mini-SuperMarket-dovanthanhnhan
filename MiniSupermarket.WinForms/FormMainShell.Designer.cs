using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    partial class FormMainShell
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelSidebar;
        private Label lblLogo;
        private Button btnPOS;
        private Button btnCategory;
        private Button btnProduct;
        private Button btnCustomer;
        private Button btnReports;
        private Button btnUserManage;
        private Panel panelUserFooter;
        private Button btnLogout;

        private Panel panelTopHeader;
        private Label lblTitle;
        private Label lblUserInfo;

        private Panel panelMainContent;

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
            this.panelSidebar = new Panel();
            this.lblLogo = new Label();
            this.btnPOS = new Button();
            this.btnCategory = new Button();
            this.btnProduct = new Button();
            this.btnCustomer = new Button();
            this.btnReports = new Button();
            this.btnUserManage = new Button();
            this.panelUserFooter = new Panel();
            this.btnLogout = new Button();

            this.panelTopHeader = new Panel();
            this.lblTitle = new Label();
            this.lblUserInfo = new Label();

            this.panelMainContent = new Panel();

            this.panelSidebar.SuspendLayout();
            this.panelUserFooter.SuspendLayout();
            this.panelTopHeader.SuspendLayout();
            this.SuspendLayout();

            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = Color.FromArgb(24, 30, 48);
            this.panelSidebar.Dock = DockStyle.Left;
            this.panelSidebar.Location = new Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new Size(230, 720);
            this.panelSidebar.TabIndex = 0;

            // 
            // lblLogo
            // 
            this.lblLogo.Dock = DockStyle.Top;
            this.lblLogo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblLogo.ForeColor = Color.White;
            this.lblLogo.Location = new Point(0, 0);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new Size(230, 60);
            this.lblLogo.Text = "🛒 MiniMart POS";
            this.lblLogo.TextAlign = ContentAlignment.MiddleCenter;

            // Helper setup for sidebar buttons
            this.btnUserManage = CreateSidebarButton("btnUserManage", "🛡 Quản trị Tài khoản");
            this.btnUserManage.Click += new System.EventHandler(this.btnUserManage_Click);

            this.btnReports = CreateSidebarButton("btnReports", "📊 Báo cáo Doanh thu");
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);

            this.btnCustomer = CreateSidebarButton("btnCustomer", "👥 Quản lý Khách hàng");
            this.btnCustomer.Click += new System.EventHandler(this.btnCustomer_Click);

            this.btnProduct = CreateSidebarButton("btnProduct", "📦 Quản lý Sản phẩm");
            this.btnProduct.Click += new System.EventHandler(this.btnProduct_Click);

            this.btnCategory = CreateSidebarButton("btnCategory", "📁 Quản lý Danh mục");
            this.btnCategory.Click += new System.EventHandler(this.btnCategory_Click);

            this.btnPOS = CreateSidebarButton("btnPOS", "🛒 Bán hàng (POS)");
            this.btnPOS.Click += new System.EventHandler(this.btnPOS_Click);

            // 
            // panelUserFooter
            // 
            this.panelUserFooter.Dock = DockStyle.Bottom;
            this.panelUserFooter.Location = new Point(0, 660);
            this.panelUserFooter.Name = "panelUserFooter";
            this.panelUserFooter.Size = new Size(230, 60);
            this.panelUserFooter.TabIndex = 7;

            // 
            // btnLogout
            // 
            this.btnLogout.Dock = DockStyle.Fill;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = FlatStyle.Flat;
            this.btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnLogout.ForeColor = Color.FromArgb(255, 128, 128);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Padding = new Padding(15, 0, 0, 0);
            this.btnLogout.Text = "🚪 Đăng xuất";
            this.btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            this.panelUserFooter.Controls.Add(this.btnLogout);

            // Add controls to panelSidebar (Dock = Top adds in reverse visual order)
            this.panelSidebar.Controls.Add(this.btnUserManage);
            this.panelSidebar.Controls.Add(this.btnReports);
            this.panelSidebar.Controls.Add(this.btnCustomer);
            this.panelSidebar.Controls.Add(this.btnProduct);
            this.panelSidebar.Controls.Add(this.btnCategory);
            this.panelSidebar.Controls.Add(this.btnPOS);
            this.panelSidebar.Controls.Add(this.lblLogo);
            this.panelSidebar.Controls.Add(this.panelUserFooter);

            // 
            // panelTopHeader
            // 
            this.panelTopHeader.BackColor = Color.White;
            this.panelTopHeader.Controls.Add(this.lblUserInfo);
            this.panelTopHeader.Controls.Add(this.lblTitle);
            this.panelTopHeader.Dock = DockStyle.Top;
            this.panelTopHeader.Location = new Point(230, 0);
            this.panelTopHeader.Name = "panelTopHeader";
            this.panelTopHeader.Size = new Size(1050, 60);
            this.panelTopHeader.TabIndex = 1;

            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(24, 30, 48);
            this.lblTitle.Location = new Point(20, 17);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "BÀN LÀM VIỆC HỆ THỐNG";
            this.lblTitle.UseMnemonic = false;

            // 
            // lblUserInfo
            // 
            this.lblUserInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblUserInfo.Font = new Font("Segoe UI", 10F);
            this.lblUserInfo.ForeColor = Color.FromArgb(64, 64, 64);
            this.lblUserInfo.Location = new Point(630, 20);
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Size = new Size(400, 25);
            this.lblUserInfo.Text = "Xin chào: ...";
            this.lblUserInfo.TextAlign = ContentAlignment.MiddleRight;

            // 
            // panelMainContent
            // 
            this.panelMainContent.BackColor = Color.FromArgb(244, 245, 247);
            this.panelMainContent.Dock = DockStyle.Fill;
            this.panelMainContent.Location = new Point(230, 60);
            this.panelMainContent.Name = "panelMainContent";
            this.panelMainContent.Size = new Size(1050, 660);
            this.panelMainContent.TabIndex = 2;

            // 
            // FormMainShell
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1280, 720);
            this.Controls.Add(this.panelMainContent);
            this.Controls.Add(this.panelTopHeader);
            this.Controls.Add(this.panelSidebar);
            this.Name = "FormMainShell";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Hệ thống Quản lý Bán lẻ & Tồn kho Siêu thị Mini";
            this.Load += new System.EventHandler(this.FormMainShell_Load);

            this.panelSidebar.ResumeLayout(false);
            this.panelUserFooter.ResumeLayout(false);
            this.panelTopHeader.ResumeLayout(false);
            this.panelTopHeader.PerformLayout();
            this.ResumeLayout(false);
        }

        private Button CreateSidebarButton(string name, string text)
        {
            var btn = new Button();
            btn.Dock = DockStyle.Top;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI", 10F);
            btn.ForeColor = Color.White;
            btn.Height = 45;
            btn.Name = name;
            btn.Padding = new Padding(15, 0, 0, 0);
            btn.Text = text;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.UseVisualStyleBackColor = true;
            return btn;
        }
    }
}
