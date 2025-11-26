namespace DoAn
{
    partial class HomeForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel leftPanel;
        private System.Windows.Forms.Panel topPanel;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Button btnSach;
        private System.Windows.Forms.Button btnDocGia;
        private System.Windows.Forms.Button btnMuon;
        private System.Windows.Forms.Button btnNXB;
        private System.Windows.Forms.Button btnTacGia;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel contentPanel;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.leftPanel = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnTacGia = new System.Windows.Forms.Button();
            this.btnNXB = new System.Windows.Forms.Button();
            this.btnMuon = new System.Windows.Forms.Button();
            this.btnDocGia = new System.Windows.Forms.Button();
            this.btnSach = new System.Windows.Forms.Button();

            this.topPanel = new System.Windows.Forms.Panel();
            this.lblWelcome = new System.Windows.Forms.Label();

            this.contentPanel = new System.Windows.Forms.Panel();

            // 
            // leftPanel
            // 
            this.leftPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.leftPanel.Width = 170;
            this.leftPanel.Padding = new System.Windows.Forms.Padding(8);
            this.leftPanel.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);

            // Buttons layout on leftPanel
            int btnWidth = 150;
            int btnHeight = 36;
            int leftMargin = 10;
            int topStart = 10;
            int gap = 8;

            // btnSach
            this.btnSach = new System.Windows.Forms.Button();
            this.btnSach.Text = "Sách";
            this.btnSach.Width = btnWidth;
            this.btnSach.Height = btnHeight;
            this.btnSach.Left = leftMargin;
            this.btnSach.Top = topStart;
            this.btnSach.Click += new System.EventHandler(this.btnSach_Click);

            // btnDocGia
            this.btnDocGia = new System.Windows.Forms.Button();
            this.btnDocGia.Text = "Độc giả";
            this.btnDocGia.Width = btnWidth;
            this.btnDocGia.Height = btnHeight;
            this.btnDocGia.Left = leftMargin;
            this.btnDocGia.Top = this.btnSach.Bottom + gap;
            this.btnDocGia.Click += new System.EventHandler(this.btnDocGia_Click);

            // btnMuon
            this.btnMuon = new System.Windows.Forms.Button();
            this.btnMuon.Text = "Mượn";
            this.btnMuon.Width = btnWidth;
            this.btnMuon.Height = btnHeight;
            this.btnMuon.Left = leftMargin;
            this.btnMuon.Top = this.btnDocGia.Bottom + gap;
            this.btnMuon.Click += new System.EventHandler(this.btnMuon_Click);

            // btnNXB
            this.btnNXB = new System.Windows.Forms.Button();
            this.btnNXB.Text = "Nhà XB";
            this.btnNXB.Width = btnWidth;
            this.btnNXB.Height = btnHeight;
            this.btnNXB.Left = leftMargin;
            this.btnNXB.Top = this.btnMuon.Bottom + gap;
            this.btnNXB.Click += new System.EventHandler(this.btnNXB_Click);

            // btnTacGia
            this.btnTacGia = new System.Windows.Forms.Button();
            this.btnTacGia.Text = "Tác giả";
            this.btnTacGia.Width = btnWidth;
            this.btnTacGia.Height = btnHeight;
            this.btnTacGia.Left = leftMargin;
            this.btnTacGia.Top = this.btnNXB.Bottom + gap;
            this.btnTacGia.Click += new System.EventHandler(this.btnTacGia_Click);

            // btnLogout
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnLogout.Text = "Đăng xuất";
            this.btnLogout.Width = btnWidth;
            this.btnLogout.Height = btnHeight;
            this.btnLogout.Left = leftMargin;
            this.btnLogout.Top = this.btnTacGia.Bottom + gap * 2;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // Add buttons to leftPanel
            this.leftPanel.Controls.Add(this.btnSach);
            this.leftPanel.Controls.Add(this.btnDocGia);
            this.leftPanel.Controls.Add(this.btnMuon);
            this.leftPanel.Controls.Add(this.btnNXB);
            this.leftPanel.Controls.Add(this.btnTacGia);
            this.leftPanel.Controls.Add(this.btnLogout);

            // 
            // topPanel
            // 
            this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.topPanel.Height = 70;
            this.topPanel.Padding = new System.Windows.Forms.Padding(12);
            this.topPanel.BackColor = System.Drawing.Color.White;

            // lblWelcome
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblWelcome.AutoSize = false;
            this.lblWelcome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblWelcome.Text = "Chào, [user]";

            this.topPanel.Controls.Add(this.lblWelcome);

            // 
            // contentPanel
            // 
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.BackColor = System.Drawing.Color.WhiteSmoke;
            // You can add placeholder label
            var lblPlaceholder = new System.Windows.Forms.Label();
            lblPlaceholder.Text = "Trang chủ - Chọn một chức năng bên trái để xem dữ liệu.";
            lblPlaceholder.AutoSize = false;
            lblPlaceholder.Dock = System.Windows.Forms.DockStyle.Fill;
            lblPlaceholder.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblPlaceholder.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.contentPanel.Controls.Add(lblPlaceholder);

            // 
            // HomeForm
            // 
            this.Text = "Trang Chủ - Quản lý Thư viện";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.MinimumSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.topPanel);
            this.Controls.Add(this.leftPanel);
        }

        #endregion
    }
}