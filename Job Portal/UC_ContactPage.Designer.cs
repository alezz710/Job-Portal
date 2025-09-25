namespace Job_Portal
{
    partial class UC_ContactPage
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
            this.label1 = new System.Windows.Forms.Label();
            this.txb_comment = new Guna.UI2.WinForms.Guna2TextBox();
            this.btn_SendMsg = new Guna.UI2.WinForms.Guna2Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(219, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(443, 41);
            this.label1.TabIndex = 4;
            this.label1.Text = "Comments For The Developers :";
            // 
            // txb_comment
            // 
            this.txb_comment.AutoSize = true;
            this.txb_comment.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txb_comment.BorderRadius = 20;
            this.txb_comment.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txb_comment.CustomizableEdges.BottomRight = false;
            this.txb_comment.DefaultText = "";
            this.txb_comment.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txb_comment.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txb_comment.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txb_comment.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txb_comment.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.txb_comment.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txb_comment.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txb_comment.ForeColor = System.Drawing.Color.Black;
            this.txb_comment.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txb_comment.Location = new System.Drawing.Point(226, 138);
            this.txb_comment.Margin = new System.Windows.Forms.Padding(5, 7, 5, 7);
            this.txb_comment.Multiline = true;
            this.txb_comment.Name = "txb_comment";
            this.txb_comment.PasswordChar = '\0';
            this.txb_comment.PlaceholderForeColor = System.Drawing.Color.Black;
            this.txb_comment.PlaceholderText = "Write your comment";
            this.txb_comment.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txb_comment.SelectedText = "";
            this.txb_comment.Size = new System.Drawing.Size(601, 236);
            this.txb_comment.TabIndex = 5;
            // 
            // btn_SendMsg
            // 
            this.btn_SendMsg.Animated = true;
            this.btn_SendMsg.BorderRadius = 15;
            this.btn_SendMsg.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_SendMsg.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_SendMsg.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_SendMsg.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_SendMsg.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(212)))));
            this.btn_SendMsg.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_SendMsg.ForeColor = System.Drawing.Color.White;
            this.btn_SendMsg.Location = new System.Drawing.Point(706, 409);
            this.btn_SendMsg.Name = "btn_SendMsg";
            this.btn_SendMsg.Size = new System.Drawing.Size(121, 51);
            this.btn_SendMsg.TabIndex = 23;
            this.btn_SendMsg.Text = "Send";
            this.btn_SendMsg.Click += new System.EventHandler(this.Btn_SendMsg_Click);
            // 
            // UC_ContactPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btn_SendMsg);
            this.Controls.Add(this.txb_comment);
            this.Controls.Add(this.label1);
            this.Name = "UC_ContactPage";
            this.Size = new System.Drawing.Size(863, 608);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2TextBox txb_comment;
        private Guna.UI2.WinForms.Guna2Button btn_SendMsg;
    }
}
