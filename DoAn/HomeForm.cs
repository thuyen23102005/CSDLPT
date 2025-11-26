using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn
{
    public partial class HomeForm : Form
    {
        private readonly string _username;
        private readonly string _preferredServer;
        private readonly string _connStr; // thêm: giữ connection string thực tế từ MainForm
        // Biến lưu form con đang mở
        private Form activeForm = null;

        // SỬA: nhận thêm param connStr
        public HomeForm(string username, string preferredServer, string connStr)
        {
            _username = username;
            _preferredServer = preferredServer;
            _connStr = connStr ?? throw new ArgumentNullException(nameof(connStr));
            InitializeComponent();
            lblWelcome.Text = $"Chào, {_username}  — Server: {_preferredServer}";
        }
        // Nếu bạn vẫn muốn 1 fallback (không bắt buộc), giữ hàm này
        private string GetConnectionString(string server)
        {
            if (server == "MT02")
                return @"Data Source=DESKTOP-G1E89FR\MT02;Initial Catalog=QL_ThuVien;User ID=sa;Password=123456;TrustServerCertificate=True;";

            if (server == "MT03")
                return @"Data Source=DESKTOP-G1E89FR\MT03;Initial Catalog=QL_ThuVien;User ID=sa;Password=123456;TrustServerCertificate=True;";

            // fallback nếu không có
            return @"Data Source=DESKTOP-G1E89FR\MT01;Initial Catalog=QL_ThuVien;User ID=sa;Password=123456;TrustServerCertificate=True;";
        }
        // Hàm load form con vào panel
        private void OpenChildForm(Form child)
        {
            if (activeForm != null)
                activeForm.Close();

            activeForm = child;
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            contentPanel.Controls.Clear();
            contentPanel.Controls.Add(child);
            contentPanel.Tag = child;
            child.BringToFront();
            child.Show();
        }
        // Các stub event: khi làm tiếp, thay bằng mở form tương ứng
        private void btnSach_Click(object sender, EventArgs e)
        {
            // connection của server user đang đăng nhập
            string connToUse = !string.IsNullOrEmpty(_connStr) ? _connStr : GetConnectionString(_preferredServer);

            // connection server "còn lại" để dùng khi cần kiểm tra trùng mã giữa 2 server
            string connOther = (_preferredServer == "MT02") ? GetConnectionString("MT03") : GetConnectionString("MT02");

            // Tạo form Sach với current + other connection
            Sach f = new Sach(connToUse, connOther);

            // Mở trong panel contentPanel
            OpenChildForm(f);
        }
        private void btnDocGia_Click(object sender, EventArgs e)
        {
            // Chọn connection theo server đăng nhập
            string connToUse = !string.IsNullOrEmpty(_connStr) ? _connStr : GetConnectionString(_preferredServer);

            // Tạo form DocGia, truyền connection + server đăng nhập
            DocGiaForm f = new DocGiaForm(connToUse, _preferredServer);

            // Mở form con trong panel contentPanel
            OpenChildForm(f);
        }

        private void btnMuon_Click(object sender, EventArgs e)
        {
            string connToUse = !string.IsNullOrEmpty(_connStr) ? _connStr : GetConnectionString(_preferredServer);
            MuonForm f = new MuonForm(connToUse);
            OpenChildForm(f);
        }

        private void btnNXB_Click(object sender, EventArgs e)
        {
            // Chọn connection theo server
            string connToUse = !string.IsNullOrEmpty(_connStr) ? _connStr : GetConnectionString(_preferredServer);

            // Xác định thanhpho dựa trên server đăng nhập
            string thanhpho = _preferredServer == "MT02" ? "T1" : "T2";

            // Tạo form NXB, truyền connection + thanhpho
            NXB f = new NXB(connToUse, thanhpho);

            // Mở form con trong panel contentPanel
            OpenChildForm(f);
        }

        private void btnTacGia_Click(object sender, EventArgs e)
        {
            string connToUse = !string.IsNullOrEmpty(_connStr) ? _connStr : GetConnectionString(_preferredServer);

            // Lấy chuyenmon dựa theo server
            string chuyenmon = _preferredServer == "MT02" ? "DT" : "MT";

            TacGia f = new TacGia(connToUse, chuyenmon);
            OpenChildForm(f);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // Trở về Login (MainForm). Tùy bạn muốn Close hay Show login lại.
            var login = new MainForm();
            login.Show();
            this.Close();
        }
    }
}
