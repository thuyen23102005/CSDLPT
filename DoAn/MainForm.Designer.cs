using System.Drawing;
using System.Windows.Forms;

namespace DoAn
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            this.Text = "Simple Multi-Server Login";
            this.Size = new Size(520, 380);
            this.StartPosition = FormStartPosition.CenterScreen;

            pnlTop = new Panel { Dock = DockStyle.Top, Height = 160, Padding = new Padding(10) };
            this.Controls.Add(pnlTop);

            lblUser = new Label { Text = "Username:", Left = 10, Top = 15, Width = 80 };
            txtUser = new TextBox { Left = 100, Top = 12, Width = 300 };

            lblPass = new Label { Text = "Password:", Left = 10, Top = 50, Width = 80 };
            txtPass = new TextBox { Left = 100, Top = 47, Width = 300, UseSystemPasswordChar = true };

            lblServer = new Label { Text = "Selected server:", Left = 10, Top = 85, Width = 100 };
            cbServer = new ComboBox { Left = 120, Top = 82, Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cbServer.Items.AddRange(new object[] { "MT02", "MT03" });
            cbServer.SelectedIndex = 0;

            btnRegister = new Button { Text = "Register", Left = 100, Top = 115, Width = 120 };
            btnRegister.Click += BtnRegister_Click;

            btnLogin = new Button { Text = "Login", Left = 280, Top = 115, Width = 120 };
            btnLogin.Click += BtnLogin_Click;

            pnlTop.Controls.Add(lblUser);
            pnlTop.Controls.Add(txtUser);
            pnlTop.Controls.Add(lblPass);
            pnlTop.Controls.Add(txtPass);
            pnlTop.Controls.Add(lblServer);
            pnlTop.Controls.Add(cbServer);
            pnlTop.Controls.Add(btnRegister);
            pnlTop.Controls.Add(btnLogin);

            txtLog = new TextBox { Left = 10, Top = 170, Width = 480, Height = 160, Multiline = true, ScrollBars = ScrollBars.Vertical, ReadOnly = true };
            this.Controls.Add(txtLog);
    }
        #endregion
    }
}