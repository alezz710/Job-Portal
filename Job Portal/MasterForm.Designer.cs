namespace Job_Portal
{
    partial class MasterForm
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.applicantProfile = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.imgSlide = new System.Windows.Forms.PictureBox();
            this.lbl_applicantName = new System.Windows.Forms.Label();
            this.btn_home = new Guna.UI2.WinForms.Guna2Button();
            this.btn_findJob = new Guna.UI2.WinForms.Guna2Button();
            this.btn_contact = new Guna.UI2.WinForms.Guna2Button();
            this.btn_logout = new Guna.UI2.WinForms.Guna2Button();
            this.btn_aboutUs = new Guna.UI2.WinForms.Guna2Button();
            this.panelContainer = new System.Windows.Forms.Panel();
            this.pnl_applicantProfile = new System.Windows.Forms.Panel();
            this.guna2ControlBox2 = new Guna.UI2.WinForms.Guna2ControlBox();
            this.guna2ControlBox1 = new Guna.UI2.WinForms.Guna2ControlBox();
            this.dob_applicant = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.panel2 = new System.Windows.Forms.Panel();
            this.rd_male = new Guna.UI2.WinForms.Guna2CustomRadioButton();
            this.label6 = new System.Windows.Forms.Label();
            this.rd_female = new Guna.UI2.WinForms.Guna2CustomRadioButton();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lbl_updateApplicantImg = new System.Windows.Forms.Label();
            this.btn_updateProfile = new Guna.UI2.WinForms.Guna2GradientButton();
            this.lbl_applicantNameProfile = new System.Windows.Forms.Label();
            this.applicant_profileImage = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.ch_oldPass = new Guna.UI2.WinForms.Guna2CheckBox();
            this.applicant_profileAddress = new Guna.UI2.WinForms.Guna2TextBox();
            this.applicant_profileEmail = new Guna.UI2.WinForms.Guna2TextBox();
            this.applicant_profileRePassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.applicant_profilePassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.applicant_profilePhoneNumber = new Guna.UI2.WinForms.Guna2TextBox();
            this.applicant_profileName = new Guna.UI2.WinForms.Guna2TextBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.applicantProfile)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgSlide)).BeginInit();
            this.panelContainer.SuspendLayout();
            this.pnl_applicantProfile.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.applicant_profileImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(212)))));
            this.panel1.Controls.Add(this.applicantProfile);
            this.panel1.Controls.Add(this.imgSlide);
            this.panel1.Controls.Add(this.lbl_applicantName);
            this.panel1.Controls.Add(this.btn_home);
            this.panel1.Controls.Add(this.btn_findJob);
            this.panel1.Controls.Add(this.btn_contact);
            this.panel1.Controls.Add(this.btn_logout);
            this.panel1.Controls.Add(this.btn_aboutUs);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(209, 608);
            this.panel1.TabIndex = 0;
            // 
            // applicantProfile
            // 
            this.applicantProfile.BackColor = System.Drawing.Color.Transparent;
            this.applicantProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.applicantProfile.FillColor = System.Drawing.Color.Silver;
            this.applicantProfile.ImageRotate = 0F;
            this.applicantProfile.Location = new System.Drawing.Point(49, 8);
            this.applicantProfile.Name = "applicantProfile";
            this.applicantProfile.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.applicantProfile.Size = new System.Drawing.Size(110, 110);
            this.applicantProfile.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.applicantProfile.TabIndex = 3;
            this.applicantProfile.TabStop = false;
            this.applicantProfile.Click += new System.EventHandler(this.ApplicantProfile_Click);
            // 
            // imgSlide
            // 
            this.imgSlide.Image = global::Job_Portal.Properties.Resources.slider2;
            this.imgSlide.Location = new System.Drawing.Point(171, 194);
            this.imgSlide.Name = "imgSlide";
            this.imgSlide.Size = new System.Drawing.Size(39, 100);
            this.imgSlide.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.imgSlide.TabIndex = 1;
            this.imgSlide.TabStop = false;
            // 
            // lbl_applicantName
            // 
            this.lbl_applicantName.AutoSize = true;
            this.lbl_applicantName.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lbl_applicantName.ForeColor = System.Drawing.Color.White;
            this.lbl_applicantName.Location = new System.Drawing.Point(70, 135);
            this.lbl_applicantName.Name = "lbl_applicantName";
            this.lbl_applicantName.Size = new System.Drawing.Size(79, 32);
            this.lbl_applicantName.TabIndex = 0;
            this.lbl_applicantName.Text = "Name";
            // 
            // btn_home
            // 
            this.btn_home.BackColor = System.Drawing.Color.Transparent;
            this.btn_home.BorderRadius = 22;
            this.btn_home.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btn_home.Checked = true;
            this.btn_home.CheckedState.FillColor = System.Drawing.Color.White;
            this.btn_home.CheckedState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(212)))));
            this.btn_home.CheckedState.Image = global::Job_Portal.Properties.Resources.home1;
            this.btn_home.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_home.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_home.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_home.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_home.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_home.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(212)))));
            this.btn_home.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btn_home.ForeColor = System.Drawing.Color.White;
            this.btn_home.Image = global::Job_Portal.Properties.Resources.home;
            this.btn_home.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_home.ImageOffset = new System.Drawing.Point(10, 0);
            this.btn_home.ImageSize = new System.Drawing.Size(25, 25);
            this.btn_home.Location = new System.Drawing.Point(33, 224);
            this.btn_home.Name = "btn_home";
            this.btn_home.Size = new System.Drawing.Size(163, 43);
            this.btn_home.TabIndex = 1;
            this.btn_home.Text = " Home";
            this.btn_home.UseTransparentBackground = true;
            this.btn_home.CheckedChanged += new System.EventHandler(this.Guna2Button4_CheckedChanged);
            this.btn_home.Click += new System.EventHandler(this.Btn_home_Click);
            // 
            // btn_findJob
            // 
            this.btn_findJob.BackColor = System.Drawing.Color.Transparent;
            this.btn_findJob.BorderRadius = 22;
            this.btn_findJob.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btn_findJob.CheckedState.FillColor = System.Drawing.Color.White;
            this.btn_findJob.CheckedState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(212)))));
            this.btn_findJob.CheckedState.Image = global::Job_Portal.Properties.Resources.findJob1;
            this.btn_findJob.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_findJob.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_findJob.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_findJob.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_findJob.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_findJob.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(212)))));
            this.btn_findJob.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btn_findJob.ForeColor = System.Drawing.Color.White;
            this.btn_findJob.Image = global::Job_Portal.Properties.Resources.findJob;
            this.btn_findJob.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_findJob.ImageOffset = new System.Drawing.Point(10, 0);
            this.btn_findJob.ImageSize = new System.Drawing.Size(30, 30);
            this.btn_findJob.Location = new System.Drawing.Point(32, 304);
            this.btn_findJob.Name = "btn_findJob";
            this.btn_findJob.Size = new System.Drawing.Size(163, 43);
            this.btn_findJob.TabIndex = 1;
            this.btn_findJob.Text = "     Find Job";
            this.btn_findJob.UseTransparentBackground = true;
            this.btn_findJob.CheckedChanged += new System.EventHandler(this.Guna2Button4_CheckedChanged);
            this.btn_findJob.Click += new System.EventHandler(this.Btn_findJob_Click);
            // 
            // btn_contact
            // 
            this.btn_contact.BackColor = System.Drawing.Color.Transparent;
            this.btn_contact.BorderRadius = 22;
            this.btn_contact.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btn_contact.CheckedState.FillColor = System.Drawing.Color.White;
            this.btn_contact.CheckedState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(212)))));
            this.btn_contact.CheckedState.Image = global::Job_Portal.Properties.Resources.comment2;
            this.btn_contact.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_contact.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_contact.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_contact.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_contact.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_contact.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(212)))));
            this.btn_contact.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btn_contact.ForeColor = System.Drawing.Color.White;
            this.btn_contact.Image = global::Job_Portal.Properties.Resources.comment;
            this.btn_contact.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_contact.ImageOffset = new System.Drawing.Point(10, 0);
            this.btn_contact.ImageSize = new System.Drawing.Size(25, 25);
            this.btn_contact.Location = new System.Drawing.Point(32, 384);
            this.btn_contact.Name = "btn_contact";
            this.btn_contact.Size = new System.Drawing.Size(163, 43);
            this.btn_contact.TabIndex = 1;
            this.btn_contact.Text = "   Contact";
            this.btn_contact.UseTransparentBackground = true;
            this.btn_contact.CheckedChanged += new System.EventHandler(this.Guna2Button4_CheckedChanged);
            this.btn_contact.Click += new System.EventHandler(this.Btn_contact_Click);
            // 
            // btn_logout
            // 
            this.btn_logout.BackColor = System.Drawing.Color.Transparent;
            this.btn_logout.BorderRadius = 22;
            this.btn_logout.CheckedState.FillColor = System.Drawing.Color.White;
            this.btn_logout.CheckedState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(212)))));
            this.btn_logout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_logout.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_logout.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_logout.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_logout.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_logout.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(212)))));
            this.btn_logout.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btn_logout.ForeColor = System.Drawing.Color.White;
            this.btn_logout.Image = global::Job_Portal.Properties.Resources.Logout;
            this.btn_logout.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_logout.ImageOffset = new System.Drawing.Point(10, 0);
            this.btn_logout.ImageSize = new System.Drawing.Size(30, 30);
            this.btn_logout.Location = new System.Drawing.Point(32, 553);
            this.btn_logout.Name = "btn_logout";
            this.btn_logout.Size = new System.Drawing.Size(163, 43);
            this.btn_logout.TabIndex = 1;
            this.btn_logout.Text = "Logout";
            this.btn_logout.UseTransparentBackground = true;
            this.btn_logout.Click += new System.EventHandler(this.Btn_logout_Click);
            // 
            // btn_aboutUs
            // 
            this.btn_aboutUs.BackColor = System.Drawing.Color.Transparent;
            this.btn_aboutUs.BorderRadius = 22;
            this.btn_aboutUs.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btn_aboutUs.CheckedState.FillColor = System.Drawing.Color.White;
            this.btn_aboutUs.CheckedState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(212)))));
            this.btn_aboutUs.CheckedState.Image = global::Job_Portal.Properties.Resources.aboutUs1;
            this.btn_aboutUs.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_aboutUs.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_aboutUs.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_aboutUs.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_aboutUs.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_aboutUs.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(212)))));
            this.btn_aboutUs.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btn_aboutUs.ForeColor = System.Drawing.Color.White;
            this.btn_aboutUs.Image = global::Job_Portal.Properties.Resources.aboutUs;
            this.btn_aboutUs.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_aboutUs.ImageOffset = new System.Drawing.Point(10, 0);
            this.btn_aboutUs.ImageSize = new System.Drawing.Size(25, 25);
            this.btn_aboutUs.Location = new System.Drawing.Point(32, 464);
            this.btn_aboutUs.Name = "btn_aboutUs";
            this.btn_aboutUs.Size = new System.Drawing.Size(163, 43);
            this.btn_aboutUs.TabIndex = 1;
            this.btn_aboutUs.Text = "     About us";
            this.btn_aboutUs.UseTransparentBackground = true;
            this.btn_aboutUs.CheckedChanged += new System.EventHandler(this.Guna2Button4_CheckedChanged);
            this.btn_aboutUs.Click += new System.EventHandler(this.Btn_aboutUs_Click);
            // 
            // panelContainer
            // 
            this.panelContainer.Controls.Add(this.pnl_applicantProfile);
            this.panelContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContainer.Location = new System.Drawing.Point(209, 0);
            this.panelContainer.Name = "panelContainer";
            this.panelContainer.Padding = new System.Windows.Forms.Padding(6, 0, 6, 6);
            this.panelContainer.Size = new System.Drawing.Size(863, 608);
            this.panelContainer.TabIndex = 1;
            // 
            // pnl_applicantProfile
            // 
            this.pnl_applicantProfile.Controls.Add(this.guna2ControlBox2);
            this.pnl_applicantProfile.Controls.Add(this.guna2ControlBox1);
            this.pnl_applicantProfile.Controls.Add(this.dob_applicant);
            this.pnl_applicantProfile.Controls.Add(this.panel2);
            this.pnl_applicantProfile.Controls.Add(this.label7);
            this.pnl_applicantProfile.Controls.Add(this.lbl_updateApplicantImg);
            this.pnl_applicantProfile.Controls.Add(this.btn_updateProfile);
            this.pnl_applicantProfile.Controls.Add(this.lbl_applicantNameProfile);
            this.pnl_applicantProfile.Controls.Add(this.applicant_profileImage);
            this.pnl_applicantProfile.Controls.Add(this.ch_oldPass);
            this.pnl_applicantProfile.Controls.Add(this.applicant_profileAddress);
            this.pnl_applicantProfile.Controls.Add(this.applicant_profileEmail);
            this.pnl_applicantProfile.Controls.Add(this.applicant_profileRePassword);
            this.pnl_applicantProfile.Controls.Add(this.applicant_profilePassword);
            this.pnl_applicantProfile.Controls.Add(this.applicant_profilePhoneNumber);
            this.pnl_applicantProfile.Controls.Add(this.applicant_profileName);
            this.pnl_applicantProfile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_applicantProfile.Location = new System.Drawing.Point(6, 0);
            this.pnl_applicantProfile.Name = "pnl_applicantProfile";
            this.pnl_applicantProfile.Size = new System.Drawing.Size(851, 602);
            this.pnl_applicantProfile.TabIndex = 0;
            // 
            // guna2ControlBox2
            // 
            this.guna2ControlBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2ControlBox2.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MinimizeBox;
            this.guna2ControlBox2.FillColor = System.Drawing.Color.Transparent;
            this.guna2ControlBox2.IconColor = System.Drawing.Color.DimGray;
            this.guna2ControlBox2.Location = new System.Drawing.Point(748, 12);
            this.guna2ControlBox2.Name = "guna2ControlBox2";
            this.guna2ControlBox2.Size = new System.Drawing.Size(45, 29);
            this.guna2ControlBox2.TabIndex = 59;
            // 
            // guna2ControlBox1
            // 
            this.guna2ControlBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2ControlBox1.FillColor = System.Drawing.Color.Transparent;
            this.guna2ControlBox1.IconColor = System.Drawing.Color.DimGray;
            this.guna2ControlBox1.Location = new System.Drawing.Point(800, 12);
            this.guna2ControlBox1.Name = "guna2ControlBox1";
            this.guna2ControlBox1.Size = new System.Drawing.Size(45, 29);
            this.guna2ControlBox1.TabIndex = 59;
            this.guna2ControlBox1.Click += new System.EventHandler(this.Guna2ControlBox1_Click);
            // 
            // dob_applicant
            // 
            this.dob_applicant.BorderRadius = 15;
            this.dob_applicant.Checked = true;
            this.dob_applicant.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
            this.dob_applicant.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dob_applicant.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dob_applicant.Location = new System.Drawing.Point(543, 464);
            this.dob_applicant.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dob_applicant.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dob_applicant.Name = "dob_applicant";
            this.dob_applicant.Size = new System.Drawing.Size(270, 35);
            this.dob_applicant.TabIndex = 58;
            this.dob_applicant.Value = new System.DateTime(2023, 10, 17, 15, 38, 52, 847);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.rd_male);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.rd_female);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Location = new System.Drawing.Point(230, 458);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(208, 49);
            this.panel2.TabIndex = 57;
            // 
            // rd_male
            // 
            this.rd_male.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.rd_male.CheckedState.BorderThickness = 0;
            this.rd_male.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.rd_male.CheckedState.InnerColor = System.Drawing.Color.White;
            this.rd_male.Location = new System.Drawing.Point(13, 14);
            this.rd_male.Name = "rd_male";
            this.rd_male.Size = new System.Drawing.Size(20, 20);
            this.rd_male.TabIndex = 8;
            this.rd_male.Text = "Male";
            this.rd_male.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.rd_male.UncheckedState.BorderThickness = 2;
            this.rd_male.UncheckedState.FillColor = System.Drawing.Color.Transparent;
            this.rd_male.UncheckedState.InnerColor = System.Drawing.Color.Transparent;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label6.Location = new System.Drawing.Point(36, 16);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(43, 20);
            this.label6.TabIndex = 17;
            this.label6.Text = "Male";
            // 
            // rd_female
            // 
            this.rd_female.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.rd_female.CheckedState.BorderThickness = 0;
            this.rd_female.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.rd_female.CheckedState.InnerColor = System.Drawing.Color.White;
            this.rd_female.Location = new System.Drawing.Point(109, 13);
            this.rd_female.Name = "rd_female";
            this.rd_female.Size = new System.Drawing.Size(20, 20);
            this.rd_female.TabIndex = 9;
            this.rd_female.Text = "guna2CustomRadioButton1";
            this.rd_female.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.rd_female.UncheckedState.BorderThickness = 2;
            this.rd_female.UncheckedState.FillColor = System.Drawing.Color.Transparent;
            this.rd_female.UncheckedState.InnerColor = System.Drawing.Color.Transparent;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label5.Location = new System.Drawing.Point(130, 16);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(59, 20);
            this.label5.TabIndex = 17;
            this.label5.Text = "Female";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.2F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label7.Location = new System.Drawing.Point(162, 473);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(73, 21);
            this.label7.TabIndex = 56;
            this.label7.Text = "Gender :";
            // 
            // lbl_updateApplicantImg
            // 
            this.lbl_updateApplicantImg.AutoSize = true;
            this.lbl_updateApplicantImg.BackColor = System.Drawing.Color.White;
            this.lbl_updateApplicantImg.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_updateApplicantImg.Font = new System.Drawing.Font("Segoe UI", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_updateApplicantImg.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lbl_updateApplicantImg.Location = new System.Drawing.Point(685, 98);
            this.lbl_updateApplicantImg.Name = "lbl_updateApplicantImg";
            this.lbl_updateApplicantImg.Size = new System.Drawing.Size(108, 20);
            this.lbl_updateApplicantImg.TabIndex = 55;
            this.lbl_updateApplicantImg.Text = "Update Image";
            this.lbl_updateApplicantImg.Click += new System.EventHandler(this.showImage);
            // 
            // btn_updateProfile
            // 
            this.btn_updateProfile.Animated = true;
            this.btn_updateProfile.AutoRoundedCorners = true;
            this.btn_updateProfile.BorderRadius = 21;
            this.btn_updateProfile.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_updateProfile.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_updateProfile.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_updateProfile.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_updateProfile.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_updateProfile.FillColor = System.Drawing.Color.DodgerBlue;
            this.btn_updateProfile.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(42)))), ((int)(((byte)(57)))));
            this.btn_updateProfile.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold);
            this.btn_updateProfile.ForeColor = System.Drawing.Color.White;
            this.btn_updateProfile.Location = new System.Drawing.Point(322, 547);
            this.btn_updateProfile.Name = "btn_updateProfile";
            this.btn_updateProfile.Size = new System.Drawing.Size(266, 45);
            this.btn_updateProfile.TabIndex = 54;
            this.btn_updateProfile.Text = "UPDATE";
            this.btn_updateProfile.Click += new System.EventHandler(this.Btn_updateProfile_Click);
            // 
            // lbl_applicantNameProfile
            // 
            this.lbl_applicantNameProfile.AutoSize = true;
            this.lbl_applicantNameProfile.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_applicantNameProfile.Location = new System.Drawing.Point(173, 81);
            this.lbl_applicantNameProfile.Name = "lbl_applicantNameProfile";
            this.lbl_applicantNameProfile.Size = new System.Drawing.Size(235, 41);
            this.lbl_applicantNameProfile.TabIndex = 53;
            this.lbl_applicantNameProfile.Text = "Profile Name  : ";
            // 
            // applicant_profileImage
            // 
            this.applicant_profileImage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.applicant_profileImage.FillColor = System.Drawing.Color.Silver;
            this.applicant_profileImage.ImageRotate = 0F;
            this.applicant_profileImage.Location = new System.Drawing.Point(508, 37);
            this.applicant_profileImage.Name = "applicant_profileImage";
            this.applicant_profileImage.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.applicant_profileImage.Size = new System.Drawing.Size(150, 150);
            this.applicant_profileImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.applicant_profileImage.TabIndex = 52;
            this.applicant_profileImage.TabStop = false;
            this.applicant_profileImage.Click += new System.EventHandler(this.showImage);
            // 
            // ch_oldPass
            // 
            this.ch_oldPass.Animated = true;
            this.ch_oldPass.AutoSize = true;
            this.ch_oldPass.Checked = true;
            this.ch_oldPass.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ch_oldPass.CheckedState.BorderRadius = 0;
            this.ch_oldPass.CheckedState.BorderThickness = 0;
            this.ch_oldPass.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ch_oldPass.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ch_oldPass.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ch_oldPass.Location = new System.Drawing.Point(10, 397);
            this.ch_oldPass.Name = "ch_oldPass";
            this.ch_oldPass.Size = new System.Drawing.Size(149, 23);
            this.ch_oldPass.TabIndex = 51;
            this.ch_oldPass.Text = "Keep old password";
            this.ch_oldPass.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.ch_oldPass.UncheckedState.BorderRadius = 0;
            this.ch_oldPass.UncheckedState.BorderThickness = 0;
            this.ch_oldPass.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            // 
            // applicant_profileAddress
            // 
            this.applicant_profileAddress.Animated = true;
            this.applicant_profileAddress.BorderRadius = 8;
            this.applicant_profileAddress.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.applicant_profileAddress.DefaultText = "";
            this.applicant_profileAddress.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.applicant_profileAddress.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.applicant_profileAddress.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.applicant_profileAddress.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.applicant_profileAddress.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
            this.applicant_profileAddress.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.applicant_profileAddress.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.applicant_profileAddress.ForeColor = System.Drawing.Color.Black;
            this.applicant_profileAddress.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.applicant_profileAddress.IconLeft = global::Job_Portal.Properties.Resources.locationIcon;
            this.applicant_profileAddress.Location = new System.Drawing.Point(543, 315);
            this.applicant_profileAddress.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.applicant_profileAddress.Name = "applicant_profileAddress";
            this.applicant_profileAddress.PasswordChar = '\0';
            this.applicant_profileAddress.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.applicant_profileAddress.PlaceholderText = "Address";
            this.applicant_profileAddress.SelectedText = "";
            this.applicant_profileAddress.Size = new System.Drawing.Size(270, 36);
            this.applicant_profileAddress.TabIndex = 47;
            this.applicant_profileAddress.TextChanged += new System.EventHandler(this.TextBox_TextChanged);
            // 
            // applicant_profileEmail
            // 
            this.applicant_profileEmail.Animated = true;
            this.applicant_profileEmail.BorderRadius = 8;
            this.applicant_profileEmail.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.applicant_profileEmail.DefaultText = "";
            this.applicant_profileEmail.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.applicant_profileEmail.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.applicant_profileEmail.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.applicant_profileEmail.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.applicant_profileEmail.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
            this.applicant_profileEmail.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.applicant_profileEmail.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.applicant_profileEmail.ForeColor = System.Drawing.Color.Black;
            this.applicant_profileEmail.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.applicant_profileEmail.IconLeft = global::Job_Portal.Properties.Resources.emailIcon;
            this.applicant_profileEmail.Location = new System.Drawing.Point(543, 240);
            this.applicant_profileEmail.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.applicant_profileEmail.Name = "applicant_profileEmail";
            this.applicant_profileEmail.PasswordChar = '\0';
            this.applicant_profileEmail.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.applicant_profileEmail.PlaceholderText = "Email";
            this.applicant_profileEmail.SelectedText = "";
            this.applicant_profileEmail.Size = new System.Drawing.Size(270, 36);
            this.applicant_profileEmail.TabIndex = 45;
            this.applicant_profileEmail.TextChanged += new System.EventHandler(this.TextBox_TextChanged);
            // 
            // applicant_profileRePassword
            // 
            this.applicant_profileRePassword.Animated = true;
            this.applicant_profileRePassword.BorderRadius = 8;
            this.applicant_profileRePassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.applicant_profileRePassword.DefaultText = "";
            this.applicant_profileRePassword.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.applicant_profileRePassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.applicant_profileRePassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.applicant_profileRePassword.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.applicant_profileRePassword.Enabled = false;
            this.applicant_profileRePassword.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
            this.applicant_profileRePassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.applicant_profileRePassword.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.applicant_profileRePassword.ForeColor = System.Drawing.Color.Black;
            this.applicant_profileRePassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.applicant_profileRePassword.IconLeft = global::Job_Portal.Properties.Resources.passwordIcon;
            this.applicant_profileRePassword.Location = new System.Drawing.Point(543, 390);
            this.applicant_profileRePassword.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.applicant_profileRePassword.Name = "applicant_profileRePassword";
            this.applicant_profileRePassword.PasswordChar = '●';
            this.applicant_profileRePassword.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.applicant_profileRePassword.PlaceholderText = "Re-Password";
            this.applicant_profileRePassword.SelectedText = "";
            this.applicant_profileRePassword.Size = new System.Drawing.Size(270, 36);
            this.applicant_profileRePassword.TabIndex = 49;
            this.applicant_profileRePassword.UseSystemPasswordChar = true;
            this.applicant_profileRePassword.TextChanged += new System.EventHandler(this.TextBox_TextChanged);
            // 
            // applicant_profilePassword
            // 
            this.applicant_profilePassword.Animated = true;
            this.applicant_profilePassword.BorderRadius = 8;
            this.applicant_profilePassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.applicant_profilePassword.DefaultText = "";
            this.applicant_profilePassword.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.applicant_profilePassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.applicant_profilePassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.applicant_profilePassword.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.applicant_profilePassword.Enabled = false;
            this.applicant_profilePassword.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
            this.applicant_profilePassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.applicant_profilePassword.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.applicant_profilePassword.ForeColor = System.Drawing.Color.Black;
            this.applicant_profilePassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.applicant_profilePassword.IconLeft = global::Job_Portal.Properties.Resources.passwordIcon;
            this.applicant_profilePassword.Location = new System.Drawing.Point(168, 390);
            this.applicant_profilePassword.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.applicant_profilePassword.Name = "applicant_profilePassword";
            this.applicant_profilePassword.PasswordChar = '●';
            this.applicant_profilePassword.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.applicant_profilePassword.PlaceholderText = "Password";
            this.applicant_profilePassword.SelectedText = "";
            this.applicant_profilePassword.Size = new System.Drawing.Size(270, 36);
            this.applicant_profilePassword.TabIndex = 48;
            this.applicant_profilePassword.UseSystemPasswordChar = true;
            this.applicant_profilePassword.TextChanged += new System.EventHandler(this.TextBox_TextChanged);
            // 
            // applicant_profilePhoneNumber
            // 
            this.applicant_profilePhoneNumber.Animated = true;
            this.applicant_profilePhoneNumber.BorderRadius = 8;
            this.applicant_profilePhoneNumber.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.applicant_profilePhoneNumber.DefaultText = "";
            this.applicant_profilePhoneNumber.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.applicant_profilePhoneNumber.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.applicant_profilePhoneNumber.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.applicant_profilePhoneNumber.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.applicant_profilePhoneNumber.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
            this.applicant_profilePhoneNumber.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.applicant_profilePhoneNumber.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.applicant_profilePhoneNumber.ForeColor = System.Drawing.Color.Black;
            this.applicant_profilePhoneNumber.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.applicant_profilePhoneNumber.IconLeft = global::Job_Portal.Properties.Resources.phoneIcon;
            this.applicant_profilePhoneNumber.Location = new System.Drawing.Point(168, 315);
            this.applicant_profilePhoneNumber.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.applicant_profilePhoneNumber.Name = "applicant_profilePhoneNumber";
            this.applicant_profilePhoneNumber.PasswordChar = '\0';
            this.applicant_profilePhoneNumber.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.applicant_profilePhoneNumber.PlaceholderText = "Phone Number";
            this.applicant_profilePhoneNumber.SelectedText = "";
            this.applicant_profilePhoneNumber.Size = new System.Drawing.Size(270, 36);
            this.applicant_profilePhoneNumber.TabIndex = 46;
            this.applicant_profilePhoneNumber.TextChanged += new System.EventHandler(this.TextBox_TextChanged);
            // 
            // applicant_profileName
            // 
            this.applicant_profileName.Animated = true;
            this.applicant_profileName.BorderRadius = 8;
            this.applicant_profileName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.applicant_profileName.DefaultText = "";
            this.applicant_profileName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.applicant_profileName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.applicant_profileName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.applicant_profileName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.applicant_profileName.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
            this.applicant_profileName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.applicant_profileName.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.applicant_profileName.ForeColor = System.Drawing.Color.Black;
            this.applicant_profileName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.applicant_profileName.IconLeft = global::Job_Portal.Properties.Resources.userIcon;
            this.applicant_profileName.Location = new System.Drawing.Point(168, 240);
            this.applicant_profileName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.applicant_profileName.Name = "applicant_profileName";
            this.applicant_profileName.PasswordChar = '\0';
            this.applicant_profileName.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.applicant_profileName.PlaceholderText = "Agent name";
            this.applicant_profileName.SelectedText = "";
            this.applicant_profileName.Size = new System.Drawing.Size(270, 36);
            this.applicant_profileName.TabIndex = 44;
            this.applicant_profileName.TextChanged += new System.EventHandler(this.TextBox_TextChanged);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // MasterForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1072, 608);
            this.Controls.Add(this.panelContainer);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "MasterForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MasterForm";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.applicantProfile)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgSlide)).EndInit();
            this.panelContainer.ResumeLayout(false);
            this.pnl_applicantProfile.ResumeLayout(false);
            this.pnl_applicantProfile.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.applicant_profileImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panelContainer;
        private System.Windows.Forms.PictureBox imgSlide;
        private System.Windows.Forms.Label lbl_applicantName;
        private Guna.UI2.WinForms.Guna2Button btn_home;
        private Guna.UI2.WinForms.Guna2Button btn_findJob;
        private Guna.UI2.WinForms.Guna2Button btn_contact;
        private Guna.UI2.WinForms.Guna2Button btn_aboutUs;
        private Guna.UI2.WinForms.Guna2CirclePictureBox applicantProfile;
        private System.Windows.Forms.Panel pnl_applicantProfile;
        private System.Windows.Forms.Label lbl_updateApplicantImg;
        private Guna.UI2.WinForms.Guna2GradientButton btn_updateProfile;
        private System.Windows.Forms.Label lbl_applicantNameProfile;
        private Guna.UI2.WinForms.Guna2CirclePictureBox applicant_profileImage;
        private Guna.UI2.WinForms.Guna2CheckBox ch_oldPass;
        private Guna.UI2.WinForms.Guna2TextBox applicant_profileAddress;
        private Guna.UI2.WinForms.Guna2TextBox applicant_profileEmail;
        private Guna.UI2.WinForms.Guna2TextBox applicant_profileRePassword;
        private Guna.UI2.WinForms.Guna2TextBox applicant_profilePassword;
        private Guna.UI2.WinForms.Guna2TextBox applicant_profilePhoneNumber;
        private Guna.UI2.WinForms.Guna2TextBox applicant_profileName;
        private System.Windows.Forms.Panel panel2;
        private Guna.UI2.WinForms.Guna2CustomRadioButton rd_male;
        private System.Windows.Forms.Label label6;
        private Guna.UI2.WinForms.Guna2CustomRadioButton rd_female;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private Guna.UI2.WinForms.Guna2DateTimePicker dob_applicant;
        private Guna.UI2.WinForms.Guna2Button btn_logout;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private Guna.UI2.WinForms.Guna2ControlBox guna2ControlBox2;
        private Guna.UI2.WinForms.Guna2ControlBox guna2ControlBox1;
    }
}