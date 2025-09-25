using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Job_Portal
{

    



    public partial class UC_NewVacancy : UserControl
    {

        private int loggedInAgentId;
        public UC_NewVacancy(int id)
        {
            InitializeComponent();

            loggedInAgentId = id;
            publishDate.Text = DateTime.Now.ToShortDateString();
        }



        private void ClearControls()
        {
            num_experience.Value = num_experience.Minimum;
            label1.Text = "Experience";
            label2.Text = "Last date to apply";
            date_LastApply.Value = DateTime.Now.Date;

            foreach (ComboBox comboBox in guna2Panel1.Controls.OfType<ComboBox>())
            {
                comboBox.SelectedIndex = 0;
            }

            foreach (Guna.UI2.WinForms.Guna2TextBox textBox in guna2Panel1.Controls.OfType<Guna.UI2.WinForms.Guna2TextBox>())
            {
                textBox.Text = "";
            }
        }



        private void But_Clear_Click(object sender, EventArgs e)
        {
            ClearControls();
        }

        private void But_Add_Click(object sender, EventArgs e)
        {
            List<string> errorMessages = new List<string>();

            // Validate Job Title
            string jobTitleValidationResult = ValidateJobTitle();
            if (!string.IsNullOrEmpty(jobTitleValidationResult))
            {
                errorProvider1.SetError(txb_JobTitel, jobTitleValidationResult);
                errorMessages.Add(jobTitleValidationResult);
            }
            else
            {
                errorProvider1.SetError(txb_JobTitel, ""); // Clear error if validation passes
            }

            // Validate Description
            string descriptionValidationResult = ValidateDescription();
            if (!string.IsNullOrEmpty(descriptionValidationResult))
            {
                errorProvider1.SetError(txb_Description, descriptionValidationResult);
                errorMessages.Add(descriptionValidationResult);
            }
            else
            {
                errorProvider1.SetError(txb_Description, ""); // Clear error if validation passes
            }

            // Validate Requirement
            string requirementValidationResult = ValidateRequirement();
            if (!string.IsNullOrEmpty(requirementValidationResult))
            {
                errorProvider1.SetError(txb_requirement, requirementValidationResult);
                errorMessages.Add(requirementValidationResult);
            }
            else
            {
                errorProvider1.SetError(txb_requirement, ""); // Clear error if validation passes
            }

            // Validate Last Apply Date
            string lastApplyDateValidationResult = ValidateLastApplyDate();
            if (!string.IsNullOrEmpty(lastApplyDateValidationResult))
            {
                errorProvider1.SetError(date_LastApply, lastApplyDateValidationResult);
                errorMessages.Add(lastApplyDateValidationResult);
            }
            else
            {
                errorProvider1.SetError(date_LastApply, ""); // Clear error if validation passes
            }

            // Validate Salary
            string salaryValidationResult = ValidateSalary();
            if (!string.IsNullOrEmpty(salaryValidationResult))
            {
                errorProvider1.SetError(txb_Salary, salaryValidationResult);
                errorMessages.Add(salaryValidationResult);
            }
            else
            {
                errorProvider1.SetError(txb_Salary, ""); // Clear error if validation passes
            }

            if (errorMessages.Count > 0)
            {
                // Display error messages if any validation errors occurred
                string errorMessage = string.Join("\n", errorMessages);
                MessageBox.Show(errorMessage, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // All validations passed, proceed with record insertion

            DBClassDataContext dc = new DBClassDataContext();
            Vacancy vac = new Vacancy();

            int? maxVacancyId = dc.Vacancies.Max(a => (int?)a.vacancy_Id);

            if (maxVacancyId == null)
            {
                vac.vacancy_Id = 1; // Set the vacancy ID to 1 for the first record
            }
            else
            {
                vac.vacancy_Id = maxVacancyId.Value + 1; // Set the vacancy ID to the next available ID
            }

            vac.job_title = txb_JobTitel.Text;

            if (cmb_education.SelectedIndex == 1)
            {
                vac.education = "Bachelor's Degree";
            }
            else if (cmb_education.SelectedIndex == 2)
            {
                vac.education = "Master's Degree";
            }
            else
            {
                MessageBox.Show("Select Education level.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Exit the method to prevent further execution
            }


            vac.description = txb_Description.Text;
            vac.requirements = txb_requirement.Text;
            decimal numExperience = num_experience.Value;
            byte experienceByte = Convert.ToByte(numExperience);
            vac.experience = experienceByte;
            vac.lastdate_apply = date_LastApply.Value.Date;

            vac.job_period = cmb_JobPeriod.Text;

            if (cmb_JobPeriod.SelectedIndex == 1)
            {
                vac.job_period = "Full Time";
            }
            else if (cmb_JobPeriod.SelectedIndex == 2)
            {
                vac.job_period = "Part Time";
            }
            else
            {
                MessageBox.Show("Select Employment Status.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Exit the method to prevent further execution
            }

            string salaryText = txb_Salary.Text.TrimStart('0');
            txb_Salary.Text = salaryText;
            vac.salary = salaryText;
            vac.publish_date = DateTime.Now.Date;
            vac.agent_Id = loggedInAgentId;
            

            dc.Vacancies.InsertOnSubmit(vac);
            dc.SubmitChanges();

           

            MessageBox.Show("Added Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearControls();
        }
        private void UC_NewVacancy_Load(object sender, EventArgs e)
        {
            date_LastApply.Value = DateTime.Now.Date;
        }


        private void VacancyValidateTextBox(Control control)
        {
            string errorMessage = "";

            if (control == txb_JobTitel)
            {
                errorMessage = ValidateJobTitle();
            }
            else if (control == txb_Description)
            {
                errorMessage = ValidateDescription();
            }
            else if (control == txb_requirement)
            {
                errorMessage = ValidateRequirement();
            }
            else if (control == date_LastApply)
            {
                errorMessage = ValidateLastApplyDate();
            }
            else if (control == txb_Salary)
            {
                errorMessage = ValidateSalary();
            }

            // Set the border color based on the validation result
            if (string.IsNullOrEmpty(errorMessage))
            {
                if (control is Guna2TextBox textBox)
                {
                    textBox.FocusedState.BorderColor = Color.FromArgb(94, 148, 255); // Set the border color to the correct color
                }
                else if (control is Guna2ComboBox comboBox)
                {
                    comboBox.FocusedState.BorderColor = Color.FromArgb(94, 148, 255); // Set the border color to the correct color
                }
            }
            else
            {
                if (control is Guna2TextBox textBox)
                {
                    textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                }
                else if (control is Guna2ComboBox comboBox)
                {
                    comboBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                }
            }
        }

        private void ClearError(Guna2TextBox textBox)
        {
            textBox.FocusedState.BorderColor = Color.FromArgb(213, 218, 223); // Set the default border color
        }

        private string ValidateJobTitle()
        {
            Guna2TextBox textBox = txb_JobTitel;
            string jobTitle = textBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(jobTitle))
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "Job title is required.";
            }
            else if (jobTitle.Length < 2)
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "Job title must have at least 2 characters.";
            }
            else if (jobTitle.Any(char.IsDigit))
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "Job title must not contain numbers.";
            }

            ClearError(textBox); // Clear the error and set the default border color
            return ""; // Empty string represents no error
        }



        private string ValidateDescription()
        {
            Guna2TextBox textBox = txb_Description;
            string description = textBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(description))
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "Description is required.";
            }
            else if (char.IsDigit(description[0]))
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "Description cannot start with a number.";
            }

            ClearError(textBox); // Clear the error and set the default border color
            return ""; // Empty string represents no error
        }

        private string ValidateRequirement()
        {
            Guna2TextBox textBox = txb_requirement;
            string requirement = textBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(requirement))
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "Requirement is required.";
            }
            else if (char.IsDigit(requirement[0]))
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "Requirement cannot start with a number.";
            }

            ClearError(textBox); 
            return "";
        }


        private string ValidateLastApplyDate()
        {
            Guna2DateTimePicker dateTimePicker = date_LastApply;
            DateTime selectedDate = dateTimePicker.Value.Date;
            DateTime currentDate = DateTime.Today;

            if (selectedDate < currentDate)
            {
                
                return "Last applied date cannot be before today.";
            }

            return "";
        }

        private string ValidateSalary()
        {
            Guna2TextBox textBox = txb_Salary;
            string salaryText = textBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(salaryText))
            {
                textBox.FocusedState.BorderColor = Color.Red; 
                return "Salary is required.";
            }

            if (!decimal.TryParse(salaryText, out decimal salary))
            {
                textBox.FocusedState.BorderColor = Color.Red; 
                return "Invalid salary format. Please enter a numeric value.";
            }

            // Define your desired salary range here
            decimal minimumSalary = 0;
            decimal maximumSalary = 1000000;

            if (salary < minimumSalary || salary > maximumSalary)
            {
                textBox.FocusedState.BorderColor = Color.Red; 
                return $"Salary must be between {minimumSalary} and {maximumSalary}.";
            }

            ClearError(textBox);
            return "";
        }

        private void Txb_JobTitel_TextChanged(object sender, EventArgs e)
        {
            Guna2TextBox textBox = (Guna2TextBox)sender;

            VacancyValidateTextBox(textBox);
        }

        private void Txb_Salary_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
              
                e.Handled = true;
            }
        }
    }
}
