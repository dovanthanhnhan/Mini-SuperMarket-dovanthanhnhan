using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    partial class FormUserManagement
    {
        private System.ComponentModel.IContainer components = null;

        private SplitContainer splitMain;
        private DataGridView dgvUsers;
        private TextBox txtUsername;
        private TextBox txtFullName;
        private TextBox txtPassword;
        private ComboBox cboRole;
        private Button btnAddUser;
        private Button btnResetPassword;
        private Button btnToggleLock;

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
            this.splitMain = new SplitContainer();
            this.dgvUsers = new DataGridView();
            this.txtUsername = new TextBox();
            this.txtFullName = new TextBox();
            this.txtPassword = new TextBox();
            this.cboRole = new ComboBox();
            this.btnAddUser = new Button();
            this.btnResetPassword = new Button();
            this.btnToggleLock = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.SuspendLayout();

            this.splitMain.Dock = DockStyle.Fill;
            this.splitMain.Size = new Size(1050, 660);
            this.splitMain.SplitterDistance = 680;

            // Left: dgvUsers
            this.splitMain.Panel1.Padding = new Padding(15);
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.BackgroundColor = Color.White;
            this.dgvUsers.Dock = DockStyle.Fill;
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.RowHeadersVisible = false;
            this.dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.splitMain.Panel1.Controls.Add(this.dgvUsers);

            // Right: User form
            this.splitMain.Panel2.BackColor = Color.White;
            this.splitMain.Panel2.Padding = new Padding(20);

            int y = 20;
            AddField("Tên đăng nhập (Username):", this.txtUsername, ref y, false);
            AddField("Họ và tên nhân viên:", this.txtFullName, ref y, false);
            AddField("Mật khẩu:", this.txtPassword, ref y, true);

            var lblRole = new Label { Text = "Vai trò (Role):", Location = new Point(20, y), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            y += 24;
            this.cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboRole.Font = new Font("Segoe UI", 10F);
            this.cboRole.Location = new Point(20, y);
            this.cboRole.Size = new Size(310, 28);
            this.splitMain.Panel2.Controls.Add(lblRole);
            this.splitMain.Panel2.Controls.Add(this.cboRole);
            y += 50;

            this.btnAddUser = CreateBtn("Tạo tài khoản mới", Color.FromArgb(22, 130, 62), new Point(20, y));
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
            y += 50;
            this.btnResetPassword = CreateBtn("Đặt lại mật khẩu", Color.FromArgb(41, 100, 180), new Point(20, y));
            y += 50;
            this.btnToggleLock = CreateBtn("Khóa / Mở khóa tài khoản", Color.FromArgb(192, 57, 43), new Point(20, y));

            this.splitMain.Panel2.Controls.Add(this.btnAddUser);
            this.splitMain.Panel2.Controls.Add(this.btnResetPassword);
            this.splitMain.Panel2.Controls.Add(this.btnToggleLock);

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1050, 660);
            this.Controls.Add(this.splitMain);
            this.Name = "FormUserManagement";
            this.Text = "Quản trị Tài khoản & Phân quyền";
            this.Load += new System.EventHandler(this.FormUserManagement_Load);

            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            this.splitMain.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.ResumeLayout(false);
        }

        private void AddField(string labelText, TextBox tb, ref int y, bool isPassword)
        {
            var lbl = new Label { Text = labelText, Location = new Point(20, y), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            y += 24;
            tb.Location = new Point(20, y);
            tb.Size = new Size(310, 28);
            tb.Font = new Font("Segoe UI", 10F);
            if (isPassword) tb.UseSystemPasswordChar = true;
            this.splitMain.Panel2.Controls.Add(lbl);
            this.splitMain.Panel2.Controls.Add(tb);
            y += 40;
        }

        private Button CreateBtn(string text, Color backColor, Point loc)
        {
            return new Button
            {
                Text = text,
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = loc,
                Size = new Size(310, 40),
                FlatAppearance = { BorderSize = 0 }
            };
        }
    }
}
