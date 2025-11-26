using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DoAn
{
    public partial class Sach : Form
    {
        private string _connCurrent; // connection string của server user đang đăng nhập
        private string _connOther;   // connection string server còn lại (dùng để kiểm tra trùng masach)
        private DataTable dt;

        // Class-level controls
        private DataGridView dgvSach;
        private TextBox txtMa, txtTen, txtNam;
        private ComboBox cbMaNXB, cbMaTG;
        private Label lblStatus;

        public Sach(string connCurrent, string connOther)
        {
            _connCurrent = connCurrent ?? throw new ArgumentNullException(nameof(connCurrent));
            _connOther = connOther ?? throw new ArgumentNullException(nameof(connOther));

            InitializeComponent();
            LoadLookups(); // load NXB + TG cho combobox (từ server hiện tại)
            LoadSach();    // load sách từ server hiện tại
        }

        private void InitializeComponent()
        {
            this.Text = "Quản lý Sách";
            this.Size = new System.Drawing.Size(780, 520);
            this.StartPosition = FormStartPosition.CenterParent;

            // DataGridView
            dgvSach = new DataGridView()
            {
                Left = 10,
                Top = 10,
                Width = 740,
                Height = 260,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvSach.CellClick += Dgv_CellClick;
            this.Controls.Add(dgvSach);

            int left = 10, lblW = 80, ctrlLeft = 100, top0 = 280, gap = 36;
            int leftLabel = 20;       // vị trí label
            int leftCtrl = 120;      // vị trí textbox / combobox
            int rowH = 40;            // khoảng cách giữa các dòng

            int labelW = 90;

            // ====== Mã sách ======
            this.Controls.Add(new Label { Text = "Mã sách:", Left = leftLabel, Top = top0 + 6, Width = labelW });
            txtMa = new TextBox { Left = leftCtrl, Top = top0 + 2, Width = 180 };
            this.Controls.Add(txtMa);

            // ====== Tên sách ======
            this.Controls.Add(new Label { Text = "Tên sách:", Left = leftLabel, Top = top0 + rowH + 6, Width = labelW });
            txtTen = new TextBox { Left = leftCtrl, Top = top0 + rowH + 2, Width = 330 };
            this.Controls.Add(txtTen);

            // ====== Năm XB ======
            this.Controls.Add(new Label { Text = "Năm XB:", Left = leftLabel, Top = top0 + rowH * 2 + 6, Width = labelW });
            txtNam = new TextBox { Left = leftCtrl, Top = top0 + rowH * 2 + 2, Width = 120 };
            this.Controls.Add(txtNam);

            // ====== Nhà xuất bản ======
            this.Controls.Add(new Label { Text = "NXB:", Left = leftCtrl + 200, Top = top0 + 6, Width = 50 });
            cbMaNXB = new ComboBox { Left = leftCtrl + 250, Top = top0 + 2, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            this.Controls.Add(cbMaNXB);

            // ====== Tác giả ======
            this.Controls.Add(new Label { Text = "Tác giả:", Left = leftCtrl + 350, Top = top0 + rowH + 6, Width = 60 });
            cbMaTG = new ComboBox { Left = leftCtrl + 410, Top = top0 + rowH + 2, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            this.Controls.Add(cbMaTG);

            // Buttons
            Button btnAdd = new Button { Text = "Thêm", Left = 100, Top = top0 + gap * 3 + 6, Width = 100 };
            btnAdd.Click += BtnAdd_Click;
            this.Controls.Add(btnAdd);

            Button btnEdit = new Button { Text = "Sửa", Left = 220, Top = top0 + gap * 3 + 6, Width = 100 };
            btnEdit.Click += BtnEdit_Click;
            this.Controls.Add(btnEdit);

            Button btnDel = new Button { Text = "Xóa", Left = 340, Top = top0 + gap * 3 + 6, Width = 100 };
            btnDel.Click += BtnDel_Click;
            this.Controls.Add(btnDel);

            Button btnRefresh = new Button { Text = "Làm mới", Left = 460, Top = top0 + gap * 3 + 6, Width = 100 };
            btnRefresh.Click += BtnRefresh_Click;
            this.Controls.Add(btnRefresh);

            lblStatus = new Label { Left = 10, Top = top0 + gap * 4 + 10, Width = 740, Height = 40, Text = "Trạng thái..." };
            this.Controls.Add(lblStatus);
        }

        // Load danh sách NXB & TacGia từ server hiện tại để chọn
        private void LoadLookups()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(_connCurrent))
                {
                    cn.Open();

                    // NXB
                    using (SqlCommand cmd = new SqlCommand("SELECT manxb, tennxb FROM nhaxb ORDER BY manxb", cn))
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dtNXB = new DataTable();
                        da.Fill(dtNXB);
                        cbMaNXB.DisplayMember = "tennxb";
                        cbMaNXB.ValueMember = "manxb";
                        cbMaNXB.DataSource = dtNXB;
                    }

                    // TacGia
                    using (SqlCommand cmd = new SqlCommand("SELECT matg, tentg FROM tacgia ORDER BY matg", cn))
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dtTG = new DataTable();
                        da.Fill(dtTG);
                        cbMaTG.DisplayMember = "tentg";
                        cbMaTG.ValueMember = "matg";
                        cbMaTG.DataSource = dtTG;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi nạp NXB/TG: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Load sách chỉ từ server hiện tại
        private void LoadSach()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(_connCurrent))
                {
                    string sql = @"SELECT masach, tensach, namxb, manxb, matg FROM sach ORDER BY masach";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, cn))
                    {
                        dt = new DataTable();
                        da.Fill(dt);
                        dgvSach.DataSource = dt;
                        lblStatus.Text = $"Đã nạp {dt.Rows.Count} sách (server hiện tại).";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi nạp danh sách sách: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Kiểm tra masach có tồn tại trên connection cụ thể
        private bool ExistsMasachInServer(string connStr, string masach)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM sach WHERE masach=@ma", cn))
                {
                    cmd.Parameters.AddWithValue("@ma", masach);
                    cn.Open();
                    int cnt = (int)cmd.ExecuteScalar();
                    return cnt > 0;
                }
            }
            catch
            {
                // nếu có lỗi kết nối, tính là không tồn tại (hoặc bạn có thể báo lỗi)
                return false;
            }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = ((DataTable)dgvSach.DataSource).Rows[e.RowIndex];

            txtMa.Text = row["masach"]?.ToString();
            txtTen.Text = row["tensach"]?.ToString();
            txtNam.Text = row["namxb"]?.ToString();

            string manxb = row["manxb"]?.ToString();
            string matg = row["matg"]?.ToString();

            try { cbMaNXB.SelectedValue = manxb; } catch { cbMaNXB.SelectedIndex = -1; }
            try { cbMaTG.SelectedValue = matg; } catch { cbMaTG.SelectedIndex = -1; }
        }

        // Thêm sách: kiểm tra masach không tồn tại ở cả 2 server, và manxb/matg phải tồn tại ở server hiện tại
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            string ma = txtMa.Text.Trim();
            string ten = txtTen.Text.Trim();
            string namText = txtNam.Text.Trim();
            string nxb = cbMaNXB.SelectedValue?.ToString();
            string tg = cbMaTG.SelectedValue?.ToString();

            if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten) || string.IsNullOrEmpty(namText) || string.IsNullOrEmpty(nxb) || string.IsNullOrEmpty(tg))
            {
                MessageBox.Show("Vui lòng nhập đủ thông tin (mã, tên, năm, NXB, TG).", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(namText, out int namxb))
            {
                MessageBox.Show("Năm XB phải là số nguyên.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // kiểm tra masach tồn tại trên server hiện tại hoặc server khác
            if (ExistsMasachInServer(_connCurrent, ma) || ExistsMasachInServer(_connOther, ma))
            {
                MessageBox.Show($"Mã sách '{ma}' đã tồn tại trên một server (không thể thêm).", "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // kiểm tra manxb và matg tồn tại trên server hiện tại
            if (!LookupExistsInCurrent("nhaxb", "manxb", nxb))
            {
                MessageBox.Show($"Mã NXB '{nxb}' không tồn tại trên server hiện tại.", "Lỗi NXB", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!LookupExistsInCurrent("tacgia", "matg", tg))
            {
                MessageBox.Show($"Mã Tác giả '{tg}' không tồn tại trên server hiện tại.", "Lỗi Tác giả", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Insert vào server hiện tại
            try
            {
                using (SqlConnection cn = new SqlConnection(_connCurrent))
                using (SqlCommand cmd = new SqlCommand("INSERT INTO sach(masach, tensach, namxb, manxb, matg) VALUES(@ma,@ten,@nam,@nxb,@tg)", cn))
                {
                    cmd.Parameters.AddWithValue("@ma", ma);
                    cmd.Parameters.AddWithValue("@ten", ten);
                    cmd.Parameters.AddWithValue("@nam", namxb);
                    cmd.Parameters.AddWithValue("@nxb", nxb);
                    cmd.Parameters.AddWithValue("@tg", tg);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
                LoadSach();
                lblStatus.Text = $"Đã thêm sách {ma}.";
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi SQL khi thêm sách: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm sách: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // helper: kiểm tra lookup tồn tại trên server hiện tại
        private bool LookupExistsInCurrent(string table, string keyCol, string keyVal)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(_connCurrent))
                using (SqlCommand cmd = new SqlCommand($"SELECT COUNT(*) FROM {table} WHERE {keyCol} = @k", cn))
                {
                    cmd.Parameters.AddWithValue("@k", keyVal);
                    cn.Open();
                    int cnt = (int)cmd.ExecuteScalar();
                    return cnt > 0;
                }
            }
            catch
            {
                return false;
            }
        }

        // Sửa sách: chỉ sửa trên server hiện tại; nếu masach tồn tại trên server khác -> báo lỗi
        private void BtnEdit_Click(object sender, EventArgs e)
        {
            string ma = txtMa.Text.Trim();
            if (string.IsNullOrEmpty(ma))
            {
                MessageBox.Show("Chọn sách để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Nếu masach nằm trên server khác thì không cho sửa (để tránh thao tác sai server)
            if (!ExistsMasachInServer(_connCurrent, ma) && ExistsMasachInServer(_connOther, ma))
            {
                MessageBox.Show($"Sách {ma} thuộc server khác. Vui lòng thao tác trên server chứa sách đó.", "Không thể sửa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ten = txtTen.Text.Trim();
            string namText = txtNam.Text.Trim();
            string nxb = cbMaNXB.SelectedValue?.ToString();
            string tg = cbMaTG.SelectedValue?.ToString();

            if (string.IsNullOrEmpty(ten) || string.IsNullOrEmpty(namText) || string.IsNullOrEmpty(nxb) || string.IsNullOrEmpty(tg))
            {
                MessageBox.Show("Vui lòng nhập đủ thông tin (tên, năm, NXB, TG).", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(namText, out int namxb))
            {
                MessageBox.Show("Năm XB phải là số nguyên.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // kiểm lookup tồn tại
            if (!LookupExistsInCurrent("nhaxb", "manxb", nxb))
            {
                MessageBox.Show($"Mã NXB '{nxb}' không tồn tại trên server hiện tại.", "Lỗi NXB", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!LookupExistsInCurrent("tacgia", "matg", tg))
            {
                MessageBox.Show($"Mã Tác giả '{tg}' không tồn tại trên server hiện tại.", "Lỗi Tác giả", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection cn = new SqlConnection(_connCurrent))
                using (SqlCommand cmd = new SqlCommand("UPDATE sach SET tensach=@ten, namxb=@nam, manxb=@nxb, matg=@tg WHERE masach=@ma", cn))
                {
                    cmd.Parameters.AddWithValue("@ma", ma);
                    cmd.Parameters.AddWithValue("@ten", ten);
                    cmd.Parameters.AddWithValue("@nam", namxb);
                    cmd.Parameters.AddWithValue("@nxb", nxb);
                    cmd.Parameters.AddWithValue("@tg", tg);
                    cn.Open();
                    int r = cmd.ExecuteNonQuery();
                    if (r > 0)
                    {
                        LoadSach();
                        lblStatus.Text = $"Đã sửa sách {ma}.";
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy sách để sửa trên server hiện tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi SQL khi sửa sách: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa sách: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xóa sách: chỉ xóa trên server hiện tại
        private void BtnDel_Click(object sender, EventArgs e)
        {
            string ma = txtMa.Text.Trim();
            if (string.IsNullOrEmpty(ma))
            {
                MessageBox.Show("Chọn sách để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Nếu sách nằm server khác -> không xóa ở đây
            if (!ExistsMasachInServer(_connCurrent, ma) && ExistsMasachInServer(_connOther, ma))
            {
                MessageBox.Show($"Sách {ma} thuộc server khác. Vui lòng thao tác trên server chứa sách đó.", "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa sách {ma}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection cn = new SqlConnection(_connCurrent))
                using (SqlCommand cmd = new SqlCommand("DELETE FROM sach WHERE masach=@ma", cn))
                {
                    cmd.Parameters.AddWithValue("@ma", ma);
                    cn.Open();
                    int r = cmd.ExecuteNonQuery();
                    if (r > 0)
                    {
                        LoadSach();
                        lblStatus.Text = $"Đã xóa sách {ma}.";
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy sách để xóa trên server hiện tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi SQL khi xóa sách: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa sách: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            txtMa.Text = "";
            txtTen.Text = "";
            txtNam.Text = "";
            if (cbMaNXB.DataSource != null) cbMaNXB.SelectedIndex = -1;
            if (cbMaTG.DataSource != null) cbMaTG.SelectedIndex = -1;
            LoadLookups();
            LoadSach();
        }
    }
}
