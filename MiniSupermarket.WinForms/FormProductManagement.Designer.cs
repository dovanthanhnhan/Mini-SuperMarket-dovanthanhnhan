using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    partial class FormProductManagement
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelTop;
        private TextBox txtSearchBarcode;
        private ComboBox cboFilterCategory;
        private Button btnSearch;

        private SplitContainer splitMain;
        private DataGridView dgvProducts;

        private TextBox txtId;
        private TextBox txtBarcode;
        private TextBox txtProductName;
        private NumericUpDown nudPrice;
        private NumericUpDown nudStock;
        private ComboBox cboCategory;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;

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
            this.panelTop = new Panel();
            this.txtSearchBarcode = new TextBox();
            this.cboFilterCategory = new ComboBox();
            this.btnSearch = new Button();
            this.splitMain = new SplitContainer();
            this.dgvProducts = new DataGridView();
            this.txtId = new TextBox();
            this.txtBarcode = new TextBox();
            this.txtProductName = new TextBox();
            this.nudPrice = new NumericUpDown();
            this.nudStock = new NumericUpDown();
            this.cboCategory = new ComboBox();
            this.btnLoad = new Button();
            this.btnAdd = new Button();
            this.btnUpdate = new Button();
            this.btnDelete = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStock)).BeginInit();
            this.panelTop.SuspendLayout();
            this.SuspendLayout();

            // panelTop
            this.panelTop.BackColor = Color.White;
            this.panelTop.Dock = DockStyle.Top;
            this.panelTop.Height = 55;
            this.panelTop.Padding = new Padding(15, 10, 15, 10);

            this.txtSearchBarcode.Font = new Font("Segoe UI", 10F);
            this.txtSearchBarcode.Location = new Point(15, 13);
            this.txtSearchBarcode.Size = new Size(250, 25);

            this.cboFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboFilterCategory.Font = new Font("Segoe UI", 10F);
            this.cboFilterCategory.Location = new Point(280, 13);
            this.cboFilterCategory.Size = new Size(220, 25);

            this.btnSearch.BackColor = Color.FromArgb(41, 100, 180);
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = FlatStyle.Flat;
            this.btnSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnSearch.ForeColor = Color.White;
            this.btnSearch.Location = new Point(515, 12);
            this.btnSearch.Size = new Size(110, 28);
            this.btnSearch.Text = "Tìm kiếm";

            this.panelTop.Controls.Add(this.btnSearch);
            this.panelTop.Controls.Add(this.cboFilterCategory);
            this.panelTop.Controls.Add(this.txtSearchBarcode);

            // splitMain
            this.splitMain.Dock = DockStyle.Fill;
            this.splitMain.Location = new Point(0, 55);
            this.splitMain.Size = new Size(1050, 605);
            this.splitMain.SplitterDistance = 710;

            // Left: dgvProducts
            this.splitMain.Panel1.Padding = new Padding(15);
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.BackgroundColor = Color.White;
            this.dgvProducts.Dock = DockStyle.Fill;
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.RowHeadersVisible = false;
            this.dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.CellClick += new DataGridViewCellEventHandler(this.dgvProducts_CellClick);
            this.splitMain.Panel1.Controls.Add(this.dgvProducts);

            // Right: Details
            this.splitMain.Panel2.BackColor = Color.White;
            this.splitMain.Panel2.Padding = new Padding(15);

            int y = 15;
            AddField(this.splitMain.Panel2, "Mã SP:", this.txtId, ref y, true);
            AddField(this.splitMain.Panel2, "Mã vạch (Barcode):", this.txtBarcode, ref y, false);
            AddField(this.splitMain.Panel2, "Tên sản phẩm:", this.txtProductName, ref y, false);

            var lblPrice = new Label { Text = "Đơn giá:", Location = new Point(15, y), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            y += 22;
            this.nudPrice.Location = new Point(15, y);
            this.nudPrice.Size = new Size(290, 25);
            this.nudPrice.Maximum = 100000000;
            this.nudPrice.Font = new Font("Segoe UI", 10F);
            this.splitMain.Panel2.Controls.Add(lblPrice);
            this.splitMain.Panel2.Controls.Add(this.nudPrice);
            y += 35;

            var lblStock = new Label { Text = "Tồn kho:", Location = new Point(15, y), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            y += 22;
            this.nudStock.Location = new Point(15, y);
            this.nudStock.Size = new Size(290, 25);
            this.nudStock.Maximum = 1000000;
            this.nudStock.Font = new Font("Segoe UI", 10F);
            this.splitMain.Panel2.Controls.Add(lblStock);
            this.splitMain.Panel2.Controls.Add(this.nudStock);
            y += 35;

            var lblCat = new Label { Text = "Danh mục:", Location = new Point(15, y), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            y += 22;
            this.cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboCategory.Location = new Point(15, y);
            this.cboCategory.Size = new Size(290, 25);
            this.cboCategory.Font = new Font("Segoe UI", 10F);
            this.splitMain.Panel2.Controls.Add(lblCat);
            this.splitMain.Panel2.Controls.Add(this.cboCategory);
            y += 45;

            this.btnLoad = CreateActionBtn("Tải lại", Color.FromArgb(100, 116, 139), new Point(15, y));
            this.btnAdd = CreateActionBtn("Thêm mới", Color.FromArgb(22, 130, 62), new Point(165, y));
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            y += 45;
            this.btnUpdate = CreateActionBtn("Cập nhật", Color.FromArgb(41, 100, 180), new Point(15, y));
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            this.btnDelete = CreateActionBtn("Xóa", Color.FromArgb(192, 57, 43), new Point(165, y));
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.splitMain.Panel2.Controls.Add(this.btnLoad);
            this.splitMain.Panel2.Controls.Add(this.btnAdd);
            this.splitMain.Panel2.Controls.Add(this.btnUpdate);
            this.splitMain.Panel2.Controls.Add(this.btnDelete);

            // FormProductManagement
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1050, 660);
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.panelTop);
            this.Name = "FormProductManagement";
            this.Text = "Quản lý Sản phẩm & Kho hàng";
            this.Load += new System.EventHandler(this.FormProductManagement_Load);

            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            this.splitMain.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStock)).EndInit();
            this.ResumeLayout(false);
        }

        private void AddField(Control parent, string labelText, TextBox tb, ref int y, bool readOnly)
        {
            var lbl = new Label { Text = labelText, Location = new Point(15, y), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            y += 22;
            tb.Location = new Point(15, y);
            tb.Size = new Size(290, 25);
            tb.Font = new Font("Segoe UI", 10F);
            tb.ReadOnly = readOnly;
            parent.Controls.Add(lbl);
            parent.Controls.Add(tb);
            y += 35;
        }

        private Button CreateActionBtn(string text, Color backColor, Point loc)
        {
            return new Button
            {
                Text = text,
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = loc,
                Size = new Size(140, 36),
                FlatAppearance = { BorderSize = 0 }
            };
        }
    }
}
