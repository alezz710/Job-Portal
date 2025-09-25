namespace Job_Portal
{
    partial class UC_AdminListVacancy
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pnl_vacancy = new Guna.UI2.WinForms.Guna2Panel();
            this.txb_Applicant = new Guna.UI2.WinForms.Guna2TextBox();
            this.txb_Vacancy = new Guna.UI2.WinForms.Guna2TextBox();
            this.txb_Agent = new Guna.UI2.WinForms.Guna2TextBox();
            this.btn_CleanVacancy = new Guna.UI2.WinForms.Guna2Button();
            this.vacancy_dataGrid = new System.Windows.Forms.DataGridView();
            this.ImportExcel = new Guna.UI2.WinForms.Guna2Button();
            this.ExporttoExcel = new Guna.UI2.WinForms.Guna2Button();
            this.ExportAgentstoPDF = new Guna.UI2.WinForms.Guna2Button();
            this.panel1.SuspendLayout();
            this.pnl_vacancy.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.vacancy_dataGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(42)))), ((int)(((byte)(57)))));
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.pnl_vacancy);
            this.panel1.Controls.Add(this.btn_CleanVacancy);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel1.Location = new System.Drawing.Point(742, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(569, 690);
            this.panel1.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 14.2F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(51, 508);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(130, 32);
            this.label4.TabIndex = 118;
            this.label4.Text = "Applicant :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 14.2F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(51, 410);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(114, 32);
            this.label3.TabIndex = 119;
            this.label3.Text = "Vacancy :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 14.2F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(51, 312);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 32);
            this.label1.TabIndex = 120;
            this.label1.Text = "Agent : ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 24.2F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(87, 103);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(356, 55);
            this.label2.TabIndex = 117;
            this.label2.Text = "Agents\' Vacancies";
            // 
            // pnl_vacancy
            // 
            this.pnl_vacancy.Controls.Add(this.txb_Applicant);
            this.pnl_vacancy.Controls.Add(this.txb_Vacancy);
            this.pnl_vacancy.Controls.Add(this.txb_Agent);
            this.pnl_vacancy.Location = new System.Drawing.Point(255, 260);
            this.pnl_vacancy.Name = "pnl_vacancy";
            this.pnl_vacancy.Size = new System.Drawing.Size(299, 307);
            this.pnl_vacancy.TabIndex = 116;
            // 
            // txb_Applicant
            // 
            this.txb_Applicant.BorderRadius = 15;
            this.txb_Applicant.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txb_Applicant.DefaultText = "";
            this.txb_Applicant.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txb_Applicant.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txb_Applicant.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txb_Applicant.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txb_Applicant.Enabled = false;
            this.txb_Applicant.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txb_Applicant.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txb_Applicant.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txb_Applicant.Location = new System.Drawing.Point(13, 239);
            this.txb_Applicant.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txb_Applicant.Name = "txb_Applicant";
            this.txb_Applicant.PasswordChar = '\0';
            this.txb_Applicant.PlaceholderText = "";
            this.txb_Applicant.SelectedText = "";
            this.txb_Applicant.Size = new System.Drawing.Size(262, 41);
            this.txb_Applicant.TabIndex = 0;
            // 
            // txb_Vacancy
            // 
            this.txb_Vacancy.BorderRadius = 15;
            this.txb_Vacancy.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txb_Vacancy.DefaultText = "";
            this.txb_Vacancy.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txb_Vacancy.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txb_Vacancy.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txb_Vacancy.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txb_Vacancy.Enabled = false;
            this.txb_Vacancy.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txb_Vacancy.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txb_Vacancy.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txb_Vacancy.Location = new System.Drawing.Point(13, 141);
            this.txb_Vacancy.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txb_Vacancy.Name = "txb_Vacancy";
            this.txb_Vacancy.PasswordChar = '\0';
            this.txb_Vacancy.PlaceholderText = "";
            this.txb_Vacancy.SelectedText = "";
            this.txb_Vacancy.Size = new System.Drawing.Size(262, 41);
            this.txb_Vacancy.TabIndex = 0;
            // 
            // txb_Agent
            // 
            this.txb_Agent.BorderRadius = 15;
            this.txb_Agent.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txb_Agent.DefaultText = "";
            this.txb_Agent.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txb_Agent.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txb_Agent.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txb_Agent.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txb_Agent.Enabled = false;
            this.txb_Agent.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txb_Agent.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txb_Agent.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txb_Agent.Location = new System.Drawing.Point(13, 43);
            this.txb_Agent.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txb_Agent.Name = "txb_Agent";
            this.txb_Agent.PasswordChar = '\0';
            this.txb_Agent.PlaceholderText = "";
            this.txb_Agent.SelectedText = "";
            this.txb_Agent.Size = new System.Drawing.Size(262, 41);
            this.txb_Agent.TabIndex = 0;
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
            this.btn_CleanVacancy.Location = new System.Drawing.Point(58, 621);
            this.btn_CleanVacancy.Name = "btn_CleanVacancy";
            this.btn_CleanVacancy.Size = new System.Drawing.Size(450, 40);
            this.btn_CleanVacancy.TabIndex = 3;
            this.btn_CleanVacancy.Text = "Clean";
            this.btn_CleanVacancy.Click += new System.EventHandler(this.Btn_CleanVacancy_Click);
            // 
            // vacancy_dataGrid
            // 
            this.vacancy_dataGrid.AllowUserToAddRows = false;
            this.vacancy_dataGrid.AllowUserToDeleteRows = false;
            this.vacancy_dataGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.vacancy_dataGrid.BackgroundColor = System.Drawing.Color.White;
            this.vacancy_dataGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.vacancy_dataGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.vacancy_dataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.vacancy_dataGrid.DefaultCellStyle = dataGridViewCellStyle6;
            this.vacancy_dataGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.vacancy_dataGrid.GridColor = System.Drawing.Color.White;
            this.vacancy_dataGrid.Location = new System.Drawing.Point(0, 0);
            this.vacancy_dataGrid.Name = "vacancy_dataGrid";
            this.vacancy_dataGrid.ReadOnly = true;
            this.vacancy_dataGrid.RowHeadersWidth = 51;
            this.vacancy_dataGrid.RowTemplate.Height = 26;
            this.vacancy_dataGrid.Size = new System.Drawing.Size(742, 690);
            this.vacancy_dataGrid.TabIndex = 6;
            this.vacancy_dataGrid.RowHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.DataGrid_vacancy_RowHeaderMouseClick);
            // 
            // ImportExcel
            // 
            this.ImportExcel.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.ImportExcel.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.ImportExcel.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.ImportExcel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.ImportExcel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ImportExcel.ForeColor = System.Drawing.Color.White;
            this.ImportExcel.Location = new System.Drawing.Point(528, 591);
            this.ImportExcel.Name = "ImportExcel";
            this.ImportExcel.Size = new System.Drawing.Size(180, 45);
            this.ImportExcel.TabIndex = 7;
            this.ImportExcel.Text = "ImportExcel";
            this.ImportExcel.Click += new System.EventHandler(this.ImportExcel_Click);
            // 
            // ExporttoExcel
            // 
            this.ExporttoExcel.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.ExporttoExcel.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.ExporttoExcel.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.ExporttoExcel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.ExporttoExcel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ExporttoExcel.ForeColor = System.Drawing.Color.White;
            this.ExporttoExcel.Location = new System.Drawing.Point(528, 499);
            this.ExporttoExcel.Name = "ExporttoExcel";
            this.ExporttoExcel.Size = new System.Drawing.Size(180, 45);
            this.ExporttoExcel.TabIndex = 8;
            this.ExporttoExcel.Text = "Export to Excel";
            this.ExporttoExcel.Click += new System.EventHandler(this.ExporttoExcel_Click);
            // 
            // ExportAgentstoPDF
            // 
            this.ExportAgentstoPDF.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.ExportAgentstoPDF.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.ExportAgentstoPDF.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.ExportAgentstoPDF.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.ExportAgentstoPDF.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ExportAgentstoPDF.ForeColor = System.Drawing.Color.White;
            this.ExportAgentstoPDF.Location = new System.Drawing.Point(195, 499);
            this.ExportAgentstoPDF.Name = "ExportAgentstoPDF";
            this.ExportAgentstoPDF.Size = new System.Drawing.Size(237, 45);
            this.ExportAgentstoPDF.TabIndex = 9;
            this.ExportAgentstoPDF.Text = "Export Agents to PDF";
            this.ExportAgentstoPDF.Click += new System.EventHandler(this.ExportAgentstoPDF_Click);
            // 
            // UC_AdminListVacancy
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.ExportAgentstoPDF);
            this.Controls.Add(this.ExporttoExcel);
            this.Controls.Add(this.ImportExcel);
            this.Controls.Add(this.vacancy_dataGrid);
            this.Controls.Add(this.panel1);
            this.Name = "UC_AdminListVacancy";
            this.Size = new System.Drawing.Size(1311, 690);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnl_vacancy.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.vacancy_dataGrid)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private Guna.UI2.WinForms.Guna2Button btn_CleanVacancy;
        private Guna.UI2.WinForms.Guna2Panel pnl_vacancy;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView vacancy_dataGrid;
        private Guna.UI2.WinForms.Guna2TextBox txb_Applicant;
        private Guna.UI2.WinForms.Guna2TextBox txb_Vacancy;
        private Guna.UI2.WinForms.Guna2TextBox txb_Agent;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2Button ImportExcel;
        private Guna.UI2.WinForms.Guna2Button ExporttoExcel;
        private Guna.UI2.WinForms.Guna2Button ExportAgentstoPDF;
    }
}
