using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    partial class FormPOS
    {
        private System.ComponentModel.IContainer components = null;

        private SplitContainer splitMain;
        private Label lblBarcode;
        private TextBox txtBarcode;
        private Button btnAddBarcode;
        private DataGridView dgvCart;

        private Label lblPhone;
        private TextBox txtCustomerPhone;
        private Label lblCustomerName;
        private Label lblTotalLabel;
        private Label lblTotalAmount;
        private Label lblCashLabel;
        private TextBox txtCashReceived;
        private Label lblChangeLabel;
        private Label lblChange;
        private Button btnCheckout;
        private Button btnClearCart;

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
            this.lblBarcode = new Label();
            this.txtBarcode = new TextBox();
            this.btnAddBarcode = new Button();
            this.dgvCart = new DataGridView();
            this.lblPhone = new Label();
            this.txtCustomerPhone = new TextBox();
            this.lblCustomerName = new Label();
            this.lblTotalLabel = new Label();
            this.lblTotalAmount = new Label();
            this.lblCashLabel = new Label();
            this.txtCashReceived = new TextBox();
            this.lblChangeLabel = new Label();
            this.lblChange = new Label();
            this.btnCheckout = new Button();
            this.btnClearCart = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            this.SuspendLayout();

            // splitMain
            this.splitMain.Dock = DockStyle.Fill;
            this.splitMain.Location = new Point(0, 0);
            this.splitMain.Name = "splitMain";
            this.splitMain.Size = new Size(1050, 660);
            this.splitMain.SplitterDistance = 682;

            // Left Panel (65%) - Cart
            this.splitMain.Panel1.Padding = new Padding(15);

            this.lblBarcode.AutoSize = true;
            this.lblBarcode.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblBarcode.Location = new Point(15, 15);
            this.lblBarcode.Text = "Quét mã vạch (Nhấn Enter):";

            this.txtBarcode.Font = new Font("Segoe UI", 12F);
            this.txtBarcode.Location = new Point(15, 42);
            this.txtBarcode.Size = new Size(520, 29);
            this.txtBarcode.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtBarcode.KeyDown += new KeyEventHandler(this.txtBarcode_KeyDown);

            this.btnAddBarcode.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnAddBarcode.BackColor = Color.FromArgb(41, 100, 180);
            this.btnAddBarcode.FlatAppearance.BorderSize = 0;
            this.btnAddBarcode.FlatStyle = FlatStyle.Flat;
            this.btnAddBarcode.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnAddBarcode.ForeColor = Color.White;
            this.btnAddBarcode.Location = new Point(545, 41);
            this.btnAddBarcode.Size = new Size(120, 31);
            this.btnAddBarcode.Text = "Thêm SP";
            this.btnAddBarcode.Click += new System.EventHandler(this.btnAddBarcode_Click);

            this.dgvCart.AllowUserToAddRows = false;
            this.dgvCart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvCart.BackgroundColor = Color.White;
            this.dgvCart.Location = new Point(15, 85);
            this.dgvCart.ReadOnly = true;
            this.dgvCart.RowHeadersVisible = false;
            this.dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvCart.Size = new Size(650, 560);

            this.splitMain.Panel1.Controls.Add(this.dgvCart);
            this.splitMain.Panel1.Controls.Add(this.btnAddBarcode);
            this.splitMain.Panel1.Controls.Add(this.txtBarcode);
            this.splitMain.Panel1.Controls.Add(this.lblBarcode);

            // Right Panel (35%) - Customer & Payment
            this.splitMain.Panel2.BackColor = Color.White;
            this.splitMain.Panel2.Padding = new Padding(20);

            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblPhone.Location = new Point(20, 20);
            this.lblPhone.Text = "SĐT Khách hàng thân thiết:";

            this.txtCustomerPhone.Font = new Font("Segoe UI", 11F);
            this.txtCustomerPhone.Location = new Point(20, 48);
            this.txtCustomerPhone.Size = new Size(320, 27);
            this.txtCustomerPhone.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            this.lblCustomerName.ForeColor = Color.FromArgb(41, 100, 180);
            this.lblCustomerName.Location = new Point(20, 82);
            this.lblCustomerName.Text = "Khách vãng lai";

            this.lblTotalLabel.AutoSize = true;
            this.lblTotalLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblTotalLabel.Location = new Point(20, 130);
            this.lblTotalLabel.Text = "TỔNG TIỀN THANH TOÁN:";

            this.lblTotalAmount.AutoSize = true;
            this.lblTotalAmount.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.lblTotalAmount.ForeColor = Color.FromArgb(192, 0, 0);
            this.lblTotalAmount.Location = new Point(20, 158);
            this.lblTotalAmount.Text = "0 đ";

            this.lblCashLabel.AutoSize = true;
            this.lblCashLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblCashLabel.Location = new Point(20, 225);
            this.lblCashLabel.Text = "Tiền khách đưa:";

            this.txtCashReceived.Font = new Font("Segoe UI", 12F);
            this.txtCashReceived.Location = new Point(20, 252);
            this.txtCashReceived.Size = new Size(320, 29);
            this.txtCashReceived.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtCashReceived.TextChanged += new System.EventHandler(this.txtCashReceived_TextChanged);

            this.lblChangeLabel.AutoSize = true;
            this.lblChangeLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblChangeLabel.Location = new Point(20, 300);
            this.lblChangeLabel.Text = "Tiền thừa trả khách:";

            this.lblChange.AutoSize = true;
            this.lblChange.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblChange.Location = new Point(20, 326);
            this.lblChange.Text = "0 đ";

            this.btnCheckout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.btnCheckout.BackColor = Color.FromArgb(22, 130, 62);
            this.btnCheckout.FlatAppearance.BorderSize = 0;
            this.btnCheckout.FlatStyle = FlatStyle.Flat;
            this.btnCheckout.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnCheckout.ForeColor = Color.White;
            this.btnCheckout.Location = new Point(20, 520);
            this.btnCheckout.Size = new Size(320, 50);
            this.btnCheckout.Text = "THANH TOÁN (F9)";
            this.btnCheckout.Click += new System.EventHandler(this.btnCheckout_Click);

            this.btnClearCart.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.btnClearCart.BackColor = Color.FromArgb(192, 57, 43);
            this.btnClearCart.FlatAppearance.BorderSize = 0;
            this.btnClearCart.FlatStyle = FlatStyle.Flat;
            this.btnClearCart.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnClearCart.ForeColor = Color.White;
            this.btnClearCart.Location = new Point(20, 582);
            this.btnClearCart.Size = new Size(320, 45);
            this.btnClearCart.Text = "HỦY GIỎ HÀNG";
            this.btnClearCart.Click += new System.EventHandler(this.btnClearCart_Click);

            this.splitMain.Panel2.Controls.Add(this.btnClearCart);
            this.splitMain.Panel2.Controls.Add(this.btnCheckout);
            this.splitMain.Panel2.Controls.Add(this.lblChange);
            this.splitMain.Panel2.Controls.Add(this.lblChangeLabel);
            this.splitMain.Panel2.Controls.Add(this.txtCashReceived);
            this.splitMain.Panel2.Controls.Add(this.lblCashLabel);
            this.splitMain.Panel2.Controls.Add(this.lblTotalAmount);
            this.splitMain.Panel2.Controls.Add(this.lblTotalLabel);
            this.splitMain.Panel2.Controls.Add(this.lblCustomerName);
            this.splitMain.Panel2.Controls.Add(this.txtCustomerPhone);
            this.splitMain.Panel2.Controls.Add(this.lblPhone);

            // FormPOS
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1050, 660);
            this.Controls.Add(this.splitMain);
            this.Name = "FormPOS";
            this.Text = "Quầy Bán Hàng (POS)";

            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel1.PerformLayout();
            this.splitMain.Panel2.ResumeLayout(false);
            this.splitMain.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
