using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form
    {
        private Label lblId;
        private Label lblCustomerName;
        private Label lblPhoneNumber;
        private Label lblAddress;
        private Label lblRewardPoints;
        private Label lblMembershipRank;
        private Label lblKeyword;

        private TextBox txtId;
        private TextBox txtCustomerName;
        private TextBox txtPhoneNumber;
        private TextBox txtAddress;
        private NumericUpDown nudRewardPoints;
        private ComboBox cboMembershipRank;
        private TextBox txtKeyword;

        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnOpenCategories;

        private DataGridView dgvCustomers;

        public FormCustomerManagement()
        {
            InitializeComponent();
        }

        private HttpClient GetAuthenticatedClient()
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7087/api/")
            };

            if (!string.IsNullOrEmpty(SessionManager.JwtToken))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }
            return client;
        }

        private async void FormCustomerManagement_Load(object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                using (var client = GetAuthenticatedClient())
                {
                    var customers = await client.GetFromJsonAsync<List<CustomerDto>>("customers");
                    dgvCustomers.DataSource = customers;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnLoad_Click(object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
                txtId.Text = row.Cells["CustomerId"]?.Value?.ToString() ?? string.Empty;
                txtCustomerName.Text = row.Cells["CustomerName"]?.Value?.ToString() ?? string.Empty;
                txtPhoneNumber.Text = row.Cells["PhoneNumber"]?.Value?.ToString() ?? string.Empty;
                txtAddress.Text = row.Cells["Address"]?.Value?.ToString() ?? string.Empty;

                if (int.TryParse(row.Cells["RewardPoints"]?.Value?.ToString(), out int points))
                {
                    nudRewardPoints.Value = Math.Max(nudRewardPoints.Minimum, Math.Min(nudRewardPoints.Maximum, points));
                }
                else
                {
                    nudRewardPoints.Value = 0;
                }

                string rank = row.Cells["MembershipRank"]?.Value?.ToString() ?? "Chuẩn";
                cboMembershipRank.SelectedItem = cboMembershipRank.Items.Contains(rank) ? rank : "Chuẩn";
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text) || string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên và số điện thoại khách hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var newCustomer = new CustomerDto
                {
                    CustomerName = txtCustomerName.Text.Trim(),
                    PhoneNumber = txtPhoneNumber.Text.Trim(),
                    Address = string.IsNullOrWhiteSpace(txtAddress.Text) ? null : txtAddress.Text.Trim(),
                    RewardPoints = (int)nudRewardPoints.Value,
                    MembershipRank = cboMembershipRank.SelectedItem?.ToString() ?? "Chuẩn"
                };

                using (var client = GetAuthenticatedClient())
                {
                    var response = await client.PostAsJsonAsync("customers", newCustomer);
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Thêm khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputs();
                        await LoadDataAsync();
                    }
                    else
                    {
                        string error = await response.Content.ReadAsStringAsync();
                        MessageBox.Show("Thêm thất bại: " + error, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text) || !int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa từ bảng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCustomerName.Text) || string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
            {
                MessageBox.Show("Tên khách hàng và số điện thoại không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var updateCustomer = new CustomerDto
                {
                    CustomerId = id,
                    CustomerName = txtCustomerName.Text.Trim(),
                    PhoneNumber = txtPhoneNumber.Text.Trim(),
                    Address = string.IsNullOrWhiteSpace(txtAddress.Text) ? null : txtAddress.Text.Trim(),
                    RewardPoints = (int)nudRewardPoints.Value,
                    MembershipRank = cboMembershipRank.SelectedItem?.ToString() ?? "Chuẩn"
                };

                using (var client = GetAuthenticatedClient())
                {
                    var response = await client.PutAsJsonAsync($"customers/{id}", updateCustomer);
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputs();
                        await LoadDataAsync();
                    }
                    else
                    {
                        string error = await response.Content.ReadAsStringAsync();
                        MessageBox.Show("Cập nhật thất bại: " + error, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text) || !int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa từ bảng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc chắn muốn xóa khách hàng ID {id} không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using (var client = GetAuthenticatedClient())
                {
                    var response = await client.DeleteAsync($"customers/{id}");
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Xóa khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputs();
                        await LoadDataAsync();
                    }
                    else
                    {
                        string error = await response.Content.ReadAsStringAsync();
                        MessageBox.Show("Xóa thất bại (Chỉ Admin mới có quyền xóa): " + error, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                await LoadDataAsync();
                return;
            }

            try
            {
                using (var client = GetAuthenticatedClient())
                {
                    var result = await client.GetFromJsonAsync<List<CustomerDto>>($"customers/search?keyword={Uri.EscapeDataString(keyword)}");
                    dgvCustomers.DataSource = result;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            txtId.Clear();
            txtCustomerName.Clear();
            txtPhoneNumber.Clear();
            txtAddress.Clear();
            nudRewardPoints.Value = 0;
            cboMembershipRank.SelectedIndex = 0;
        }

        private void InitializeComponent()
        {
            this.lblId = new Label();
            this.lblCustomerName = new Label();
            this.lblPhoneNumber = new Label();
            this.lblAddress = new Label();
            this.lblRewardPoints = new Label();
            this.lblMembershipRank = new Label();
            this.lblKeyword = new Label();

            this.txtId = new TextBox();
            this.txtCustomerName = new TextBox();
            this.txtPhoneNumber = new TextBox();
            this.txtAddress = new TextBox();
            this.nudRewardPoints = new NumericUpDown();
            this.cboMembershipRank = new ComboBox();
            this.txtKeyword = new TextBox();

            this.btnLoad = new Button();
            this.btnAdd = new Button();
            this.btnUpdate = new Button();
            this.btnDelete = new Button();
            this.btnSearch = new Button();
            this.btnOpenCategories = new Button();

            this.dgvCustomers = new DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.nudRewardPoints)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).BeginInit();
            this.SuspendLayout();

            // lblId & txtId
            this.lblId.AutoSize = true;
            this.lblId.Location = new System.Drawing.Point(24, 20);
            this.lblId.Text = "Mã KH:";

            this.txtId.Location = new System.Drawing.Point(120, 17);
            this.txtId.Size = new System.Drawing.Size(80, 22);
            this.txtId.ReadOnly = true;

            // lblCustomerName & txtCustomerName
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Location = new System.Drawing.Point(24, 52);
            this.lblCustomerName.Text = "Họ và tên:";

            this.txtCustomerName.Location = new System.Drawing.Point(120, 49);
            this.txtCustomerName.Size = new System.Drawing.Size(220, 22);

            // lblPhoneNumber & txtPhoneNumber
            this.lblPhoneNumber.AutoSize = true;
            this.lblPhoneNumber.Location = new System.Drawing.Point(24, 84);
            this.lblPhoneNumber.Text = "Số điện thoại:";

            this.txtPhoneNumber.Location = new System.Drawing.Point(120, 81);
            this.txtPhoneNumber.Size = new System.Drawing.Size(220, 22);

            // lblAddress & txtAddress
            this.lblAddress.AutoSize = true;
            this.lblAddress.Location = new System.Drawing.Point(370, 20);
            this.lblAddress.Text = "Địa chỉ:";

            this.txtAddress.Location = new System.Drawing.Point(470, 17);
            this.txtAddress.Size = new System.Drawing.Size(260, 22);

            // lblRewardPoints & nudRewardPoints
            this.lblRewardPoints.AutoSize = true;
            this.lblRewardPoints.Location = new System.Drawing.Point(370, 52);
            this.lblRewardPoints.Text = "Điểm tích lũy:";

            this.nudRewardPoints.Location = new System.Drawing.Point(470, 49);
            this.nudRewardPoints.Size = new System.Drawing.Size(120, 22);
            this.nudRewardPoints.Maximum = 1000000;
            this.nudRewardPoints.Minimum = 0;

            // lblMembershipRank & cboMembershipRank
            this.lblMembershipRank.AutoSize = true;
            this.lblMembershipRank.Location = new System.Drawing.Point(370, 84);
            this.lblMembershipRank.Text = "Hạng thẻ:";

            this.cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
            this.cboMembershipRank.SelectedIndex = 0;
            this.cboMembershipRank.Location = new System.Drawing.Point(470, 81);
            this.cboMembershipRank.Size = new System.Drawing.Size(140, 24);

            // Buttons CRUD
            this.btnLoad.Location = new System.Drawing.Point(24, 125);
            this.btnLoad.Size = new System.Drawing.Size(90, 30);
            this.btnLoad.Text = "Tải lại";
            this.btnLoad.Click += new EventHandler(this.btnLoad_Click);

            this.btnAdd.Location = new System.Drawing.Point(124, 125);
            this.btnAdd.Size = new System.Drawing.Size(90, 30);
            this.btnAdd.Text = "Thêm";
            this.btnAdd.Click += new EventHandler(this.btnAdd_Click);

            this.btnUpdate.Location = new System.Drawing.Point(224, 125);
            this.btnUpdate.Size = new System.Drawing.Size(90, 30);
            this.btnUpdate.Text = "Sửa";
            this.btnUpdate.Click += new EventHandler(this.btnUpdate_Click);

            this.btnDelete.Location = new System.Drawing.Point(324, 125);
            this.btnDelete.Size = new System.Drawing.Size(90, 30);
            this.btnDelete.Text = "Xóa";
            this.btnDelete.Click += new EventHandler(this.btnDelete_Click);

            // Search
            this.lblKeyword.AutoSize = true;
            this.lblKeyword.Location = new System.Drawing.Point(435, 132);
            this.lblKeyword.Text = "Tìm (Tên/SĐT):";

            this.txtKeyword.Location = new System.Drawing.Point(535, 129);
            this.txtKeyword.Size = new System.Drawing.Size(140, 22);

            this.btnSearch.Location = new System.Drawing.Point(685, 125);
            this.btnSearch.Size = new System.Drawing.Size(80, 30);
            this.btnSearch.Text = "Tìm";
            this.btnSearch.Click += new EventHandler(this.btnSearch_Click);

            this.btnOpenCategories.Location = new System.Drawing.Point(625, 78);
            this.btnOpenCategories.Size = new System.Drawing.Size(140, 30);
            this.btnOpenCategories.Text = "Quản lý Danh mục";
            this.btnOpenCategories.Click += (s, e) => new FormCategoryManagement().ShowDialog();

            // dgvCustomers
            this.dgvCustomers.AllowUserToAddRows = false;
            this.dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCustomers.Location = new System.Drawing.Point(24, 170);
            this.dgvCustomers.ReadOnly = true;
            this.dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvCustomers.Size = new System.Drawing.Size(741, 260);
            this.dgvCustomers.CellClick += new DataGridViewCellEventHandler(this.dgvCustomers_CellClick);

            // FormCustomerManagement
            this.ClientSize = new System.Drawing.Size(790, 450);
            this.Controls.Add(this.lblId);
            this.Controls.Add(this.txtId);
            this.Controls.Add(this.lblCustomerName);
            this.Controls.Add(this.txtCustomerName);
            this.Controls.Add(this.lblPhoneNumber);
            this.Controls.Add(this.txtPhoneNumber);
            this.Controls.Add(this.lblAddress);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.lblRewardPoints);
            this.Controls.Add(this.nudRewardPoints);
            this.Controls.Add(this.lblMembershipRank);
            this.Controls.Add(this.cboMembershipRank);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.lblKeyword);
            this.Controls.Add(this.txtKeyword);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnOpenCategories);
            this.Controls.Add(this.dgvCustomers);
            this.Name = "FormCustomerManagement";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Quản lý Khách hàng - Mini Supermarket";
            this.Load += new EventHandler(this.FormCustomerManagement_Load);

            ((System.ComponentModel.ISupportInitialize)(this.nudRewardPoints)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }

    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public int RewardPoints { get; set; }
        public string MembershipRank { get; set; }
    }
}
