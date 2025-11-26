using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DoAn
{
    public partial class NXB : Form
    {
        private string _connStr;
        private string _thanhpho;
        private DataTable dt;

        // class-level controls (txtMa/txtTen trước kia là local in InitializeComponent)
        private DataGridView dgvNXB;
        private TextBox txtMa;
        private TextBox txtTen;
        private Label lblStatus;

        public NXB(string connStr, string thanhpho)
        {
            _connStr = connStr ?? throw new ArgumentNullException(nameof(connStr));
            _thanhpho = thanhpho ?? throw new ArgumentNullException(nameof(thanhpho));
            InitializeComponent();
            LoadNXB();
        }

        private void InitializeComponent()
        {
            this.Text = "Quản lý Nhà Xuất Bản";
            this.Size = new System.Drawing.Size(600, 450);
            this.StartPosition = FormStartPosition.CenterScreen;

            dgvNXB = new DataGridView()
            {
                Dock = DockStyle.Top,
                Height = 250,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvNXB.CellClick += Dgv_CellClick;
            this.Controls.Add(dgvNXB);

            Label lblMa = new Label() { Text = "Mã NXB:", Left = 20, Top = 270, Width = 80 };
            txtMa = new TextBox() { Left = 100, Top = 268, Width = 120, Name = "txtMa" };
            this.Controls.Add(lblMa); this.Controls.Add(txtMa);

            Label lblTenLabel = new Label() { Text = "Tên NXB:", Left = 20, Top = 300, Width = 80 };
            txtTen = new TextBox() { Left = 100, Top = 298, Width = 250, Name = "txtTen" };
            this.Controls.Add(lblTenLabel); this.Controls.Add(txtTen);

            Button btnAdd = new Button() { Text = "Thêm", Left = 400, Top = 270, Width = 100 };
            btnAdd.Click += BtnAdd_Click; this.Controls.Add(btnAdd);

            Button btnEdit = new Button() { Text = "Sửa", Left = 400, Top = 310, Width = 100 };
            btnEdit.Click += BtnEdit_Click; this.Controls.Add(btnEdit);

            Button btnDel = new Button() { Text = "Xóa", Left = 400, Top = 350, Width = 100 };
            btnDel.Click += BtnDel_Click; this.Controls.Add(btnDel);

            Button btnRefresh = new Button() { Text = "Làm mới", Left = 400, Top = 390, Width = 100 };
            btnRefresh.Click += BtnRefresh_Click; this.Controls.Add(btnRefresh);

            lblStatus = new Label() { Left = 20, Top = 420, Width = 520, Height = 20, Text = "" };
            this.Controls.Add(lblStatus);
        }

        private void LoadNXB()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(_connStr))
                {
                    string sql = "SELECT manxb, tennxb, thanhpho FROM nhaxb WHERE thanhpho = @tp ORDER BY manxb";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, cn))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@tp", _thanhpho);
                        dt = new DataTable();
                        da.Fill(dt);
                        dgvNXB.DataSource = dt;
                        lblStatus.Text = $"Đã nạp {dt.Rows.Count} NXB (thành phố {_thanhpho}).";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi nạp NXB: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvNXB.DataSource != null)
            {
                DataRow row = ((DataTable)dgvNXB.DataSource).Rows[e.RowIndex];
                txtMa.Text = row["manxb"].ToString();
                txtTen.Text = row["tennxb"].ToString();
            }
        }

        // --- Helpers for distributed checks ---

        // Determine other server connection string based on current _connStr
        private string GetOtherConnection()
        {
            if (string.IsNullOrEmpty(_connStr)) return null;
            if (_connStr.IndexOf(@"\MT02", StringComparison.OrdinalIgnoreCase) >= 0)
                return @"Data Source=DESKTOP-G1E89FR\MT03;Initial Catalog=QL_ThuVien;User ID=sa;Password=123456;TrustServerCertificate=True;";
            if (_connStr.IndexOf(@"\MT03", StringComparison.OrdinalIgnoreCase) >= 0)
                return @"Data Source=DESKTOP-G1E89FR\MT02;Initial Catalog=QL_ThuVien;User ID=sa;Password=123456;TrustServerCertificate=True;";
            // fallback to MT02 if cannot detect
            return @"Data Source=DESKTOP-G1E89FR\MT02;Initial Catalog=QL_ThuVien;User ID=sa;Password=123456;TrustServerCertificate=True;";
        }

        // Check if manxb exists on specific server
        private bool ExistsManxbInServer(string connStr, string manxb)
        {
            if (string.IsNullOrEmpty(manxb)) return false;
            try
            {
                using (SqlConnection cn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM nhaxb WHERE manxb = @ma", cn))
                {
                    cmd.Parameters.AddWithValue("@ma", manxb);
                    cn.Open();
                    int c = (int)cmd.ExecuteScalar();
                    return c > 0;
                }
            }
            catch
            {
                // connection error -> treat as false (or you can notify)
                return false;
            }
        }

        // Check whether any sach references this manxb on the current server
        private bool IsManxbReferencedInSach(string connStr, string manxb)
        {
            if (string.IsNullOrEmpty(manxb)) return false;
            try
            {
                using (SqlConnection cn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM sach WHERE manxb = @ma", cn))
                {
                    cmd.Parameters.AddWithValue("@ma", manxb);
                    cn.Open();
                    int c = (int)cmd.ExecuteScalar();
                    return c > 0;
                }
            }
            catch
            {
                return false;
            }
        }

        // ------------------ BtnAdd_Click ------------------
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            string ma = txtMa.Text.Trim();
            string ten = txtTen.Text.Trim();

            if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten))
            {
                MessageBox.Show("Nhập đủ thông tin (Mã + Tên).", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check exists on current and other server
            string otherConn = GetOtherConnection();
            bool existsCurrent = ExistsManxbInServer(_connStr, ma);
            bool existsOther = !string.IsNullOrEmpty(otherConn) && ExistsManxbInServer(otherConn, ma);

            if (existsCurrent || existsOther)
            {
                MessageBox.Show($"Mã NXB '{ma}' đã tồn tại trên một server. Vui lòng dùng mã khác.", "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection cn = new SqlConnection(_connStr))
                using (SqlCommand cmd = new SqlCommand("INSERT INTO nhaxb(manxb, tennxb, thanhpho) VALUES(@ma, @ten, @tp)", cn))
                {
                    cmd.Parameters.AddWithValue("@ma", ma);
                    cmd.Parameters.AddWithValue("@ten", ten);
                    cmd.Parameters.AddWithValue("@tp", _thanhpho);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadNXB();
                MessageBox.Show("Thêm thành công!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi SQL khi thêm NXB: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm NXB: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ------------------ BtnEdit_Click ------------------
        private void BtnEdit_Click(object sender, EventArgs e)
        {
            string ma = txtMa.Text.Trim();
            string ten = txtTen.Text.Trim();

            if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten))
            {
                MessageBox.Show("Chọn NXB và nhập tên mới.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string otherConn = GetOtherConnection();
            bool existsCurrent = ExistsManxbInServer(_connStr, ma);
            bool existsOther = !string.IsNullOrEmpty(otherConn) && ExistsManxbInServer(otherConn, ma);

            if (!existsCurrent && existsOther)
            {
                MessageBox.Show($"NXB {ma} thuộc server khác. Vui lòng thao tác trên server chứa NXB đó.", "Không thể sửa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection cn = new SqlConnection(_connStr))
                using (SqlCommand cmd = new SqlCommand("UPDATE nhaxb SET tennxb = @ten WHERE manxb = @ma AND thanhpho = @tp", cn))
                {
                    cmd.Parameters.AddWithValue("@ma", ma);
                    cmd.Parameters.AddWithValue("@ten", ten);
                    cmd.Parameters.AddWithValue("@tp", _thanhpho);
                    cn.Open();
                    int r = cmd.ExecuteNonQuery();
                    if (r > 0)
                    {
                        LoadNXB();
                        MessageBox.Show("Sửa thành công!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy NXB để sửa trên server hiện tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi SQL khi sửa NXB: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa NXB: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ------------------ BtnDel_Click ------------------
        private void BtnDel_Click(object sender, EventArgs e)
        {
            string ma = txtMa.Text.Trim();

            if (string.IsNullOrEmpty(ma))
            {
                MessageBox.Show("Chọn NXB để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string otherConn = GetOtherConnection();
            bool existsCurrent = ExistsManxbInServer(_connStr, ma);
            bool existsOther = !string.IsNullOrEmpty(otherConn) && ExistsManxbInServer(otherConn, ma);

            if (!existsCurrent && existsOther)
            {
                MessageBox.Show($"NXB {ma} thuộc server khác. Vui lòng thao tác trên server chứa NXB đó.", "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // check FK references in sach table on current server
            if (IsManxbReferencedInSach(_connStr, ma))
            {
                MessageBox.Show("Không thể xóa NXB này vì có sách tham chiếu đến NXB trên server hiện tại.", "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa NXB {ma}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection cn = new SqlConnection(_connStr))
                using (SqlCommand cmd = new SqlCommand("DELETE FROM nhaxb WHERE manxb = @ma AND thanhpho = @tp", cn))
                {
                    cmd.Parameters.AddWithValue("@ma", ma);
                    cmd.Parameters.AddWithValue("@tp", _thanhpho);
                    cn.Open();
                    int r = cmd.ExecuteNonQuery();
                    if (r > 0)
                    {
                        LoadNXB();
                        MessageBox.Show("Xóa thành công!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy NXB để xóa trên server hiện tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi SQL khi xóa NXB: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa NXB: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            txtMa.Text = "";
            txtTen.Text = "";
            LoadNXB();
        }
    }
}
