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
    public partial class UC_AgentDash : UserControl
    {
        private int loggedInAgentId;

        public UC_AgentDash(int agentId)
        {
            InitializeComponent();

            loggedInAgentId = agentId;

            // Display the number of vacancies
            DisplayVacancyCount();

            // Display the number of applicants
            DisplayApplicantCount();
        }

        private void DisplayVacancyCount()
        {
            DBClassDataContext dc = new DBClassDataContext();

            // Get the count of vacancies posted by the agent
            int vacancyCount = dc.Vacancies.Count(v => v.agent_Id == loggedInAgentId);

            // Set the vacancy count label text
            lbl_VacancyNum.Text = vacancyCount.ToString();
        }

        private void DisplayApplicantCount()
        {
            DBClassDataContext dc = new DBClassDataContext();

            // Get the count of applicants who applied to vacancies posted by the agent
            int applicantCount = dc.AppliedVacancies
                .Where(av => av.agent_Id == loggedInAgentId)
                .Select(av => av.applicant_Id)
                .Distinct()
                .Count();

            // Set the applicant count label text
            lbl_ApplicantNum.Text = applicantCount.ToString();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
           

        }

        private void btn_ceruat_Click(object sender, EventArgs e)
        {
            Register registerFrm = new Register();
            this.Hide(); // إخفاء الفورم الحالي

            registerFrm.FormClosed += (s, args) => this.Show(); // لما يقفل Register يرجع LoginForm
            registerFrm.Show();

        }
    }
}