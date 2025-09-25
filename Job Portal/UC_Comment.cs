using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Job_Portal
{
    public partial class UC_Comment : UserControl
    {
        public UC_Comment()
        {
            InitializeComponent();
        }

        private void GenerateDynamicUserControl()
        {
            using (var dc = new DBClassDataContext())
            {
                var comments = dc.Applicants
                    .Where(a => a.comment != null)
                    .Select(a => new
                    {
                        a.name,
                        a.email,
                        a.comment,
                        a.pic
                    })
                    .ToList();

                if (comments.Count == 0)
                {
                    lbl_comment.Visible = true;
                }
                else
                {
                    string basePath = @"C:\Users\mohammed\Documents\Vob PortalJob Portal\Images Agents";

                    foreach (var comment in comments)
                    {
                        if (!string.IsNullOrEmpty(comment.pic))
                        {
                            string fileName = Path.GetFileName(comment.pic); // يستخرج فقط اسم الصورة
                            string newPath = Path.Combine(basePath, fileName);

                            if (File.Exists(newPath)) // تأكد أن الصورة موجودة
                            {
                                Image pic = Image.FromFile(newPath);

                                uc_ApplicantComment commentControl = new uc_ApplicantComment();
                                commentControl.Comment_Pic = pic;
                                commentControl.Comment_Name = comment.name;
                                commentControl.Comment_Email = comment.email;
                                commentControl.Comment_Content = comment.comment;

                                flowLayoutPanel1.Controls.Add(commentControl);
                            }
                        }
                    }
                }
            }
        }


        private void UC_Comment_Load(object sender, EventArgs e)
        {
            GenerateDynamicUserControl();
        }
    }
}

