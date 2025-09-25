namespace Job_Portal
{
    partial class UC_AppliedVacancy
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGrid_appliedVacancy = new System.Windows.Forms.DataGridView();
            this.downloadButton = new Guna.UI2.WinForms.Guna2Button();
            this.guna2HtmlLabel9 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid_appliedVacancy)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGrid_appliedVacancy
            // 
            this.dataGrid_appliedVacancy.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGrid_appliedVacancy.BackgroundColor = System.Drawing.Color.White;
            this.dataGrid_appliedVacancy.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Century Gothic", 15.2F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGrid_appliedVacancy.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGrid_appliedVacancy.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGrid_appliedVacancy.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGrid_appliedVacancy.Location = new System.Drawing.Point(0, 69);
            this.dataGrid_appliedVacancy.Name = "dataGrid_appliedVacancy";
            this.dataGrid_appliedVacancy.RowTemplate.Height = 26;
            this.dataGrid_appliedVacancy.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dataGrid_appliedVacancy.Size = new System.Drawing.Size(1144, 621);
            this.dataGrid_appliedVacancy.TabIndex = 0;
            this.dataGrid_appliedVacancy.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGrid_appliedVacancy_CellClick);
            // 
            // downloadButton
            // 
            this.downloadButton.Animated = true;
            this.downloadButton.BorderRadius = 15;
            this.downloadButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.downloadButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.downloadButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.downloadButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.downloadButton.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.downloadButton.ForeColor = System.Drawing.Color.White;
            this.downloadButton.HoverState.FillColor = System.Drawing.Color.Red;
            this.downloadButton.Location = new System.Drawing.Point(995, 8);
            this.downloadButton.Name = "downloadButton";
            this.downloadButton.Size = new System.Drawing.Size(140, 45);
            this.downloadButton.TabIndex = 1;
            this.downloadButton.Text = "Download CV";
            this.downloadButton.Click += new System.EventHandler(this.DownloadButton_Click);
            // 
            // guna2HtmlLabel9
            // 
            this.guna2HtmlLabel9.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel9.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel9.ForeColor = System.Drawing.Color.Black;
            this.guna2HtmlLabel9.Location = new System.Drawing.Point(421, 14);
            this.guna2HtmlLabel9.Name = "guna2HtmlLabel9";
            this.guna2HtmlLabel9.Size = new System.Drawing.Size(236, 39);
            this.guna2HtmlLabel9.TabIndex = 127;
            this.guna2HtmlLabel9.Text = "Applied Vacancies";
            // 
            // UC_AppliedVacancy
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.guna2HtmlLabel9);
            this.Controls.Add(this.downloadButton);
            this.Controls.Add(this.dataGrid_appliedVacancy);
            this.Name = "UC_AppliedVacancy";
            this.Size = new System.Drawing.Size(1147, 690);
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid_appliedVacancy)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGrid_appliedVacancy;
        private Guna.UI2.WinForms.Guna2Button downloadButton;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel9;
    }
}
