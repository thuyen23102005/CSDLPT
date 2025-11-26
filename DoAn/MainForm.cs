using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn
{
    public partial class MainForm : Form
    {
        // UI controls
        private Label lblUser, lblPass, lblServer;
        private TextBox txtUser, txtLog;
        private TextBox txtPass;
        private ComboBox cbServer;
        private Button btnRegister, btnLogin;
        private Panel pnlTop;

        // Connection strings (SỬA THEO MÔI TRƯỜNG CỦA BẠN)
        // connAuth => MT01 AuthDB (nơi chứa bảng Accounts + sp_accounts_register, sp_accounts_login)
        // connMT02 / connMT03 => kết nối tới database QL_ThuVien trên MT02 / MT03 (service account)
        private string connAuth = @"Data Source=DESKTOP-G1E89FR\MT01;Initial Catalog=QL_ThuVien;User ID=sa;Password=123456;TrustServerCertificate=True;";
        private string connMT02 = @"Data Source=DESKTOP-G1E89FR\MT02;Initial Catalog=QL_ThuVien;User ID=sa;Password=123456;TrustServerCertificate=True;";
        private string connMT03 = @"Data Source=DESKTOP-G1E89FR\MT03;Initial Catalog=QL_ThuVien;User ID=sa;Password=123456;TrustServerCertificate=True;";

        public MainForm()
        {
            InitializeComponent();
        }
        private void Log(string msg)
        {
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}{Environment.NewLine}");
        }

        // Register: call sp_accounts_register on AuthDB
        private void BtnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string pwd = txtPass.Text;
            string preferred = cbServer.SelectedItem.ToString();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(pwd))
            {
                MessageBox.Show("Vui lòng nhập username và password.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection cn = new SqlConnection(connAuth))
                using (SqlCommand cmd = new SqlCommand("sp_accounts_register", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", pwd);
                    cmd.Parameters.AddWithValue("@fullname", username);
                    cmd.Parameters.AddWithValue("@preferred_server", preferred);

                    cn.Open();
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            Log($"Registered: {r["Username"]}, preferred={r["PreferredServer"]}");
                            MessageBox.Show($"Đăng ký thành công: {r["Username"]}", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            Log("Registered (no resultset).");
                            MessageBox.Show("Đăng ký thành công.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                Log("SQL Error (register): " + ex.Message);
                MessageBox.Show("Lỗi khi đăng ký: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                Log("Error (register): " + ex.Message);
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Login: call sp_accounts_login on AuthDB. On success, open connection to MT02/MT03 (demo)
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string pwd = txtPass.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(pwd))
            {
                MessageBox.Show("Vui lòng nhập username và password.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection cn = new SqlConnection(connAuth))
                using (SqlCommand cmd = new SqlCommand("sp_accounts_login", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", pwd);

                    cn.Open();
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (!r.Read())
                        {
                            Log("Login failed: no result.");
                            MessageBox.Show("Đăng nhập thất bại.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // ... sau khi đọc PreferredServer từ reader
                        string preferred = r["PreferredServer"] as string;
                        Log($"Login OK user={r["Username"]}, preferred={preferred}");

                        // chọn connection string đúng server (dùng connMT02/connMT03 đã có trong MainForm)
                        string connSelected;
                        if (!string.IsNullOrEmpty(preferred))
                        {
                            connSelected = (preferred == "MT02") ? connMT02 : connMT03;
                        }
                        else
                        {
                            // nếu preferred null -> dùng combobox chọn server
                            string chosen = cbServer.SelectedItem?.ToString() ?? "MT02";
                            connSelected = (chosen == "MT02") ? connMT02 : connMT03;
                        }

                        // MỞ FORM TRANG CHỦ — TRUYỀN CẢ username, preferred, và connSelected
                        HomeForm home = new HomeForm(username, preferred, connSelected);
                        home.Show();
                        this.Hide();
                        return;  // quan trọng để không chạy xuống TestOpenTargetConnection!
                    }
                }
            }
            catch (SqlException ex)
            {
                Log("SQL Error (login): " + ex.Message);
                MessageBox.Show("Lỗi đăng nhập: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                Log("Error (login): " + ex.Message);
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
