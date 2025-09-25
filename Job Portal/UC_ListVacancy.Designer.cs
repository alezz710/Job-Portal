namespace Job_Portal
{
    partial class UC_ListVacancy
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGrid_vacancy = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.guna2HtmlLabel8 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel7 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel9 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel6 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel5 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel4 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel3 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnl_data = new Guna.UI2.WinForms.Guna2Panel();
            this.date_LastApply = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.num_experience = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.cmb_education = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cmb_JobPeriod = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txb_Description = new Guna.UI2.WinForms.Guna2TextBox();
            this.txb_JobTitel = new Guna.UI2.WinForms.Guna2TextBox();
            this.txb_Salary = new Guna.UI2.WinForms.Guna2TextBox();
            this.txb_requirement = new Guna.UI2.WinForms.Guna2TextBox();
            this.txb_VacancyId = new Guna.UI2.WinForms.Guna2TextBox();
            this.btn_DeleteVacancy = new Guna.UI2.WinForms.Guna2Button();
            this.btn_UpdateVacancy = new Guna.UI2.WinForms.Guna2Button();
            this.btn_CleanVacancy = new Guna.UI2.WinForms.Guna2Button();
            this.ExporttoExcel = new Guna.UI2.WinForms.Guna2Button();
            this.ImportExcel = new Guna.UI2.WinForms.Guna2Button();
            this.ExportAgentstoPDF = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid_vacancy)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnl_data.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.num_experience)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGrid_vacancy
            // 
            this.dataGrid_vacancy.AllowUserToAddRows = false;
            this.dataGrid_vacancy.AllowUserToDeleteRows = false;
            this.dataGrid_vacancy.BackgroundColor = System.Drawing.Color.White;
            this.dataGrid_vacancy.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGrid_vacancy.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGrid_vacancy.GridColor = System.Drawing.Color.White;
            this.dataGrid_vacancy.Location = new System.Drawing.Point(0, 0);
            this.dataGrid_vacancy.Name = "dataGrid_vacancy";
            this.dataGrid_vacancy.ReadOnly = true;
            this.dataGrid_vacancy.RowHeadersWidth = 51;
            this.dataGrid_vacancy.RowTemplate.Height = 26;
            this.dataGrid_vacancy.Size = new System.Drawing.Size(721, 690);
            this.dataGrid_vacancy.TabIndex = 0;
            this.dataGrid_vacancy.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Vacancy_CellContentClick);
            this.dataGrid_vacancy.RowHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.DataGrid_vacancy_RowHeaderMouseClick);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(42)))), ((int)(((byte)(57)))));
            this.panel1.Controls.Add(this.guna2HtmlLabel8);
            this.panel1.Controls.Add(this.guna2HtmlLabel7);
            this.panel1.Controls.Add(this.guna2HtmlLabel9);
            this.panel1.Controls.Add(this.guna2HtmlLabel6);
            this.panel1.Controls.Add(this.guna2HtmlLabel5);
            this.panel1.Controls.Add(this.guna2HtmlLabel4);
            this.panel1.Controls.Add(this.guna2HtmlLabel3);
            this.panel1.Controls.Add(this.guna2HtmlLabel2);
            this.panel1.Controls.Add(this.guna2HtmlLabel1);
            this.panel1.Controls.Add(this.pnl_data);
            this.panel1.Controls.Add(this.btn_DeleteVacancy);
            this.panel1.Controls.Add(this.btn_UpdateVacancy);
            this.panel1.Controls.Add(this.btn_CleanVacancy);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel1.Location = new System.Drawing.Point(727, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(420, 690);
            this.panel1.TabIndex = 5;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // guna2HtmlLabel8
            // 
            this.guna2HtmlLabel8.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel8.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel8.ForeColor = System.Drawing.Color.White;
            this.guna2HtmlLabel8.Location = new System.Drawing.Point(6, 445);
            this.guna2HtmlLabel8.Name = "guna2HtmlLabel8";
            this.guna2HtmlLabel8.Size = new System.Drawing.Size(132, 27);
            this.guna2HtmlLabel8.TabIndex = 16;
            this.guna2HtmlLabel8.Text = "Last date \r\napply\r\n";
            this.guna2HtmlLabel8.Click += new System.EventHandler(this.guna2HtmlLabel8_Click);
            // 
            // guna2HtmlLabel7
            // 
            this.guna2HtmlLabel7.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel7.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel7.ForeColor = System.Drawing.Color.White;
            this.guna2HtmlLabel7.Location = new System.Drawing.Point(21, 378);
            this.guna2HtmlLabel7.Name = "guna2HtmlLabel7";
            this.guna2HtmlLabel7.Size = new System.Drawing.Size(96, 27);
            this.guna2HtmlLabel7.TabIndex = 15;
            this.guna2HtmlLabel7.Text = "Experience ";
            this.guna2HtmlLabel7.Click += new System.EventHandler(this.guna2HtmlLabel7_Click);
            // 
            // guna2HtmlLabel9
            // 
            this.guna2HtmlLabel9.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel9.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel9.ForeColor = System.Drawing.Color.White;
            this.guna2HtmlLabel9.Location = new System.Drawing.Point(19, 500);
            this.guna2HtmlLabel9.Name = "guna2HtmlLabel9";
            this.guna2HtmlLabel9.Size = new System.Drawing.Size(110, 27);
            this.guna2HtmlLabel9.TabIndex = 14;
            this.guna2HtmlLabel9.Text = "Employment";
            this.guna2HtmlLabel9.Click += new System.EventHandler(this.guna2HtmlLabel9_Click);
            // 
            // guna2HtmlLabel6
            // 
            this.guna2HtmlLabel6.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel6.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel6.ForeColor = System.Drawing.Color.White;
            this.guna2HtmlLabel6.Location = new System.Drawing.Point(17, 160);
            this.guna2HtmlLabel6.Name = "guna2HtmlLabel6";
            this.guna2HtmlLabel6.Size = new System.Drawing.Size(88, 27);
            this.guna2HtmlLabel6.TabIndex = 11;
            this.guna2HtmlLabel6.Text = "Education";
            this.guna2HtmlLabel6.Click += new System.EventHandler(this.guna2HtmlLabel6_Click);
            // 
            // guna2HtmlLabel5
            // 
            this.guna2HtmlLabel5.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel5.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel5.ForeColor = System.Drawing.Color.White;
            this.guna2HtmlLabel5.Location = new System.Drawing.Point(36, 558);
            this.guna2HtmlLabel5.Name = "guna2HtmlLabel5";
            this.guna2HtmlLabel5.Size = new System.Drawing.Size(55, 27);
            this.guna2HtmlLabel5.TabIndex = 10;
            this.guna2HtmlLabel5.Text = "Salary";
            this.guna2HtmlLabel5.Click += new System.EventHandler(this.guna2HtmlLabel5_Click);
            // 
            // guna2HtmlLabel4
            // 
            this.guna2HtmlLabel4.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel4.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel4.ForeColor = System.Drawing.Color.White;
            this.guna2HtmlLabel4.Location = new System.Drawing.Point(8, 242);
            this.guna2HtmlLabel4.Name = "guna2HtmlLabel4";
            this.guna2HtmlLabel4.Size = new System.Drawing.Size(121, 27);
            this.guna2HtmlLabel4.TabIndex = 9;
            this.guna2HtmlLabel4.Text = "Requirements";
            this.guna2HtmlLabel4.Click += new System.EventHandler(this.guna2HtmlLabel4_Click);
            // 
            // guna2HtmlLabel3
            // 
            this.guna2HtmlLabel3.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel3.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel3.ForeColor = System.Drawing.Color.White;
            this.guna2HtmlLabel3.Location = new System.Drawing.Point(17, 315);
            this.guna2HtmlLabel3.Name = "guna2HtmlLabel3";
            this.guna2HtmlLabel3.Size = new System.Drawing.Size(100, 27);
            this.guna2HtmlLabel3.TabIndex = 8;
            this.guna2HtmlLabel3.Text = "Description";
            this.guna2HtmlLabel3.Click += new System.EventHandler(this.guna2HtmlLabel3_Click);
            // 
            // guna2HtmlLabel2
            // 
            this.guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel2.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel2.ForeColor = System.Drawing.Color.White;
            this.guna2HtmlLabel2.Location = new System.Drawing.Point(36, 94);
            this.guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            this.guna2HtmlLabel2.Size = new System.Drawing.Size(41, 27);
            this.guna2HtmlLabel2.TabIndex = 7;
            this.guna2HtmlLabel2.Text = "Title";
            this.guna2HtmlLabel2.Click += new System.EventHandler(this.guna2HtmlLabel2_Click);
            // 
            // guna2HtmlLabel1
            // 
            this.guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel1.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel1.ForeColor = System.Drawing.Color.White;
            this.guna2HtmlLabel1.Location = new System.Drawing.Point(36, 33);
            this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            this.guna2HtmlLabel1.Size = new System.Drawing.Size(22, 27);
            this.guna2HtmlLabel1.TabIndex = 6;
            this.guna2HtmlLabel1.Text = "ID";
            this.guna2HtmlLabel1.Click += new System.EventHandler(this.guna2HtmlLabel1_Click);
            // 
            // pnl_data
            // 
            this.pnl_data.Controls.Add(this.date_LastApply);
            this.pnl_data.Controls.Add(this.num_experience);
            this.pnl_data.Controls.Add(this.cmb_education);
            this.pnl_data.Controls.Add(this.cmb_JobPeriod);
            this.pnl_data.Controls.Add(this.txb_Description);
            this.pnl_data.Controls.Add(this.txb_JobTitel);
            this.pnl_data.Controls.Add(this.txb_Salary);
            this.pnl_data.Controls.Add(this.txb_requirement);
            this.pnl_data.Controls.Add(this.txb_VacancyId);
            this.pnl_data.Location = new System.Drawing.Point(149, 5);
            this.pnl_data.Name = "pnl_data";
            this.pnl_data.Size = new System.Drawing.Size(268, 593);
            this.pnl_data.TabIndex = 4;
            this.pnl_data.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_data_Paint);
            // 
            // date_LastApply
            // 
            this.date_LastApply.Animated = true;
            this.date_LastApply.BorderRadius = 18;
            this.date_LastApply.Checked = true;
            this.date_LastApply.FillColor = System.Drawing.Color.White;
            this.date_LastApply.Font = new System.Drawing.Font("Segoe UI", 9.8F);
            this.date_LastApply.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.date_LastApply.Location = new System.Drawing.Point(7, 431);
            this.date_LastApply.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.date_LastApply.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.date_LastApply.Name = "date_LastApply";
            this.date_LastApply.Size = new System.Drawing.Size(251, 38);
            this.date_LastApply.TabIndex = 15;
            this.date_LastApply.Value = new System.DateTime(2023, 10, 26, 18, 51, 38, 328);
            this.date_LastApply.ValueChanged += new System.EventHandler(this.date_LastApply_ValueChanged);
            // 
            // num_experience
            // 
            this.num_experience.AutoRoundedCorners = true;
            this.num_experience.BackColor = System.Drawing.Color.Transparent;
            this.num_experience.BorderRadius = 18;
            this.num_experience.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.num_experience.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.num_experience.Location = new System.Drawing.Point(7, 373);
            this.num_experience.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.num_experience.Name = "num_experience";
            this.num_experience.Size = new System.Drawing.Size(251, 38);
            this.num_experience.TabIndex = 14;
            this.num_experience.UpDownButtonFillColor = System.Drawing.Color.LightSlateGray;
            this.num_experience.ValueChanged += new System.EventHandler(this.num_experience_ValueChanged);
            // 
            // cmb_education
            // 
            this.cmb_education.AutoRoundedCorners = true;
            this.cmb_education.BackColor = System.Drawing.Color.Transparent;
            this.cmb_education.BorderRadius = 17;
            this.cmb_education.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmb_education.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_education.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmb_education.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmb_education.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_education.ForeColor = System.Drawing.Color.Black;
            this.cmb_education.ItemHeight = 30;
            this.cmb_education.Items.AddRange(new object[] {
            "Bachelor\'s Degree",
            "Master\'s Degree"});
            this.cmb_education.Location = new System.Drawing.Point(7, 155);
            this.cmb_education.Name = "cmb_education";
            this.cmb_education.Size = new System.Drawing.Size(251, 36);
            this.cmb_education.TabIndex = 13;
            this.cmb_education.SelectedIndexChanged += new System.EventHandler(this.cmb_education_SelectedIndexChanged);
            // 
            // cmb_JobPeriod
            // 
            this.cmb_JobPeriod.AutoRoundedCorners = true;
            this.cmb_JobPeriod.BackColor = System.Drawing.Color.Transparent;
            this.cmb_JobPeriod.BorderRadius = 17;
            this.cmb_JobPeriod.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmb_JobPeriod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_JobPeriod.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmb_JobPeriod.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmb_JobPeriod.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_JobPeriod.ForeColor = System.Drawing.Color.Black;
            this.cmb_JobPeriod.ItemHeight = 30;
            this.cmb_JobPeriod.Items.AddRange(new object[] {
            "Full Time",
            "Part Time"});
            this.cmb_JobPeriod.Location = new System.Drawing.Point(7, 486);
            this.cmb_JobPeriod.Name = "cmb_JobPeriod";
            this.cmb_JobPeriod.Size = new System.Drawing.Size(251, 36);
            this.cmb_JobPeriod.TabIndex = 5;
            this.cmb_JobPeriod.SelectedIndexChanged += new System.EventHandler(this.cmb_JobPeriod_SelectedIndexChanged);
            // 
            // txb_Description
            // 
            this.txb_Description.AutoRoundedCorners = true;
            this.txb_Description.BorderRadius = 28;
            this.txb_Description.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txb_Description.DefaultText = "";
            this.txb_Description.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txb_Description.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txb_Description.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txb_Description.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txb_Description.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txb_Description.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txb_Description.ForeColor = System.Drawing.Color.Black;
            this.txb_Description.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txb_Description.Location = new System.Drawing.Point(7, 297);
            this.txb_Description.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txb_Description.Multiline = true;
            this.txb_Description.Name = "txb_Description";
            this.txb_Description.PasswordChar = '\0';
            this.txb_Description.PlaceholderText = "";
            this.txb_Description.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txb_Description.SelectedText = "";
            this.txb_Description.Size = new System.Drawing.Size(251, 59);
            this.txb_Description.TabIndex = 4;
            this.txb_Description.TextChanged += new System.EventHandler(this.txb_Description_TextChanged);
            // 
            // txb_JobTitel
            // 
            this.txb_JobTitel.AutoRoundedCorners = true;
            this.txb_JobTitel.BorderRadius = 18;
            this.txb_JobTitel.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txb_JobTitel.DefaultText = "";
            this.txb_JobTitel.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txb_JobTitel.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txb_JobTitel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txb_JobTitel.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txb_JobTitel.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txb_JobTitel.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txb_JobTitel.ForeColor = System.Drawing.Color.Black;
            this.txb_JobTitel.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txb_JobTitel.Location = new System.Drawing.Point(7, 89);
            this.txb_JobTitel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txb_JobTitel.Name = "txb_JobTitel";
            this.txb_JobTitel.PasswordChar = '\0';
            this.txb_JobTitel.PlaceholderText = "";
            this.txb_JobTitel.SelectedText = "";
            this.txb_JobTitel.Size = new System.Drawing.Size(251, 38);
            this.txb_JobTitel.TabIndex = 1;
            this.txb_JobTitel.TextChanged += new System.EventHandler(this.txb_JobTitel_TextChanged);
            // 
            // txb_Salary
            // 
            this.txb_Salary.BorderRadius = 18;
            this.txb_Salary.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txb_Salary.DefaultText = "";
            this.txb_Salary.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txb_Salary.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txb_Salary.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txb_Salary.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txb_Salary.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txb_Salary.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txb_Salary.ForeColor = System.Drawing.Color.Black;
            this.txb_Salary.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txb_Salary.IconRight = global::Job_Portal.Properties.Resources.dollarIco;
            this.txb_Salary.Location = new System.Drawing.Point(7, 542);
            this.txb_Salary.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txb_Salary.Name = "txb_Salary";
            this.txb_Salary.PasswordChar = '\0';
            this.txb_Salary.PlaceholderText = "";
            this.txb_Salary.SelectedText = "";
            this.txb_Salary.Size = new System.Drawing.Size(249, 38);
            this.txb_Salary.TabIndex = 6;
            this.txb_Salary.TextChanged += new System.EventHandler(this.txb_Salary_TextChanged);
            this.txb_Salary.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Txb_Salary_KeyPress);
            // 
            // txb_requirement
            // 
            this.txb_requirement.AutoRoundedCorners = true;
            this.txb_requirement.BorderRadius = 28;
            this.txb_requirement.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txb_requirement.DefaultText = "";
            this.txb_requirement.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txb_requirement.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txb_requirement.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txb_requirement.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txb_requirement.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txb_requirement.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txb_requirement.ForeColor = System.Drawing.Color.Black;
            this.txb_requirement.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txb_requirement.Location = new System.Drawing.Point(7, 218);
            this.txb_requirement.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txb_requirement.Multiline = true;
            this.txb_requirement.Name = "txb_requirement";
            this.txb_requirement.PasswordChar = '\0';
            this.txb_requirement.PlaceholderText = "";
            this.txb_requirement.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txb_requirement.SelectedText = "";
            this.txb_requirement.Size = new System.Drawing.Size(251, 59);
            this.txb_requirement.TabIndex = 3;
            this.txb_requirement.TextChanged += new System.EventHandler(this.txb_requirement_TextChanged);
            // 
            // txb_VacancyId
            // 
            this.txb_VacancyId.AutoRoundedCorners = true;
            this.txb_VacancyId.BorderRadius = 18;
            this.txb_VacancyId.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txb_VacancyId.DefaultText = "";
            this.txb_VacancyId.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txb_VacancyId.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txb_VacancyId.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txb_VacancyId.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txb_VacancyId.Enabled = false;
            this.txb_VacancyId.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txb_VacancyId.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txb_VacancyId.ForeColor = System.Drawing.Color.Black;
            this.txb_VacancyId.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txb_VacancyId.Location = new System.Drawing.Point(7, 28);
            this.txb_VacancyId.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txb_VacancyId.Name = "txb_VacancyId";
            this.txb_VacancyId.PasswordChar = '\0';
            this.txb_VacancyId.PlaceholderText = "";
            this.txb_VacancyId.ReadOnly = true;
            this.txb_VacancyId.SelectedText = "";
            this.txb_VacancyId.Size = new System.Drawing.Size(251, 38);
            this.txb_VacancyId.TabIndex = 6;
            this.txb_VacancyId.TextChanged += new System.EventHandler(this.txb_VacancyId_TextChanged);
            // 
            // btn_DeleteVacancy
            // 
            this.btn_DeleteVacancy.BackColor = System.Drawing.Color.Transparent;
            this.btn_DeleteVacancy.BorderRadius = 15;
            this.btn_DeleteVacancy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_DeleteVacancy.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_DeleteVacancy.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_DeleteVacancy.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_DeleteVacancy.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_DeleteVacancy.FillColor = System.Drawing.Color.Orange;
            this.btn_DeleteVacancy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_DeleteVacancy.ForeColor = System.Drawing.Color.White;
            this.btn_DeleteVacancy.Location = new System.Drawing.Point(306, 628);
            this.btn_DeleteVacancy.Name = "btn_DeleteVacancy";
            this.btn_DeleteVacancy.Size = new System.Drawing.Size(100, 40);
            this.btn_DeleteVacancy.TabIndex = 9;
            this.btn_DeleteVacancy.Text = "Delete";
            this.btn_DeleteVacancy.Click += new System.EventHandler(this.Btn_DeleteVacancy_Click);
            // 
            // btn_UpdateVacancy
            // 
            this.btn_UpdateVacancy.BackColor = System.Drawing.Color.Transparent;
            this.btn_UpdateVacancy.BorderRadius = 15;
            this.btn_UpdateVacancy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_UpdateVacancy.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_UpdateVacancy.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_UpdateVacancy.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_UpdateVacancy.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_UpdateVacancy.FillColor = System.Drawing.Color.DodgerBlue;
            this.btn_UpdateVacancy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_UpdateVacancy.ForeColor = System.Drawing.Color.White;
            this.btn_UpdateVacancy.Location = new System.Drawing.Point(171, 628);
            this.btn_UpdateVacancy.Name = "btn_UpdateVacancy";
            this.btn_UpdateVacancy.Size = new System.Drawing.Size(100, 40);
            this.btn_UpdateVacancy.TabIndex = 8;
            this.btn_UpdateVacancy.Text = "Update";
            this.btn_UpdateVacancy.Click += new System.EventHandler(this.Btn_UpdateVacancy_Click);
            // 
            // btn_CleanVacancy
            // 
            this.btn_CleanVacancy.BackColor = System.Drawing.Color.Transparent;
            this.btn_CleanVacancy.BorderRadius = 15;
            this.btn_CleanVacancy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_CleanVacancy.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_CleanVacancy.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_CleanVacancy.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_CleanVacancy.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_CleanVacancy.FillColor = System.Drawing.Color.MediumSeaGreen;
            this.btn_CleanVacancy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_CleanVacancy.ForeColor = System.Drawing.Color.White;
            this.btn_CleanVacancy.Location = new System.Drawing.Point(36, 628);
            this.btn_CleanVacancy.Name = "btn_CleanVacancy";
            this.btn_CleanVacancy.Size = new System.Drawing.Size(100, 40);
            this.btn_CleanVacancy.TabIndex = 7;
            this.btn_CleanVacancy.Text = "Clean";
            this.btn_CleanVacancy.Click += new System.EventHandler(this.Btn_CleanVacancy_Click);
            // 
            // ExporttoExcel
            // 
            this.ExporttoExcel.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.ExporttoExcel.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.ExporttoExcel.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.ExporttoExcel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.ExporttoExcel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ExporttoExcel.ForeColor = System.Drawing.Color.White;
            this.ExporttoExcel.Location = new System.Drawing.Point(523, 540);
            this.ExporttoExcel.Name = "ExporttoExcel";
            this.ExporttoExcel.Size = new System.Drawing.Size(180, 45);
            this.ExporttoExcel.TabIndex = 6;
            this.ExporttoExcel.Text = "Export to Excel";
            this.ExporttoExcel.Click += new System.EventHandler(this.guna2Button1_Click);
            // 
            // ImportExcel
            // 
            this.ImportExcel.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.ImportExcel.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.ImportExcel.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.ImportExcel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.ImportExcel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ImportExcel.ForeColor = System.Drawing.Color.White;
            this.ImportExcel.Location = new System.Drawing.Point(523, 623);
            this.ImportExcel.Name = "ImportExcel";
            this.ImportExcel.Size = new System.Drawing.Size(180, 45);
            this.ImportExcel.TabIndex = 7;
            this.ImportExcel.Text = "ImportExcel";
            this.ImportExcel.Click += new System.EventHandler(this.guna2Button2_Click);
            // 
            // ExportAgentstoPDF
            // 
            this.ExportAgentstoPDF.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.ExportAgentstoPDF.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.ExportAgentstoPDF.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.ExportAgentstoPDF.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.ExportAgentstoPDF.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ExportAgentstoPDF.ForeColor = System.Drawing.Color.White;
            this.ExportAgentstoPDF.Location = new System.Drawing.Point(158, 623);
            this.ExportAgentstoPDF.Name = "ExportAgentstoPDF";
            this.ExportAgentstoPDF.Size = new System.Drawing.Size(227, 45);
            this.ExportAgentstoPDF.TabIndex = 8;
            this.ExportAgentstoPDF.Text = "Export Agents to PDF";
            this.ExportAgentstoPDF.Click += new System.EventHandler(this.guna2Button3_Click);
            // 
            // UC_ListVacancy
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.ExportAgentstoPDF);
            this.Controls.Add(this.ImportExcel);
            this.Controls.Add(this.ExporttoExcel);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dataGrid_vacancy);
            this.Name = "UC_ListVacancy";
            this.Size = new System.Drawing.Size(1147, 690);
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid_vacancy)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnl_data.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.num_experience)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGrid_vacancy;
        private System.Windows.Forms.Panel panel1;
        private Guna.UI2.WinForms.Guna2Button btn_DeleteVacancy;
        private Guna.UI2.WinForms.Guna2Button btn_UpdateVacancy;
        private Guna.UI2.WinForms.Guna2Button btn_CleanVacancy;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel5;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel4;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel3;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2Panel pnl_data;
        private Guna.UI2.WinForms.Guna2TextBox txb_Description;
        private Guna.UI2.WinForms.Guna2TextBox txb_JobTitel;
        private Guna.UI2.WinForms.Guna2TextBox txb_Salary;
        private Guna.UI2.WinForms.Guna2TextBox txb_requirement;
        private Guna.UI2.WinForms.Guna2TextBox txb_VacancyId;
        private Guna.UI2.WinForms.Guna2ComboBox cmb_JobPeriod;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel6;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel9;
        private Guna.UI2.WinForms.Guna2ComboBox cmb_education;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel8;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel7;
        private Guna.UI2.WinForms.Guna2DateTimePicker date_LastApply;
        private Guna.UI2.WinForms.Guna2NumericUpDown num_experience;
        private Guna.UI2.WinForms.Guna2Button ExporttoExcel;
        private Guna.UI2.WinForms.Guna2Button ImportExcel;
        private Guna.UI2.WinForms.Guna2Button ExportAgentstoPDF;
    }
}
