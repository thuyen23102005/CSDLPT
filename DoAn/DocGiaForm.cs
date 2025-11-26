using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DoAn
{
    public partial class DocGiaForm : Form
    {
        private string _connStr;
        private string _preferredServer;
        private DataTable dt;

        public DocGiaForm(string connStr, string preferredServer)
        {
            _connStr = connStr;
            _preferredServer = preferredServer;
            InitializeComponent();
            LoadDocGia();
        }

        private void InitializeComponent()
        {
            this.Text = "Quản lý Độc Giả";
            this.Size = new System.Drawing.Size(700, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            // DataGridView
            DataGridView dgv = new DataGridView()
            {
                Name = "dgvDocGia",
                Dock = DockStyle.Top,
                Height = 250,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgv.CellClick += Dgv_CellClick;
            this.Controls.Add(dgv);

            // Labels & TextBoxes
            Label lblMa = new Label() { Text = "Mã ĐG:", Left = 20, Top = 270, Width = 80 };
            TextBox txtMa = new TextBox() { Name = "txtMa", Left = 100, Top = 268, Width = 120 };
            this.Controls.Add(lblMa); this.Controls.Add(txtMa);

            Label lblTen = new Label() { Text = "Tên ĐG:", Left = 20, Top = 300, Width = 80 };
            TextBox txtTen = new TextBox() { Name = "txtTen", Left = 100, Top = 298, Width = 250 };
            this.Controls.Add(lblTen); this.Controls.Add(txtTen);

            Label lblDTG = new Label() { Text = "Đối tượng:", Left = 20, Top = 330, Width = 80 };
            ComboBox cbDoiTuong = new ComboBox() { Name = "cbDoiTuong", Left = 100, Top = 328, Width = 120 };
            cbDoiTuong.Items.AddRange(new string[] { "HS", "SV" });
            this.Controls.Add(lblDTG); this.Controls.Add(cbDoiTuong);

            // Buttons
            Button btnAdd = new Button() { Text = "Thêm", Left = 400, Top = 270, Width = 100 };
            btnAdd.Click += BtnAdd_Click; this.Controls.Add(btnAdd);

            Button btnEdit = new Button() { Text = "Sửa", Left = 400, Top = 310, Width = 100 };
            btnEdit.Click += BtnEdit_Click; this.Controls.Add(btnEdit);

            Button btnDel = new Button() { Text = "Xóa", Left = 400, Top = 350, Width = 100 };
            btnDel.Click += BtnDel_Click; this.Controls.Add(btnDel);

            Button btnRefresh = new Button() { Text = "Làm mới", Left = 400, Top = 390, Width = 100 };
            btnRefresh.Click += BtnRefresh_Click; this.Controls.Add(btnRefresh);

            Label lblStatus = new Label() { Name = "lblStatus", Left = 20, Top = 420, Width = 500 };
            this.Controls.Add(lblStatus);
        }

        private void LoadDocGia()
        {
            using (SqlConnection cn = new SqlConnection(_connStr))
            {
                string sql = "SELECT * FROM docgia";
                using (SqlDataAdapter da = new SqlDataAdapter(sql, cn))
                {
                    dt = new DataTable();
                    da.Fill(dt);
                    ((DataGridView)this.Controls["dgvDocGia"]).DataSource = dt;
                }
            }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridView dgv = (DataGridView)sender;
                DataRow row = ((DataTable)dgv.DataSource).Rows[e.RowIndex];
                this.Controls["txtMa"].Text = row["madg"].ToString();
                this.Controls["txtTen"].Text = row["tendg"].ToString();
                this.Controls["cbDoiTuong"].Text = row["doituong"].ToString();
            }
        }

        private string GetConnectionString(string server)
        {
            if (server == "MT02")
                return @"Data Source=DESKTOP-G1E89FR\MT02;Initial Catalog=QL_ThuVien;User ID=sa;Password=123456;TrustServerCertificate=True;";
            if (server == "MT03")
                return @"Data Source=DESKTOP-G1E89FR\MT03;Initial Catalog=QL_ThuVien;User ID=sa;Password=123456;TrustServerCertificate=True;";
            return _connStr; // fallback
        }

        private string TargetServerByDoiTuong(string dtg)
        {
            if (dtg == "HS") return "MT02";
            if (dtg == "SV") return "MT03";
            return _preferredServer;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            string ma = this.Controls["txtMa"].Text.Trim();
            string ten = this.Controls["txtTen"].Text.Trim();
            string dtg = this.Controls["cbDoiTuong"].Text;

            if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten) || string.IsNullOrEmpty(dtg))
            {
                MessageBox.Show("Nhập đầy đủ thông tin.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string targetServer = TargetServerByDoiTuong(dtg);
            string connTarget = GetConnectionString(targetServer);

            try
            {
                using (SqlConnection cn = new SqlConnection(connTarget))
                using (SqlCommand cmd = new SqlCommand("INSERT INTO docgia(madg,tendg,doituong) VALUES(@ma,@ten,@dtg)", cn))
                {
                    cmd.Parameters.AddWithValue("@ma", ma);
                    cmd.Parameters.AddWithValue("@ten", ten);
                    cmd.Parameters.AddWithValue("@dtg", dtg);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
                LoadDocGia();
                ((Label)this.Controls["lblStatus"]).Text = $"Đã thêm ĐG: {ma} - {ten}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            string ma = this.Controls["txtMa"].Text.Trim();
            string ten = this.Controls["txtTen"].Text.Trim();
            string dtg = this.Controls["cbDoiTuong"].Text;

            if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten) || string.IsNullOrEmpty(dtg))
            {
                MessageBox.Show("Chọn ĐG để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string targetServer = TargetServerByDoiTuong(dtg);
            string connTarget = GetConnectionString(targetServer);

            try
            {
                if (connTarget != _connStr)
                {
                    // Xóa trên server cũ
                    using (SqlConnection cnOld = new SqlConnection(_connStr))
                    using (SqlCommand cmdOld = new SqlCommand("DELETE FROM docgia WHERE madg=@ma", cnOld))
                    {
                        cmdOld.Parameters.AddWithValue("@ma", ma);
                        cnOld.Open();
                        cmdOld.ExecuteNonQuery();
                    }

                    // Thêm trên server mới
                    using (SqlConnection cnNew = new SqlConnection(connTarget))
                    using (SqlCommand cmdNew = new SqlCommand("INSERT INTO docgia(madg,tendg,doituong) VALUES(@ma,@ten,@dtg)", cnNew))
                    {
                        cmdNew.Parameters.AddWithValue("@ma", ma);
                        cmdNew.Parameters.AddWithValue("@ten", ten);
                        cmdNew.Parameters.AddWithValue("@dtg", dtg);
                        cnNew.Open();
                        cmdNew.ExecuteNonQuery();
                    }
                }
                else
                {
                    // Update trên cùng server
                    using (SqlConnection cn = new SqlConnection(connTarget))
                    using (SqlCommand cmd = new SqlCommand("UPDATE docgia SET tendg=@ten, doituong=@dtg WHERE madg=@ma", cn))
                    {
                        cmd.Parameters.AddWithValue("@ma", ma);
                        cmd.Parameters.AddWithValue("@ten", ten);
                        cmd.Parameters.AddWithValue("@dtg", dtg);
                        cn.Open();
                        if (cmd.ExecuteNonQuery() == 0) MessageBox.Show("Không tìm thấy ĐG để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                LoadDocGia();
                ((Label)this.Controls["lblStatus"]).Text = $"Đã sửa ĐG: {ma}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDel_Click(object sender, EventArgs e)
        {
            string ma = this.Controls["txtMa"].Text.Trim();
            if (string.IsNullOrEmpty(ma))
            {
                MessageBox.Show("Chọn ĐG để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Xóa ĐG này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection cn = new SqlConnection(_connStr))
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM docgia WHERE madg=@ma", cn))
                    {
                        cmd.Parameters.AddWithValue("@ma", ma);
                        cn.Open();
                        cmd.ExecuteNonQuery();
                    }
                    LoadDocGia();
                    ((Label)this.Controls["lblStatus"]).Text = $"Đã xóa ĐG: {ma}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            this.Controls["txtMa"].Text = "";
            this.Controls["txtTen"].Text = "";
            this.Controls["cbDoiTuong"].Text = "";
            LoadDocGia();
        }
    }
}
