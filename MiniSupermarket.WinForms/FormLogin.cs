
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormLogin : Form
    {
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7087/api/")
        };

        public FormLogin()
        {
            InitializeComponent();

            // Cho phép nhập tài khoản
            txtUser.Enabled = true;
            txtUser.ReadOnly = false;
            txtUser.Visible = true;
            txtUser.TabStop = true;

            // Cho phép nhập mật khẩu
            txtPass.Enabled = true;
            txtPass.ReadOnly = false;
            txtPass.Visible = true;
            txtPass.TabStop = true;
            txtPass.UseSystemPasswordChar = true;

            btnLogin.Enabled = true;

            this.ActiveControl = txtUser;
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(username) ||
                string.IsNullOrEmpty(password))
            {
                MessageBox.Show(
                    "Vui lòng nhập đầy đủ tài khoản và mật khẩu!",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                btnLogin.Enabled = false;

                var loginData = new
                {
                    Username = username,
                    Password = password
                };

                var response = await _client.PostAsJsonAsync(
                    "auth/login", loginData);

                if (response.IsSuccessStatusCode)
                {
                    string jsonString =
                        await response.Content.ReadAsStringAsync();

                    JsonDocument doc =
                        JsonDocument.Parse(jsonString);

                    try
                    {
                        SessionManager.JwtToken =
                            doc.RootElement.GetProperty("token")
                            .GetString() ?? "";

                        SessionManager.CurrentUsername = username;

                        SessionManager.CurrentRole =
                            doc.RootElement.GetProperty("role")
                            .GetString() ?? "";
                    }
                    finally
                    {
                        doc.Dispose();
                    }

                    MessageBox.Show(
                        "Đăng nhập thành công với quyền: " +
                        SessionManager.CurrentRole,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    FormMainShell mainForm =
                        new FormMainShell();

                    this.Hide();
                    mainForm.ShowDialog();
                    this.Close();
                }
                else
                {
                    string errorMessage = "Sai tài khoản hoặc mật khẩu!";
                    try
                    {
                        string errorJson = await response.Content.ReadAsStringAsync();
                        using (JsonDocument errDoc = JsonDocument.Parse(errorJson))
                        {
                            if (errDoc.RootElement.TryGetProperty("message", out JsonElement msgElement))
                            {
                                errorMessage = msgElement.GetString() ?? errorMessage;
                            }
                        }
                    }
                    catch
                    {
                        // Giữ thông báo mặc định nếu response không phải JSON
                    }

                    MessageBox.Show(
                        errorMessage,
                        "Đăng nhập thất bại",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi kết nối đến Server: " + ex.Message,
                    "Lỗi hệ thống",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (!this.IsDisposed)
                {
                    btnLogin.Enabled = true;
                }
            }
        }

        private void txtUser_TextChanged(object sender, EventArgs e)
        {
            // Xử lý khi nội dung tài khoản thay đổi nếu cần
        }

        private void txtPass_TextChanged(object sender, EventArgs e)
        {
            // Xử lý khi nội dung mật khẩu thay đổi nếu cần
        }
    }
}
