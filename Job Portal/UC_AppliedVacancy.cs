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
using System.Diagnostics;

namespace Job_Portal
{
    public partial class UC_AppliedVacancy : UserControl
    {
        private int loggedInAgentId;

        public UC_AppliedVacancy(int agentId)
        {
            InitializeComponent();
            loggedInAgentId = agentId;
            DisplayAppliedVacancies();
        }

private void DisplayAppliedVacancies()
{
    try
    {
        DBClassDataContext dc = new DBClassDataContext();

        var appliedVacancies = dc.GetTable<AppliedVacancy>()
            .Join(dc.GetTable<Agent>(), appVac => appVac.agent_Id, agent => agent.agent_Id, (appVac, agent) => new { appVac, agent })
            .Join(dc.GetTable<Applicant>(), temp => temp.appVac.applicant_Id, applicant => applicant.applicant_Id, (temp, applicant) => new { temp, applicant })
            .Join(dc.GetTable<Vacancy>(), temp2 => temp2.temp.appVac.vacancy_Id, vacancy => vacancy.vacancy_Id, (temp2, vacancy) => new { temp2, vacancy })
            .Where(data => data.temp2.temp.agent.agent_Id == loggedInAgentId)
            .Select(data => new
            {
                VacancyName = data.vacancy.job_title,
                ApplicantName = data.temp2.applicant.name,
                ApplicantAge = ConvertDateToNumbers(data.temp2.applicant.dob),
                ApplicantLocation = data.temp2.applicant.address,
                AppliedDate = data.temp2.temp.appVac.applied_date,
                CV = data.temp2.applicant.cv
            });

        dataGrid_appliedVacancy.AutoGenerateColumns = false;
        dataGrid_appliedVacancy.Columns.Clear();

        var columns = new[]
        {
            new { DataPropertyName = "VacancyName", HeaderText = "Vacancy Name" },
            new { DataPropertyName = "ApplicantName", HeaderText = "Applicant Name" },
            new { DataPropertyName = "ApplicantAge", HeaderText = "Age" } ,
            new { DataPropertyName = "ApplicantLocation", HeaderText = "Location" } ,
            new { DataPropertyName = "AppliedDate", HeaderText = "Applied Date" },
            new { DataPropertyName = "CV", HeaderText = "CV" },
           
        };

        foreach (var column in columns)
        {
            DataGridViewTextBoxColumn dgvColumn = new DataGridViewTextBoxColumn();
            dgvColumn.DataPropertyName = column.DataPropertyName;
            dgvColumn.HeaderText = column.HeaderText;
            dataGrid_appliedVacancy.Columns.Add(dgvColumn);
        }

        dataGrid_appliedVacancy.DataSource = appliedVacancies.ToList();
    }
    catch (Exception ex)
    {
        MessageBox.Show("An error occurred while retrieving data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
        private int ConvertDateToNumbers(DateTime date)
        {
            // Calculate the difference between the current year and the year of the given date
            int difference = DateTime.Now.Year - date.Year;

            // Return the calculated difference
            return difference;
        }



        private DataGridViewCell selectedCell; // Class-level variable to store the selected cell

        private void DataGrid_appliedVacancy_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                selectedCell = dataGrid_appliedVacancy.Rows[e.RowIndex].Cells[e.ColumnIndex];
            }
        }

        private void DownloadButton_Click(object sender, EventArgs e)
        {
            if (selectedCell == null)
            {
                MessageBox.Show("Please select a cell before downloading.", "Cell Not Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string fileName = selectedCell.Value.ToString();

            string sourceFilePath = Path.Combine(@"C:\Users\mohammed\Documents\Vob PortalJob Portal\Images Agents", fileName);
            string destinationDirectory = @"C:\Users\mohammed\Documents\Vob PortalJob Portal\Images Agents";
            string destinationPath = Path.Combine(destinationDirectory, Path.GetFileName(sourceFilePath));

            try
            {
                if (File.Exists(sourceFilePath))
                {
                    if (File.Exists(destinationPath))
                    {
                        MessageBox.Show("The file already exists at the destination path.", "File Exists", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return; // Exit the method if the file already exists
                    }

                    // Check if the destination directory exists, and create it if necessary
                    if (!Directory.Exists(destinationDirectory))
                    {
                        Directory.CreateDirectory(destinationDirectory);
                    }

                    // Copy the file to the destination path
                    File.Copy(sourceFilePath, destinationPath, true);

                    MessageBox.Show("CV file downloaded successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Open the file with the associated application
                    Process.Start(destinationPath);
                }
                else
                {
                    MessageBox.Show("The specified file does not exist.", "File Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error downloading PDF file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}