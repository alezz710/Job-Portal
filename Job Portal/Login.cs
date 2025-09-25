using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;

namespace Job_Portal
{
    public partial class LoginForm : Form
    {

        public int LogoutValue { get; set; }

        public LoginForm()
        {
            InitializeComponent();
        }


        private void CreateAccount_Click(object sender, EventArgs e)
        {
            Register registerFrm = new Register();
            this.Hide();
            registerFrm.Show();
        }

        private int loggedInApplicantId;
        private int loggedInAgenttId;
        private int loggedInAdminId;
        private void Btn_login_Click(object sender, EventArgs e)
        {
            DBClassDataContext dc = new DBClassDataContext();

            string userEmail = txb_loginName.Text;
            string password = txb_loginPassword.Text;

            if (toggle_admin.Checked)
            {
                var admin = dc.Admins.FirstOrDefault(x => x.email == userEmail && x.password == password);

                if (admin != null)
                {
                    loggedInAdminId = admin.admin_Id;
                    MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    OpenAdminDashboard();
                }
                else
                {
                    MessageBox.Show("Invalid email or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                var applicant = dc.Applicants.FirstOrDefault(x => x.email == userEmail && x.password == password);
                var agent = dc.Agents.FirstOrDefault(x => x.email == userEmail && x.password == password);

                if (applicant != null)
                {
                    if (applicant.applicant_status == '0')
                    {
                        MessageBox.Show("Your account has been blocked.", "Blocked Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        loggedInApplicantId = applicant.applicant_Id;
                        MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        OpenApplicantDashboard(loggedInApplicantId);
                    }
                }
                else if (agent != null)
                {
                    if (agent.agent_status == '0')
                    {
                        MessageBox.Show("Your account has been blocked.", "Blocked Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        loggedInAgenttId = agent.agent_Id;
                        MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        OpenAgentDashboard(loggedInAgenttId);
                    }
                }
                else
                {
                    MessageBox.Show("Invalid email or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void OpenAgentDashboard(int id)
        {
            AgentDashboard agentForm = new AgentDashboard(id);
            agentForm.Show();
            this.Hide(); // Hide the current login form if desired
        }

        private void OpenApplicantDashboard(int id)
        {
            //MasterPage masterForm = new MasterPage(id);
            //masterForm.Show();
            //this.Hide(); // Hide the current login form if desired

            MasterForm masterForm = new MasterForm(id);
            masterForm.Show();
            this.Hide(); // Hide the current login form if desired

        }


        private void OpenAdminDashboard()
        {
            AdminDashboard adminDashboard = new AdminDashboard();
            adminDashboard.Show();
            this.Hide();
        }

        private void Label2_Click(object sender, EventArgs e)
        {
            MasterForm masterForm = new MasterForm(0);
            masterForm.Show();
            this.Hide();
        }

        private void PictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void Btn_ForgotPassword_Click(object sender, EventArgs e)
        {
            {
                string userEmail = txb_loginName.Text.Trim();
                if (string.IsNullOrEmpty(userEmail))
                {
                    MessageBox.Show("Please enter your email first.", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (DBClassDataContext dc = new DBClassDataContext())
                {
                    // نبحث عن المستخدم (Applicant / Agent / Admin)
                    var applicant = dc.Applicants.FirstOrDefault(a => a.email == userEmail);
                    var agent = dc.Agents.FirstOrDefault(a => a.email == userEmail);
                    var admin = dc.Admins.FirstOrDefault(a => a.email == userEmail);

                    if (applicant == null && agent == null && admin == null)
                    {
                        MessageBox.Show("Email not found in the system.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // إنشاء كلمة مرور جديدة عشوائية
                    string newPassword = Guid.NewGuid().ToString().Substring(0, 8);

                    // تحديث كلمة المرور مباشرة في قاعدة البيانات (ExecuteCommand)
                    if (applicant != null)
                    {
                        dc.ExecuteCommand("UPDATE Applicant SET password = {0} WHERE email = {1}",
                            newPassword, userEmail);
                    }
                    else if (agent != null)
                    {
                        dc.ExecuteCommand("UPDATE Agent SET password = {0} WHERE email = {1}",
                            newPassword, userEmail);
                    }
                    else if (admin != null)
                    {
                        dc.ExecuteCommand("UPDATE Admin SET password = {0} WHERE email = {1}",
                            newPassword, userEmail);
                    }

                    // إرسال كلمة السر الجديدة عبر الإيميل
                    try
                    {
                        MailMessage mail = new MailMessage();
                        mail.From = new MailAddress("alezzz7770@gmail.com", "Job Portal System");
                        mail.To.Add(userEmail);
                        mail.Subject = "Password Reset - Job Portal";
                        mail.Body = $"Your new password is: {newPassword}";

                        SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                        smtp.Credentials = new NetworkCredential("alezzz7770@gmail.com", "wpst rbbw lbqo nwdd");
                        smtp.EnableSsl = true;

                        smtp.Send(mail);

                        MessageBox.Show("A new password has been sent to your email.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error sending email: " + ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        }
}


