using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DoAn
{
    public partial class TacGia : Form
    {
        private string _connStr;
        private string _chuyenmon; // DT hoặc MT
        private DataTable dt;

        // --- KHAI BÁO CLASS-LEVEL CONTROLS ---
        private DataGridView dgvTG;
        private TextBox txtMa, txtTen;
        private Label lblStatus;

        public TacGia(string connStr, string chuyenmon)
        {
            _connStr = connStr ?? throw new ArgumentNullException(nameof(connStr));
            _chuyenmon = chuyenmon;
            InitializeComponent();
            LoadTacGia();
        }

        private void InitializeComponent()
        {
            this.Text = "Quản lý Tác Giả";
            this.Size = new System.Drawing.Size(600, 450);
            this.StartPosition = FormStartPosition.CenterScreen;

            // --- DataGridView ---
            dgvTG = new DataGridView()
            {
                Dock = DockStyle.Top,
                Height = 250,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvTG.CellClick += Dgv_CellClick;
            this.Controls.Add(dgvTG);

            // --- TextBox Mã ---
            Label lblMa = new Label() { Text = "Mã TG:", Left = 20, Top = 270, Width = 80 };
            txtMa = new TextBox() { Left = 100, Top = 268, Width = 120 };
            this.Controls.Add(lblMa);
            this.Controls.Add(txtMa);

            // --- TextBox Tên ---
            Label lblTen = new Label() { Text = "Tên TG:", Left = 20, Top = 300, Width = 80 };
            txtTen = new TextBox() { Left = 100, Top = 298, Width = 250 };
            this.Controls.Add(lblTen);
            this.Controls.Add(txtTen);

            // --- Buttons ---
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

        private void LoadTacGia()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(_connStr))
                {
                    string sql = "SELECT * FROM tacgia WHERE chuyenmon=@cm ORDER BY matg";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, cn))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@cm", _chuyenmon);
                        dt = new DataTable();
                        da.Fill(dt);
                        dgvTG.DataSource = dt;  // <-- giờ ok vì dgvTG là class-level
                        lblStatus.Text = $"Đã nạp {dt.Rows.Count} tác giả (chuyên môn {_chuyenmon}).";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi nạp danh sách tác giả: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataRow row = ((DataTable)dgvTG.DataSource).Rows[e.RowIndex];
                txtMa.Text = row["matg"].ToString();
                txtTen.Text = row["tentg"].ToString();
            }
        }

        // ----------------- HELPERS -----------------
        // Lấy connection "server khác" dựa trên _connStr
        private string GetOtherConnection()
        {
            if (string.IsNullOrEmpty(_connStr)) return null;
            if (_connStr.IndexOf(@"\MT02", StringComparison.OrdinalIgnoreCase) >= 0)
                return @"Data Source=DESKTOP-G1E89FR\MT03;Initial Catalog=QL_ThuVien;User ID=sa;Password=123456;TrustServerCertificate=True;";
            if (_connStr.IndexOf(@"\MT03", StringComparison.OrdinalIgnoreCase) >= 0)
                return @"Data Source=DESKTOP-G1E89FR\MT02;Initial Catalog=QL_ThuVien;User ID=sa;Password=123456;TrustServerCertificate=True;";
            // fallback: nếu không xác định, trả MT02 làm "other"
            return @"Data Source=DESKTOP-G1E89FR\MT02;Initial Catalog=QL_ThuVien;User ID=sa;Password=123456;TrustServerCertificate=True;";
        }

        // Kiểm tra matg tồn tại trên server connStr
        private bool ExistsMatgInServer(string connStr, string matg)
        {
            if (string.IsNullOrEmpty(matg)) return false;
            try
            {
                using (SqlConnection cn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM tacgia WHERE matg = @k", cn))
                {
                    cmd.Parameters.AddWithValue("@k", matg);
                    cn.Open();
                    int c = (int)cmd.ExecuteScalar();
                    return c > 0;
                }
            }
            catch
            {
                // nếu lỗi kết nối, trả false (bạn có thể thay bằng throw để debug)
                return false;
            }
        }

        // ----------------- BUTTONS (CẬP NHẬT LOGIC) -----------------

        // Thêm: kiểm tra matg chưa tồn tại ở server hiện tại và server khác
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            string ma = txtMa.Text.Trim();
            string ten = txtTen.Text.Trim();

            if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten))
            {
                MessageBox.Show("Nhập đủ thông tin (Mã & Tên).", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connOther = GetOtherConnection();

            bool existsCurrent = ExistsMatgInServer(_connStr, ma);
            bool existsOther = !string.IsNullOrEmpty(connOther) && ExistsMatgInServer(connOther, ma);

            if (existsCurrent || existsOther)
            {
                MessageBox.Show($"Mã tác giả '{ma}' đã tồn tại trên một server (không thể thêm).", "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection cn = new SqlConnection(_connStr))
                using (SqlCommand cmd = new SqlCommand("INSERT INTO tacgia(matg, tentg, chuyenmon) VALUES(@ma, @ten, @cm)", cn))
                {
                    cmd.Parameters.AddWithValue("@ma", ma);
                    cmd.Parameters.AddWithValue("@ten", ten);
                    cmd.Parameters.AddWithValue("@cm", _chuyenmon);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadTacGia();
                lblStatus.Text = $"Đã thêm tác giả {ma}.";
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi SQL khi thêm tác giả: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm tác giả: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sửa: chỉ sửa trên server hiện tại; nếu bản ghi thuộc server khác => thông báo
        private void BtnEdit_Click(object sender, EventArgs e)
        {
            string ma = txtMa.Text.Trim();
            string ten = txtTen.Text.Trim();

            if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten))
            {
                MessageBox.Show("Chọn tác giả và nhập tên mới.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connOther = GetOtherConnection();
            bool existsCurrent = ExistsMatgInServer(_connStr, ma);
            bool existsOther = !string.IsNullOrEmpty(connOther) && ExistsMatgInServer(connOther, ma);

            if (!existsCurrent && existsOther)
            {
                MessageBox.Show($"Tác giả {ma} nằm trên server khác. Vui lòng thao tác trên server chứa tác giả đó.", "Không thể sửa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection cn = new SqlConnection(_connStr))
                using (SqlCommand cmd = new SqlCommand("UPDATE tacgia SET tentg = @ten WHERE matg = @ma AND chuyenmon = @cm", cn))
                {
                    cmd.Parameters.AddWithValue("@ma", ma);
                    cmd.Parameters.AddWithValue("@ten", ten);
                    cmd.Parameters.AddWithValue("@cm", _chuyenmon);
                    cn.Open();
                    int r = cmd.ExecuteNonQuery();
                    if (r > 0)
                    {
                        LoadTacGia();
                        lblStatus.Text = $"Đã sửa tác giả {ma}.";
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy tác giả để sửa trên server hiện tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi SQL khi sửa tác giả: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa tác giả: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xóa: chỉ xóa trên server hiện tại
        private void BtnDel_Click(object sender, EventArgs e)
        {
            string ma = txtMa.Text.Trim();
            if (string.IsNullOrEmpty(ma))
            {
                MessageBox.Show("Chọn tác giả để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connOther = GetOtherConnection();
            bool existsCurrent = ExistsMatgInServer(_connStr, ma);
            bool existsOther = !string.IsNullOrEmpty(connOther) && ExistsMatgInServer(connOther, ma);

            if (!existsCurrent && existsOther)
            {
                MessageBox.Show($"Tác giả {ma} nằm trên server khác. Vui lòng thao tác trên server chứa tác giả đó.", "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa tác giả {ma}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection cn = new SqlConnection(_connStr))
                using (SqlCommand cmd = new SqlCommand("DELETE FROM tacgia WHERE matg = @ma AND chuyenmon = @cm", cn))
                {
                    cmd.Parameters.AddWithValue("@ma", ma);
                    cmd.Parameters.AddWithValue("@cm", _chuyenmon);
                    cn.Open();
                    int r = cmd.ExecuteNonQuery();
                    if (r > 0)
                    {
                        LoadTacGia();
                        lblStatus.Text = $"Đã xóa tác giả {ma}.";
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy tác giả để xóa trên server hiện tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi SQL khi xóa tác giả: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa tác giả: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            txtMa.Text = "";
            txtTen.Text = "";
            LoadTacGia();
        }
    }
}
