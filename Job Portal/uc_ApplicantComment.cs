    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Data;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Windows.Forms;

    namespace Job_Portal
    {
        public partial class uc_ApplicantComment : UserControl
        {
            public uc_ApplicantComment()
            {
                InitializeComponent();
            }

            private Image pic;
            private string name;
            private string email;
            private string content;

            [Category("Custom props")]

            public Image Comment_Pic
            {
                get { return pic; }
                set { pic = value; commentImg.Image = value; }
            }

            [Category("Custom props")]

            public string Comment_Name
            {
                get { return name; }
                set { name = value; commentName.Text= value; }
            }

            [Category("Custom props")]

            public string Comment_Email
            {
                get { return email; }
                set { email = value; commentEmail.Text = value; }
            }

            [Category("Custom props")]

            public string Comment_Content
            {
                get { return content; }
                set { content = value; commentContent.Text = value; }
            }

            private void Uc_ApplicantComment_MouseEnter(object sender, EventArgs e)
            {
                this.BackColor = Color.FromArgb(217, 229, 242);

            }

            private void Uc_ApplicantComment_MouseLeave(object sender, EventArgs e)
            {
                this.BackColor = Color.FromArgb(255, 255, 255);
            }
        }
    }
