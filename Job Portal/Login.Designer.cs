namespace Job_Portal
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.guna2ShadowForm1 = new Guna.UI2.WinForms.Guna2ShadowForm(this.components);
            this.guna2AnimateWindow1 = new Guna.UI2.WinForms.Guna2AnimateWindow(this.components);
            this.guna2DragControl1 = new Guna.UI2.WinForms.Guna2DragControl(this.components);
            this.guna2ControlBox2 = new Guna.UI2.WinForms.Guna2ControlBox();
            this.guna2ControlBox1 = new Guna.UI2.WinForms.Guna2ControlBox();
            this.btn_login = new Guna.UI2.WinForms.Guna2GradientButton();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.toggle_admin = new Guna.UI2.WinForms.Guna2ToggleSwitch();
            this.pnl_login = new Guna.UI2.WinForms.Guna2ShadowPanel();
            this.Btn_ForgotPassword = new Guna.UI2.WinForms.Guna2GradientButton();
            this.txb_loginName = new Guna.UI2.WinForms.Guna2TextBox();
            this.txb_loginPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pnl_login.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.BorderRadius = 20;
            this.guna2Elipse1.TargetControl = this;
            // 
            // guna2ShadowForm1
            // 
            this.guna2ShadowForm1.TargetForm = this;
            // 
            // guna2AnimateWindow1
            // 
            this.guna2AnimateWindow1.TargetForm = this;
            // 
            // guna2DragControl1
            // 
            this.guna2DragControl1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2DragControl1.TargetControl = this;
            this.guna2DragControl1.UseTransparentDrag = true;
            // 
            // guna2ControlBox2
            // 
            this.guna2ControlBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2ControlBox2.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MinimizeBox;
            this.guna2ControlBox2.FillColor = System.Drawing.Color.White;
            this.guna2ControlBox2.IconColor = System.Drawing.Color.DimGray;
            this.guna2ControlBox2.Location = new System.Drawing.Point(800, 12);
            this.guna2ControlBox2.Name = "guna2ControlBox2";
            this.guna2ControlBox2.Size = new System.Drawing.Size(45, 29);
            this.guna2ControlBox2.TabIndex = 22;
            // 
            // guna2ControlBox1
            // 
            this.guna2ControlBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2ControlBox1.FillColor = System.Drawing.Color.White;
            this.guna2ControlBox1.IconColor = System.Drawing.Color.DimGray;
            this.guna2ControlBox1.Location = new System.Drawing.Point(851, 12);
            this.guna2ControlBox1.Name = "guna2ControlBox1";
            this.guna2ControlBox1.Size = new System.Drawing.Size(45, 29);
            this.guna2ControlBox1.TabIndex = 23;
            // 
            // btn_login
            // 
            this.btn_login.Animated = true;
            this.btn_login.AutoRoundedCorners = true;
            this.btn_login.BorderRadius = 21;
            this.btn_login.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_login.FillColor = System.Drawing.Color.DodgerBlue;
            this.btn_login.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(42)))), ((int)(((byte)(57)))));
            this.btn_login.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold);
            this.btn_login.ForeColor = System.Drawing.Color.White;
            this.btn_login.Location = new System.Drawing.Point(42, 287);
            this.btn_login.Name = "btn_login";
            this.btn_login.Size = new System.Drawing.Size(266, 45);
            this.btn_login.TabIndex = 4;
            this.btn_login.Text = "LOGIN";
            this.btn_login.Click += new System.EventHandler(this.Btn_login_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(93, 356);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(172, 23);
            this.label2.TabIndex = 5;
            this.label2.Text = "Continue as a visitor";
            this.label2.Click += new System.EventHandler(this.Label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label3.Location = new System.Drawing.Point(90, 21);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(164, 40);
            this.label3.TabIndex = 18;
            this.label3.Text = "User Login";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label1.Location = new System.Drawing.Point(83, 241);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(115, 20);
            this.label1.TabIndex = 19;
            this.label1.Text = "Login as admin";
            // 
            // toggle_admin
            // 
            this.toggle_admin.Animated = true;
            this.toggle_admin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.toggle_admin.Location = new System.Drawing.Point(42, 237);
            this.toggle_admin.Name = "toggle_admin";
            this.toggle_admin.Size = new System.Drawing.Size(35, 20);
            this.toggle_admin.TabIndex = 3;
            // 
            // pnl_login
            // 
            this.pnl_login.BackColor = System.Drawing.Color.Transparent;
            this.pnl_login.Controls.Add(this.Btn_ForgotPassword);
            this.pnl_login.Controls.Add(this.btn_login);
            this.pnl_login.Controls.Add(this.txb_loginName);
            this.pnl_login.Controls.Add(this.txb_loginPassword);
            this.pnl_login.Controls.Add(this.toggle_admin);
            this.pnl_login.Controls.Add(this.label1);
            this.pnl_login.Controls.Add(this.label3);
            this.pnl_login.Controls.Add(this.label2);
            this.pnl_login.FillColor = System.Drawing.Color.White;
            this.pnl_login.Location = new System.Drawing.Point(517, 67);
            this.pnl_login.Name = "pnl_login";
            this.pnl_login.ShadowColor = System.Drawing.Color.DodgerBlue;
            this.pnl_login.Size = new System.Drawing.Size(379, 515);
            this.pnl_login.TabIndex = 25;
            // 
            // Btn_ForgotPassword
            // 
            this.Btn_ForgotPassword.Animated = true;
            this.Btn_ForgotPassword.AutoRoundedCorners = true;
            this.Btn_ForgotPassword.BorderRadius = 19;
            this.Btn_ForgotPassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Btn_ForgotPassword.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(42)))), ((int)(((byte)(57)))));
            this.Btn_ForgotPassword.FillColor2 = System.Drawing.Color.DodgerBlue;
            this.Btn_ForgotPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_ForgotPassword.ForeColor = System.Drawing.Color.White;
            this.Btn_ForgotPassword.HoverState.FillColor = System.Drawing.Color.DodgerBlue;
            this.Btn_ForgotPassword.HoverState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(42)))), ((int)(((byte)(57)))));
            this.Btn_ForgotPassword.Location = new System.Drawing.Point(69, 423);
            this.Btn_ForgotPassword.Name = "Btn_ForgotPassword";
            this.Btn_ForgotPassword.Size = new System.Drawing.Size(210, 40);
            this.Btn_ForgotPassword.TabIndex = 20;
            this.Btn_ForgotPassword.Text = "Forgot Password?";
            this.Btn_ForgotPassword.Click += new System.EventHandler(this.Btn_ForgotPassword_Click);
            // 
            // txb_loginName
            // 
            this.txb_loginName.BorderRadius = 8;
            this.txb_loginName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txb_loginName.DefaultText = "";
            this.txb_loginName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txb_loginName.IconLeft = global::Job_Portal.Properties.Resources.emailIcon;
            this.txb_loginName.Location = new System.Drawing.Point(42, 117);
            this.txb_loginName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txb_loginName.Name = "txb_loginName";
            this.txb_loginName.PasswordChar = '\0';
            this.txb_loginName.PlaceholderText = "Email";
            this.txb_loginName.SelectedText = "";
            this.txb_loginName.Size = new System.Drawing.Size(266, 36);
            this.txb_loginName.TabIndex = 1;
            // 
            // txb_loginPassword
            // 
            this.txb_loginPassword.BorderRadius = 8;
            this.txb_loginPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txb_loginPassword.DefaultText = "";
            this.txb_loginPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txb_loginPassword.IconLeft = global::Job_Portal.Properties.Resources.passwordIcon;
            this.txb_loginPassword.Location = new System.Drawing.Point(42, 179);
            this.txb_loginPassword.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txb_loginPassword.Name = "txb_loginPassword";
            this.txb_loginPassword.PasswordChar = '●';
            this.txb_loginPassword.PlaceholderText = "Password";
            this.txb_loginPassword.SelectedText = "";
            this.txb_loginPassword.Size = new System.Drawing.Size(266, 36);
            this.txb_loginPassword.TabIndex = 2;
            this.txb_loginPassword.UseSystemPasswordChar = true;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Job_Portal.Properties.Resources.wallpaper_ill;
            this.pictureBox1.Location = new System.Drawing.Point(-1, -4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(432, 586);
            this.pictureBox1.TabIndex = 26;
            this.pictureBox1.TabStop = false;
            // 
            // LoginForm
            // 
            this.AcceptButton = this.btn_login;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(908, 577);
            this.Controls.Add(this.pnl_login);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.guna2ControlBox2);
            this.Controls.Add(this.guna2ControlBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login Form";
            this.Load += new System.EventHandler(this.LoginForm_Load);
            this.pnl_login.ResumeLayout(false);
            this.pnl_login.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2ShadowForm guna2ShadowForm1;
        private Guna.UI2.WinForms.Guna2AnimateWindow guna2AnimateWindow1;
        private Guna.UI2.WinForms.Guna2DragControl guna2DragControl1;
        private Guna.UI2.WinForms.Guna2ControlBox guna2ControlBox2;
        private Guna.UI2.WinForms.Guna2ControlBox guna2ControlBox1;
        private Guna.UI2.WinForms.Guna2GradientButton btn_login;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2ToggleSwitch toggle_admin;
        private Guna.UI2.WinForms.Guna2TextBox txb_loginPassword;
        private Guna.UI2.WinForms.Guna2TextBox txb_loginName;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Guna.UI2.WinForms.Guna2ShadowPanel pnl_login;
        private Guna.UI2.WinForms.Guna2GradientButton Btn_ForgotPassword;
    }
}
