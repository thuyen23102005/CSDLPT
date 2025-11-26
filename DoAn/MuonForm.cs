using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DoAn
{
    public partial class MuonForm : Form
    {
        private readonly string _connStr;

        // Controls (class-level)
        private DataGridView dgvMuon;
        private ComboBox cbDocGia;
        private ComboBox cbSach;
        private DateTimePicker dtpMuon;
        private DateTimePicker dtpTra;
        private Button btnAdd;    // mượn
        private Button btnReturn; // trả (cập nhật ngaytra)
        private Button btnDelete; // xóa record
        private Button btnRefresh;
        private Label lblStatus;

        public MuonForm(string connStr)
        {
            _connStr = connStr ?? throw new ArgumentNullException(nameof(connStr));
            InitializeComponent();
            LoadLookups();
            LoadMuon();
        }

        private void InitializeComponent()
        {
            this.Text = "Quản lý Mượn Trả";
            this.Size = new System.Drawing.Size(900, 560);
            this.StartPosition = FormStartPosition.CenterParent;

            dgvMuon = new DataGridView()
            {
                Left = 10,
                Top = 10,
                Width = 860,
                Height = 300,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvMuon.CellClick += DgvMuon_CellClick;
            this.Controls.Add(dgvMuon);

            int left = 10, top = 320, labelWid = 80, ctrlLeft = 100, gapY = 36;

            // DocGia
            this.Controls.Add(new Label { Text = "Độc giả:", Left = left, Top = top + 6, Width = labelWid });
            cbDocGia = new ComboBox { Left = ctrlLeft, Top = top + 2, Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };
            this.Controls.Add(cbDocGia);

            // Sach
            this.Controls.Add(new Label { Text = "Sách:", Left = left, Top = top + gapY + 6, Width = labelWid });
            cbSach = new ComboBox { Left = ctrlLeft, Top = top + gapY + 2, Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };
            this.Controls.Add(cbSach);

            // Ngày mượn
            this.Controls.Add(new Label { Text = "Ngày mượn:", Left = 380, Top = top + 6, Width = labelWid });
            dtpMuon = new DateTimePicker { Left = 460, Top = top + 2, Width = 200, Format = DateTimePickerFormat.Short };
            this.Controls.Add(dtpMuon);

            // Ngày trả
            this.Controls.Add(new Label { Text = "Ngày trả:", Left = 380, Top = top + gapY + 6, Width = labelWid });
            dtpTra = new DateTimePicker { Left = 460, Top = top + gapY + 2, Width = 200, Format = DateTimePickerFormat.Short };
            dtpTra.Checked = false;
            dtpTra.ShowCheckBox = true; // allow empty date (unchecked)
            this.Controls.Add(dtpTra);

            // Buttons
            btnAdd = new Button { Text = "Mượn (Add)", Left = 700, Top = top + 2, Width = 160 };
            btnAdd.Click += BtnAdd_Click;
            this.Controls.Add(btnAdd);

            btnReturn = new Button { Text = "Trả (Set Ngày trả)", Left = 700, Top = top + gapY + 2, Width = 160 };
            btnReturn.Click += BtnReturn_Click;
            this.Controls.Add(btnReturn);

            btnDelete = new Button { Text = "Xóa", Left = 700, Top = top + gapY * 2 + 2, Width = 160 };
            btnDelete.Click += BtnDelete_Click;
            this.Controls.Add(btnDelete);

            btnRefresh = new Button { Text = "Làm mới", Left = 700, Top = top + gapY * 3 + 2, Width = 160 };
            btnRefresh.Click += BtnRefresh_Click;
            this.Controls.Add(btnRefresh);

            lblStatus = new Label { Text = "Trạng thái...", Left = 10, Top = 480, Width = 860, Height = 40 };
            this.Controls.Add(lblStatus);
        }

        // Load docgia and sach lists into comboboxes (from this server)
        private void LoadLookups()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(_connStr))
                {
                    cn.Open();

                    // DocGia: madg, tendg
                    using (SqlCommand cmd = new SqlCommand("SELECT madg, tendg FROM docgia ORDER BY madg", cn))
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dtDoc = new DataTable();
                        da.Fill(dtDoc);
                        cbDocGia.DisplayMember = "tendg";
                        cbDocGia.ValueMember = "madg";
                        cbDocGia.DataSource = dtDoc;
                    }

                    // Sach: masach, tensach
                    using (SqlCommand cmd = new SqlCommand("SELECT masach, tensach FROM sach ORDER BY masach", cn))
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dtSach = new DataTable();
                        da.Fill(dtSach);
                        cbSach.DisplayMember = "tensach";
                        cbSach.ValueMember = "masach";
                        cbSach.DataSource = dtSach;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi nạp danh sách Độc giả/Sách: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Load muon table (join to show names)
        private void LoadMuon()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(_connStr))
                {
                    string sql = @"
                                SELECT m.madg, d.tendg, m.masach, s.tensach, m.ngaymuon, m.ngaytra
                                FROM muon m
                                LEFT JOIN docgia d ON m.madg = d.madg
                                LEFT JOIN sach s ON m.masach = s.masach
                                ORDER BY m.ngaymuon DESC, m.madg, m.masach";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, cn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvMuon.DataSource = dt;
                        lblStatus.Text = $"Đã nạp {dt.Rows.Count} bản ghi mượn.";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi nạp dữ liệu mượn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Click chọn dòng -> điền controls
        private void DgvMuon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = ((DataTable)dgvMuon.DataSource).Rows[e.RowIndex];

            string madg = row["madg"]?.ToString();
            string masach = row["masach"]?.ToString();
            DateTime ngaymuon;
            DateTime.TryParse(row["ngaymuon"]?.ToString(), out ngaymuon);
            object ngaytraObj = row["ngaytra"];

            // set comboboxes to corresponding values (if exist in DataSource)
            if (cbDocGia.DataSource != null)
            {
                try { cbDocGia.SelectedValue = madg; } catch { /* ignore if not exists */ }
            }
            if (cbSach.DataSource != null)
            {
                try { cbSach.SelectedValue = masach; } catch { }
            }
            dtpMuon.Value = (ngaymuon.Year < 1900) ? DateTime.Now : ngaymuon;

            if (ngaytraObj == DBNull.Value || string.IsNullOrEmpty(ngaytraObj?.ToString()))
            {
                dtpTra.Checked = false;
            }
            else
            {
                DateTime ngaytra;
                if (DateTime.TryParse(ngaytraObj.ToString(), out ngaytra))
                {
                    dtpTra.Value = ngaytra;
                    dtpTra.Checked = true;
                }
                else dtpTra.Checked = false;
            }
        }

        // Add borrow: insert new record (madg, masach, ngaymuon)
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (cbDocGia.SelectedValue == null || cbSach.SelectedValue == null)
            {
                MessageBox.Show("Chọn Độc giả và Sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string madg = cbDocGia.SelectedValue.ToString();
            string masach = cbSach.SelectedValue.ToString();
            DateTime ngaymuon = dtpMuon.Value.Date;

            // check if the exact PK exists
            try
            {
                using (SqlConnection cn = new SqlConnection(_connStr))
                using (SqlCommand check = new SqlCommand("SELECT COUNT(*) FROM muon WHERE madg=@madg AND masach=@masach AND ngaymuon=@ngaymuon", cn))
                {
                    check.Parameters.AddWithValue("@madg", madg);
                    check.Parameters.AddWithValue("@masach", masach);
                    check.Parameters.AddWithValue("@ngaymuon", ngaymuon);
                    cn.Open();
                    int cnt = (int)check.ExecuteScalar();
                    if (cnt > 0)
                    {
                        MessageBox.Show("Bản ghi mượn này đã tồn tại (khóa chính trùng).", "Trùng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                using (SqlConnection cn = new SqlConnection(_connStr))
                using (SqlCommand cmd = new SqlCommand("INSERT INTO muon(madg, masach, ngaymuon, ngaytra) VALUES(@madg,@masach,@ngaymuon, NULL)", cn))
                {
                    cmd.Parameters.AddWithValue("@madg", madg);
                    cmd.Parameters.AddWithValue("@masach", masach);
                    cmd.Parameters.AddWithValue("@ngaymuon", ngaymuon);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadMuon();
                lblStatus.Text = $"Đã thêm mượn: {madg} - {masach} ({ngaymuon:yyyy-MM-dd})";
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi SQL khi thêm mượn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm mượn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Return: cập nhật ngaytra cho record đã chọn
        private void BtnReturn_Click(object sender, EventArgs e)
        {
            if (dgvMuon.CurrentRow == null)
            {
                MessageBox.Show("Chọn bản ghi mượn để trả.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = ((DataTable)dgvMuon.DataSource).Rows[dgvMuon.CurrentRow.Index];
            string madg = row["madg"].ToString();
            string masach = row["masach"].ToString();
            DateTime ngaymuon = DateTime.Parse(row["ngaymuon"].ToString());

            if (!dtpTra.Checked)
            {
                MessageBox.Show("Chọn ngày trả (tick hộp ngày trả).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DateTime ngaytra = dtpTra.Value.Date;

            try
            {
                using (SqlConnection cn = new SqlConnection(_connStr))
                using (SqlCommand cmd = new SqlCommand("UPDATE muon SET ngaytra=@ngaytra WHERE madg=@madg AND masach=@masach AND ngaymuon=@ngaymuon", cn))
                {
                    cmd.Parameters.AddWithValue("@ngaytra", ngaytra);
                    cmd.Parameters.AddWithValue("@madg", madg);
                    cmd.Parameters.AddWithValue("@masach", masach);
                    cmd.Parameters.AddWithValue("@ngaymuon", ngaymuon);
                    cn.Open();
                    int r = cmd.ExecuteNonQuery();
                    if (r > 0)
                    {
                        LoadMuon();
                        lblStatus.Text = $"Đã cập nhật ngày trả: {madg} - {masach} => {ngaytra:yyyy-MM-dd}";
                    }
                    else MessageBox.Show("Không tìm thấy bản ghi để cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật ngày trả: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Delete record
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMuon.CurrentRow == null)
            {
                MessageBox.Show("Chọn bản ghi để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = ((DataTable)dgvMuon.DataSource).Rows[dgvMuon.CurrentRow.Index];
            string madg = row["madg"].ToString();
            string masach = row["masach"].ToString();
            DateTime ngaymuon = DateTime.Parse(row["ngaymuon"].ToString());

            if (MessageBox.Show($"Xóa mượn: {madg} - {masach} ({ngaymuon:yyyy-MM-dd}) ?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection cn = new SqlConnection(_connStr))
                using (SqlCommand cmd = new SqlCommand("DELETE FROM muon WHERE madg=@madg AND masach=@masach AND ngaymuon=@ngaymuon", cn))
                {
                    cmd.Parameters.AddWithValue("@madg", madg);
                    cmd.Parameters.AddWithValue("@masach", masach);
                    cmd.Parameters.AddWithValue("@ngaymuon", ngaymuon);
                    cn.Open();
                    int r = cmd.ExecuteNonQuery();
                    if (r > 0)
                    {
                        LoadMuon();
                        lblStatus.Text = $"Đã xóa mượn {madg} - {masach} ({ngaymuon:yyyy-MM-dd})";
                    }
                    else MessageBox.Show("Không tìm thấy bản ghi để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            dtpTra.Checked = false;
            dtpMuon.Value = DateTime.Now;
            LoadLookups();
            LoadMuon();
            lblStatus.Text = "Đã làm mới.";
        }
    }
}
