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
    public partial class UC_AdminDash : UserControl
    {
        public UC_AdminDash()
        {
            InitializeComponent();

            CountAndDisplayRowCount();
        }


        private void CountAndDisplayRowCount()
        {
            DBClassDataContext dc = new DBClassDataContext();
            try
            {
                
                int Applicant_Count = dc.Applicants.Count();
                lbl_ApplicantNum.Text = Applicant_Count.ToString();

                int Agent_Count = dc.Agents.Count();
                lbl_AgentNum.Text = Agent_Count.ToString();

                int Vacancy_Count = dc.Vacancies.Count();
                lbl_VacancyNum.Text = Vacancy_Count.ToString();

                int Blocked_Count = dc.Agents.Count(a => a.agent_status == '0') +
                                    dc.Applicants.Count(a => a.applicant_status == '0');
                lbl_BlockedNum.Text = Blocked_Count.ToString();

            }

            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void Button1_Click(object sender, EventArgs e)
        {
           
        }

        private void Btn_Forgot_Click(object sender, EventArgs e)
        {
            Register registerFrm = new Register();
            this.Hide(); // إخفاء الفورم الحالي

            registerFrm.FormClosed += (s, args) => this.Show(); // لما يقفل Register يرجع LoginForm
            registerFrm.Show();

        }
    }
}
