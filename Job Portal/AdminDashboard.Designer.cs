namespace Job_Portal
{
    partial class AdminDashboard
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminDashboard));
            this.panel1 = new System.Windows.Forms.Panel();
            this.guna2CustomGradientPanel1 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.lbl_agentName = new System.Windows.Forms.Label();
            this.agentProfile = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.btn_adminLogout = new Guna.UI2.WinForms.Guna2Button();
            this.btn_users = new Guna.UI2.WinForms.Guna2Button();
            this.btn_comments = new Guna.UI2.WinForms.Guna2Button();
            this.btn_listVacancy = new Guna.UI2.WinForms.Guna2Button();
            this.btn_block = new Guna.UI2.WinForms.Guna2Button();
            this.btn_home = new Guna.UI2.WinForms.Guna2Button();
            this.imgSlide = new System.Windows.Forms.PictureBox();
            this.panelContainer = new System.Windows.Forms.Panel();
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.guna2DragControl1 = new Guna.UI2.WinForms.Guna2DragControl(this.components);
            this.guna2HtmlToolTip1 = new Guna.UI2.WinForms.Guna2HtmlToolTip();
            this.panel1.SuspendLayout();
            this.guna2CustomGradientPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.agentProfile)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgSlide)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.guna2CustomGradientPanel1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(153, 690);
            this.panel1.TabIndex = 0;
            // 
            // guna2CustomGradientPanel1
            // 
            this.guna2CustomGradientPanel1.Controls.Add(this.lbl_agentName);
            this.guna2CustomGradientPanel1.Controls.Add(this.agentProfile);
            this.guna2CustomGradientPanel1.Controls.Add(this.btn_adminLogout);
            this.guna2CustomGradientPanel1.Controls.Add(this.btn_users);
            this.guna2CustomGradientPanel1.Controls.Add(this.btn_comments);
            this.guna2CustomGradientPanel1.Controls.Add(this.btn_listVacancy);
            this.guna2CustomGradientPanel1.Controls.Add(this.btn_block);
            this.guna2CustomGradientPanel1.Controls.Add(this.btn_home);
            this.guna2CustomGradientPanel1.Controls.Add(this.imgSlide);
            this.guna2CustomGradientPanel1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(44)))), ((int)(((byte)(123)))));
            this.guna2CustomGradientPanel1.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(44)))), ((int)(((byte)(123)))));
            this.guna2CustomGradientPanel1.FillColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(44)))), ((int)(((byte)(123)))));
            this.guna2CustomGradientPanel1.FillColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(44)))), ((int)(((byte)(123)))));
            this.guna2CustomGradientPanel1.Location = new System.Drawing.Point(0, 0);
            this.guna2CustomGradientPanel1.Name = "guna2CustomGradientPanel1";
            this.guna2CustomGradientPanel1.Size = new System.Drawing.Size(153, 698);
            this.guna2CustomGradientPanel1.TabIndex = 0;
            // 
            // lbl_agentName
            // 
            this.lbl_agentName.AutoSize = true;
            this.lbl_agentName.BackColor = System.Drawing.Color.Transparent;
            this.lbl_agentName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_agentName.ForeColor = System.Drawing.Color.White;
            this.lbl_agentName.Location = new System.Drawing.Point(4, 135);
            this.lbl_agentName.Name = "lbl_agentName";
            this.lbl_agentName.Size = new System.Drawing.Size(182, 28);
            this.lbl_agentName.TabIndex = 2;
            this.lbl_agentName.Text = "Admin Dashboard";
            // 
            // agentProfile
            // 
            this.agentProfile.BackColor = System.Drawing.Color.Transparent;
            this.agentProfile.Cursor = System.Windows.Forms.Cursors.Default;
            this.agentProfile.FillColor = System.Drawing.Color.Silver;
            this.agentProfile.Image = global::Job_Portal.Properties.Resources.job_Portal;
            this.agentProfile.ImageRotate = 0F;
            this.agentProfile.Location = new System.Drawing.Point(17, 12);
            this.agentProfile.Name = "agentProfile";
            this.agentProfile.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.agentProfile.Size = new System.Drawing.Size(110, 110);
            this.agentProfile.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.agentProfile.TabIndex = 3;
            this.agentProfile.TabStop = false;
            this.agentProfile.Click += new System.EventHandler(this.AgentProfile_Click);
            // 
            // btn_adminLogout
            // 
            this.btn_adminLogout.BackColor = System.Drawing.Color.Transparent;
            this.btn_adminLogout.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(44)))), ((int)(((byte)(123)))));
            this.btn_adminLogout.BorderThickness = 1;
            this.btn_adminLogout.CheckedState.BorderColor = System.Drawing.Color.White;
            this.btn_adminLogout.CheckedState.FillColor = System.Drawing.Color.White;
            this.btn_adminLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_adminLogout.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_adminLogout.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_adminLogout.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_adminLogout.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_adminLogout.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(44)))), ((int)(((byte)(123)))));
            this.btn_adminLogout.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_adminLogout.ForeColor = System.Drawing.Color.White;
            this.btn_adminLogout.Image = ((System.Drawing.Image)(resources.GetObject("btn_adminLogout.Image")));
            this.btn_adminLogout.ImageSize = new System.Drawing.Size(30, 30);
            this.btn_adminLogout.Location = new System.Drawing.Point(91, 630);
            this.btn_adminLogout.Name = "btn_adminLogout";
            this.btn_adminLogout.Size = new System.Drawing.Size(58, 52);
            this.btn_adminLogout.TabIndex = 0;
            this.guna2HtmlToolTip1.SetToolTip(this.btn_adminLogout, "Logout");
            this.btn_adminLogout.UseTransparentBackground = true;
            this.btn_adminLogout.Click += new System.EventHandler(this.Btn_adminLogout_Click);
            // 
            // btn_users
            // 
            this.btn_users.BackColor = System.Drawing.Color.Transparent;
            this.btn_users.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(44)))), ((int)(((byte)(123)))));
            this.btn_users.BorderRadius = 24;
            this.btn_users.BorderThickness = 1;
            this.btn_users.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btn_users.CheckedState.BorderColor = System.Drawing.Color.White;
            this.btn_users.CheckedState.FillColor = System.Drawing.Color.White;
            this.btn_users.CheckedState.Image = global::Job_Portal.Properties.Resources.user1;
            this.btn_users.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_users.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_users.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_users.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_users.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_users.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(44)))), ((int)(((byte)(123)))));
            this.btn_users.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_users.ForeColor = System.Drawing.Color.White;
            this.btn_users.Image = ((System.Drawing.Image)(resources.GetObject("btn_users.Image")));
            this.btn_users.ImageSize = new System.Drawing.Size(30, 30);
            this.btn_users.Location = new System.Drawing.Point(91, 288);
            this.btn_users.Name = "btn_users";
            this.btn_users.Size = new System.Drawing.Size(60, 50);
            this.btn_users.TabIndex = 0;
            this.guna2HtmlToolTip1.SetToolTip(this.btn_users, "Users");
            this.btn_users.UseTransparentBackground = true;
            this.btn_users.CheckedChanged += new System.EventHandler(this.Guna2Button4_CheckedChanged);
            this.btn_users.Click += new System.EventHandler(this.Btn_users_Click);
            // 
            // btn_comments
            // 
            this.btn_comments.BackColor = System.Drawing.Color.Transparent;
            this.btn_comments.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(44)))), ((int)(((byte)(123)))));
            this.btn_comments.BorderRadius = 24;
            this.btn_comments.BorderThickness = 1;
            this.btn_comments.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btn_comments.CheckedState.BorderColor = System.Drawing.Color.White;
            this.btn_comments.CheckedState.FillColor = System.Drawing.Color.White;
            this.btn_comments.CheckedState.Image = global::Job_Portal.Properties.Resources.comment1;
            this.btn_comments.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_comments.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_comments.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_comments.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_comments.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_comments.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(44)))), ((int)(((byte)(123)))));
            this.btn_comments.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_comments.ForeColor = System.Drawing.Color.White;
            this.btn_comments.Image = global::Job_Portal.Properties.Resources.comment;
            this.btn_comments.ImageSize = new System.Drawing.Size(30, 30);
            this.btn_comments.Location = new System.Drawing.Point(91, 516);
            this.btn_comments.Name = "btn_comments";
            this.btn_comments.Size = new System.Drawing.Size(60, 50);
            this.btn_comments.TabIndex = 0;
            this.guna2HtmlToolTip1.SetToolTip(this.btn_comments, "Comments");
            this.btn_comments.UseTransparentBackground = true;
            this.btn_comments.CheckedChanged += new System.EventHandler(this.Guna2Button4_CheckedChanged);
            this.btn_comments.Click += new System.EventHandler(this.Btn_comments_Click);
            // 
            // btn_listVacancy
            // 
            this.btn_listVacancy.BackColor = System.Drawing.Color.Transparent;
            this.btn_listVacancy.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(44)))), ((int)(((byte)(123)))));
            this.btn_listVacancy.BorderRadius = 24;
            this.btn_listVacancy.BorderThickness = 1;
            this.btn_listVacancy.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btn_listVacancy.CheckedState.BorderColor = System.Drawing.Color.White;
            this.btn_listVacancy.CheckedState.FillColor = System.Drawing.Color.White;
            this.btn_listVacancy.CheckedState.Image = global::Job_Portal.Properties.Resources.listVacancy1;
            this.btn_listVacancy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_listVacancy.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_listVacancy.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_listVacancy.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_listVacancy.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_listVacancy.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(44)))), ((int)(((byte)(123)))));
            this.btn_listVacancy.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_listVacancy.ForeColor = System.Drawing.Color.White;
            this.btn_listVacancy.Image = global::Job_Portal.Properties.Resources.listVacancy;
            this.btn_listVacancy.ImageSize = new System.Drawing.Size(30, 30);
            this.btn_listVacancy.Location = new System.Drawing.Point(91, 364);
            this.btn_listVacancy.Name = "btn_listVacancy";
            this.btn_listVacancy.Size = new System.Drawing.Size(60, 50);
            this.btn_listVacancy.TabIndex = 0;
            this.guna2HtmlToolTip1.SetToolTip(this.btn_listVacancy, "List Vacancy");
            this.btn_listVacancy.UseTransparentBackground = true;
            this.btn_listVacancy.CheckedChanged += new System.EventHandler(this.Guna2Button4_CheckedChanged);
            this.btn_listVacancy.Click += new System.EventHandler(this.Btn_listVacancy_Click);
            // 
            // btn_block
            // 
            this.btn_block.BackColor = System.Drawing.Color.Transparent;
            this.btn_block.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(44)))), ((int)(((byte)(123)))));
            this.btn_block.BorderRadius = 24;
            this.btn_block.BorderThickness = 1;
            this.btn_block.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btn_block.CheckedState.BorderColor = System.Drawing.Color.White;
            this.btn_block.CheckedState.FillColor = System.Drawing.Color.White;
            this.btn_block.CheckedState.Image = global::Job_Portal.Properties.Resources.block_user1;
            this.btn_block.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_block.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_block.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_block.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_block.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_block.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(44)))), ((int)(((byte)(123)))));
            this.btn_block.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_block.ForeColor = System.Drawing.Color.White;
            this.btn_block.Image = global::Job_Portal.Properties.Resources.block_user;
            this.btn_block.ImageSize = new System.Drawing.Size(30, 30);
            this.btn_block.Location = new System.Drawing.Point(91, 440);
            this.btn_block.Name = "btn_block";
            this.btn_block.Size = new System.Drawing.Size(60, 50);
            this.btn_block.TabIndex = 0;
            this.guna2HtmlToolTip1.SetToolTip(this.btn_block, "Blocked Users");
            this.btn_block.UseTransparentBackground = true;
            this.btn_block.CheckedChanged += new System.EventHandler(this.Guna2Button4_CheckedChanged);
            this.btn_block.Click += new System.EventHandler(this.Btn_block_Click);
            // 
            // btn_home
            // 
            this.btn_home.BackColor = System.Drawing.Color.Transparent;
            this.btn_home.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(44)))), ((int)(((byte)(123)))));
            this.btn_home.BorderRadius = 24;
            this.btn_home.BorderThickness = 1;
            this.btn_home.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btn_home.Checked = true;
            this.btn_home.CheckedState.BorderColor = System.Drawing.Color.White;
            this.btn_home.CheckedState.FillColor = System.Drawing.Color.White;
            this.btn_home.CheckedState.Image = global::Job_Portal.Properties.Resources.dashbaord1;
            this.btn_home.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_home.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_home.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_home.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_home.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_home.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(44)))), ((int)(((byte)(123)))));
            this.btn_home.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_home.ForeColor = System.Drawing.Color.White;
            this.btn_home.Image = global::Job_Portal.Properties.Resources.dashboard;
            this.btn_home.ImageSize = new System.Drawing.Size(30, 30);
            this.btn_home.Location = new System.Drawing.Point(91, 212);
            this.btn_home.Name = "btn_home";
            this.btn_home.Size = new System.Drawing.Size(60, 50);
            this.btn_home.TabIndex = 0;
            this.guna2HtmlToolTip1.SetToolTip(this.btn_home, "Dashbaord");
            this.btn_home.UseTransparentBackground = true;
            this.btn_home.CheckedChanged += new System.EventHandler(this.Guna2Button4_CheckedChanged);
            this.btn_home.Click += new System.EventHandler(this.Btn_home_Click);
            // 
            // imgSlide
            // 
            this.imgSlide.Image = global::Job_Portal.Properties.Resources.tab;
            this.imgSlide.Location = new System.Drawing.Point(114, 187);
            this.imgSlide.Name = "imgSlide";
            this.imgSlide.Size = new System.Drawing.Size(39, 101);
            this.imgSlide.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.imgSlide.TabIndex = 0;
            this.imgSlide.TabStop = false;
            // 
            // panelContainer
            // 
            this.panelContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContainer.Location = new System.Drawing.Point(153, 0);
            this.panelContainer.Name = "panelContainer";
            this.panelContainer.Size = new System.Drawing.Size(1147, 690);
            this.panelContainer.TabIndex = 1;
            this.panelContainer.Paint += new System.Windows.Forms.PaintEventHandler(this.PanelContainer_Paint);
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.BorderRadius = 30;
            this.guna2Elipse1.TargetControl = this;
            // 
            // guna2DragControl1
            // 
            this.guna2DragControl1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2DragControl1.TargetControl = this;
            this.guna2DragControl1.UseTransparentDrag = true;
            // 
            // guna2HtmlToolTip1
            // 
            this.guna2HtmlToolTip1.AllowLinksHandling = true;
            this.guna2HtmlToolTip1.MaximumSize = new System.Drawing.Size(0, 0);
            this.guna2HtmlToolTip1.ToolTipTitle = "Dashboard";
            // 
            // AdminDashboard
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1300, 690);
            this.Controls.Add(this.panelContainer);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "AdminDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AdminDash";
            this.panel1.ResumeLayout(false);
            this.guna2CustomGradientPanel1.ResumeLayout(false);
            this.guna2CustomGradientPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.agentProfile)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgSlide)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel1;
        private System.Windows.Forms.Panel panelContainer;
        private Guna.UI2.WinForms.Guna2Button btn_home;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private System.Windows.Forms.PictureBox imgSlide;
        private Guna.UI2.WinForms.Guna2Button btn_block;
        private Guna.UI2.WinForms.Guna2Button btn_adminLogout;
        private Guna.UI2.WinForms.Guna2Button btn_users;
        private Guna.UI2.WinForms.Guna2DragControl guna2DragControl1;
        private Guna.UI2.WinForms.Guna2Button btn_comments;
        private Guna.UI2.WinForms.Guna2CirclePictureBox agentProfile;
        private System.Windows.Forms.Label lbl_agentName;
        private Guna.UI2.WinForms.Guna2Button btn_listVacancy;
        public Guna.UI2.WinForms.Guna2HtmlToolTip guna2HtmlToolTip1;
    }
}

