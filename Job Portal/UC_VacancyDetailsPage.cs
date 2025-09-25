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
    public partial class UC_VacancyDetailsPage : UserControl
    {
        private int loggedInApplicantId;
        public UC_VacancyDetailsPage(int applicantId)
        {
            InitializeComponent();

            loggedInApplicantId = applicantId;
            CheckIfApplicantApplied();
        }

        private void Btn_applyVacancy_Click(object sender, EventArgs e)
        {
            if (loggedInApplicantId == 0)
            {
                MessageBox.Show("Please login or register to apply.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Check if the applicant has already applied
            using (var dc = new DBClassDataContext())
            {
                bool applicantApplied = dc.AppliedVacancies.Any(av => av.applicant_Id == loggedInApplicantId && av.vacancy_Id == int.Parse(VacancyID));
                if (applicantApplied)
                {
                    MessageBox.Show("You have already applied to this vacancy.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Insert the application into the database
                var appliedVacancy = new AppliedVacancy
                {
                    agent_Id = GetAgentIdFromDatabase(), // Replace with the actual agent ID
                    applicant_Id = loggedInApplicantId,
                    applied_date = DateTime.Now.Date,
                    vacancy_Id = int.Parse(VacancyID)
                };

                dc.AppliedVacancies.InsertOnSubmit(appliedVacancy);
                dc.SubmitChanges();

                // Disable the apply button
                btn_applyVacancy.Enabled = false;
                MessageBox.Show("Vacancy applied successfully .", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void CheckIfApplicantApplied()
        {
            using (var dc = new DBClassDataContext())
            {
                if (loggedInApplicantId != 0 && !string.IsNullOrEmpty(VacancyID))
                {
                    bool applicantApplied = dc.AppliedVacancies.Any(av => av.applicant_Id == loggedInApplicantId && av.vacancy_Id == int.Parse(VacancyID));
                    btn_applyVacancy.Enabled = !applicantApplied;
                }
                else
                {
                    btn_applyVacancy.Enabled = true;
                }
            }
        }

        private int GetAgentIdFromDatabase()
        {
            // Implement the logic to retrieve the agent ID from the database
            // Example code:
            using (var dc = new DBClassDataContext())
            {
                var agent = dc.Agents.FirstOrDefault(a => a.agent_Id== int.Parse(AgentID));
                if (agent != null)
                {
                    return agent.agent_Id; // Replace 'Id' with the actual property name for the agent ID in your database
                }
            }

            // Return a default value or throw an exception if the agent is not found
            throw new Exception("Agent not found in the database.");
        }



        public string ApplicantID { get; set; }
        public string AgentID { get; set; }
        public string VacancyID { get; set; }
        public string VacancyName { get; set; }
        public string VacancyDescription { get; set; }
        public string VacancyRequirement { get; set; }
        public string VacancyEducation { get; set; }
        public string VacancyExperience { get; set; }
        public string VacancyPublished { get; set; }
        public string AgentName { get; set; }
        public string AgentLocation { get; set; }
        public string AgentPhoneNumber { get; set; }
        public string AgentWebsite { get; set; }
        public string VacancyNature { get; set; }
        public string VacancySalary { get; set; }
        public string VacancyLastDate { get; set; }


        private void RetrieveDetails()
        {
            lbl_vacancyName.Text = VacancyName;
            lbl_detailPostedDate.Text = VacancyPublished;
            lbl_detailAgentName.Text = AgentName;
            lbl_detailAgentLocation.Text = AgentLocation;
            lbl_detailPhoneNumber.Text = AgentPhoneNumber;
            lbl_detailVacancySalary.Text = VacancySalary + "  $";

            lbl_vacancyDescription.Text = VacancyDescription;
            lbl_vacancyRequirement.Text = VacancyRequirement;
            lbl_vacancyEducation.Text = VacancyEducation;
            lbl_experienceYear.Text = VacancyExperience;

            lbl_detailAgentWebsite.Text = AgentWebsite;
            lbl_detailVacancyNature.Text = VacancyNature;
            lbl_detailLastDate.Text = VacancyLastDate;
        }

        private void UC_VacancyDetailsPage_Load(object sender, EventArgs e)
        {
            RetrieveDetails();
        }


        private void Btn_back_Click(object sender, EventArgs e)
        {
            MasterForm mf = new MasterForm(loggedInApplicantId);
            mf.Show();
            this.Hide();

        }
    }
}
