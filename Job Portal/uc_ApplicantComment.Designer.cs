namespace Job_Portal
{
    partial class uc_ApplicantComment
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
            this.components = new System.ComponentModel.Container();
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.guna2CustomGradientPanel1 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.commentImg = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.commentContent = new Guna.UI2.WinForms.Guna2TextBox();
            this.commentEmail = new System.Windows.Forms.Label();
            this.commentName = new System.Windows.Forms.Label();
            this.guna2CustomGradientPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.commentImg)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.BorderRadius = 30;
            this.guna2Elipse1.TargetControl = this;
            // 
            // guna2CustomGradientPanel1
            // 
            this.guna2CustomGradientPanel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2CustomGradientPanel1.BorderColor = System.Drawing.Color.Black;
            this.guna2CustomGradientPanel1.BorderRadius = 30;
            this.guna2CustomGradientPanel1.Controls.Add(this.commentImg);
            this.guna2CustomGradientPanel1.Controls.Add(this.commentContent);
            this.guna2CustomGradientPanel1.Controls.Add(this.commentEmail);
            this.guna2CustomGradientPanel1.Controls.Add(this.commentName);
            this.guna2CustomGradientPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2CustomGradientPanel1.FillColor = System.Drawing.Color.LightGray;
            this.guna2CustomGradientPanel1.FillColor2 = System.Drawing.Color.LightGray;
            this.guna2CustomGradientPanel1.FillColor4 = System.Drawing.Color.Orange;
            this.guna2CustomGradientPanel1.Location = new System.Drawing.Point(0, 0);
            this.guna2CustomGradientPanel1.Name = "guna2CustomGradientPanel1";
            this.guna2CustomGradientPanel1.Size = new System.Drawing.Size(495, 162);
            this.guna2CustomGradientPanel1.TabIndex = 0;
            // 
            // commentImg
            // 
            this.commentImg.BackColor = System.Drawing.Color.Transparent;
            this.commentImg.Cursor = System.Windows.Forms.Cursors.Default;
            this.commentImg.FillColor = System.Drawing.Color.Silver;
            this.commentImg.ImageRotate = 0F;
            this.commentImg.Location = new System.Drawing.Point(28, 13);
            this.commentImg.Name = "commentImg";
            this.commentImg.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.commentImg.Size = new System.Drawing.Size(110, 110);
            this.commentImg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.commentImg.TabIndex = 7;
            this.commentImg.TabStop = false;
            // 
            // commentContent
            // 
            this.commentContent.AutoScroll = true;
            this.commentContent.BackColor = System.Drawing.Color.Transparent;
            this.commentContent.BorderRadius = 10;
            this.commentContent.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.commentContent.DefaultText = "";
            this.commentContent.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.commentContent.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.commentContent.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.commentContent.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.commentContent.Enabled = false;
            this.commentContent.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.commentContent.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.commentContent.ForeColor = System.Drawing.Color.Black;
            this.commentContent.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.commentContent.Location = new System.Drawing.Point(161, 61);
            this.commentContent.Margin = new System.Windows.Forms.Padding(20, 4, 4, 4);
            this.commentContent.Name = "commentContent";
            this.commentContent.PasswordChar = '\0';
            this.commentContent.PlaceholderForeColor = System.Drawing.Color.Black;
            this.commentContent.PlaceholderText = "Comment";
            this.commentContent.SelectedText = "";
            this.commentContent.Size = new System.Drawing.Size(305, 85);
            this.commentContent.TabIndex = 6;
            // 
            // commentEmail
            // 
            this.commentEmail.AutoSize = true;
            this.commentEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.commentEmail.Location = new System.Drawing.Point(168, 24);
            this.commentEmail.Name = "commentEmail";
            this.commentEmail.Size = new System.Drawing.Size(46, 20);
            this.commentEmail.TabIndex = 4;
            this.commentEmail.Text = "Email";
            // 
            // commentName
            // 
            this.commentName.AutoSize = true;
            this.commentName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.commentName.Location = new System.Drawing.Point(54, 130);
            this.commentName.Name = "commentName";
            this.commentName.Size = new System.Drawing.Size(51, 20);
            this.commentName.TabIndex = 5;
            this.commentName.Text = "Name";
            // 
            // uc_ApplicantComment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.guna2CustomGradientPanel1);
            this.Margin = new System.Windows.Forms.Padding(100, 30, 3, 3);
            this.Name = "uc_ApplicantComment";
            this.Size = new System.Drawing.Size(495, 162);
            this.MouseEnter += new System.EventHandler(this.Uc_ApplicantComment_MouseEnter);
            this.MouseLeave += new System.EventHandler(this.Uc_ApplicantComment_MouseLeave);
            this.guna2CustomGradientPanel1.ResumeLayout(false);
            this.guna2CustomGradientPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.commentImg)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel1;
        private Guna.UI2.WinForms.Guna2CirclePictureBox commentImg;
        private Guna.UI2.WinForms.Guna2TextBox commentContent;
        private System.Windows.Forms.Label commentEmail;
        private System.Windows.Forms.Label commentName;
    }
}
