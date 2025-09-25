using System;
using System.Linq;
using System.Windows.Forms;

namespace Job_Portal
{
    public partial class UC_ContactPage : UserControl
    {
        private int loggedInApplicantId;

        public UC_ContactPage(int ApplicantId)
        {
            InitializeComponent();
            loggedInApplicantId = ApplicantId;
        }

        private void Btn_SendMsg_Click(object sender, EventArgs e)
        {
            if (loggedInApplicantId == 0)
            {
                MessageBox.Show("Please login or register to send comment.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string comment = txb_comment.Text; // Get the comment from the TextBox or any other input control

            using (var dc = new DBClassDataContext()) // Replace "YourDbContext" with your actual DbContext class
            {
                // Check if the comment already exists for the applicant
                var existingApplicant = dc.Applicants.FirstOrDefault(a => a.applicant_Id == loggedInApplicantId);
                if (existingApplicant != null)
                {
                    // Comment already exists, update the existing record
                    existingApplicant.comment = comment;
                }
                else
                {
                    // Comment does not exist, insert a new record
                    dc.Applicants.InsertOnSubmit(new Applicant { applicant_Id = loggedInApplicantId, comment = comment });
                }

                dc.SubmitChanges();

                MessageBox.Show("Comment Send Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}