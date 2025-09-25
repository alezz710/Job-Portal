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
    public partial class UC_BlockUsers : UserControl
    {
        public UC_BlockUsers()
        {
            InitializeComponent();
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            DBClassDataContext dc = new DBClassDataContext();



            var agentDetails = from x in dc.GetTable<Agent>()
                               where x.agent_status == '0'
                               select new
                               {
                                   x.agent_Id,
                                   x.name,
                                   x.email,
                                   x.phoneNumber,
                                   x.address,
                                   x.website
                               };

            agent_dataGrid.DataSource = agentDetails;
            agent_dataGrid.Columns["agent_Id"].HeaderText = "ID";
            agent_dataGrid.Columns["agent_Id"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            agent_dataGrid.Columns["PhoneNumber"].HeaderText = "Phone Number";
            agent_dataGrid.Columns["PhoneNumber"].HeaderCell.Style.WrapMode = DataGridViewTriState.False;
            agent_dataGrid.Columns["PhoneNumber"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            agent_dataGrid.Columns["email"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            agent_dataGrid.Columns["address"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            agent_dataGrid.Columns["website"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;


            var applicantDetails = from x in dc.GetTable<Applicant>()
                                   where x.applicant_status == '0'
                                   select new
                                   {
                                       x.applicant_Id,
                                       x.name,
                                       x.email,
                                       x.phoneNumber,
                                       dob = ConvertDateToNumbers(x.dob),
                                       x.address,
                                       x.gender
                                   };

            applicant_dataGrid.DataSource = applicantDetails;
            applicant_dataGrid.Columns["applicant_Id"].HeaderText = "ID";
            applicant_dataGrid.Columns["applicant_Id"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            applicant_dataGrid.Columns["phoneNumber"].HeaderText = "Phone Number";
            applicant_dataGrid.Columns["phoneNumber"].HeaderCell.Style.WrapMode = DataGridViewTriState.False;
            applicant_dataGrid.Columns["phoneNumber"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            applicant_dataGrid.Columns["name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            applicant_dataGrid.Columns["email"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            applicant_dataGrid.Columns["dob"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            applicant_dataGrid.Columns["address"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            applicant_dataGrid.Columns["gender"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            applicant_dataGrid.Columns["dob"].HeaderText = "Age";
        }

        private int ConvertDateToNumbers(DateTime date)
        {
            // Calculate the difference between the current year and the year of the given date
            int difference = DateTime.Now.Year - date.Year;

            // Return the calculated difference
            return difference;
        }

        private void Btn_UnblockAgent_Click(object sender, EventArgs e)
        {
            DBClassDataContext dc = new DBClassDataContext();

            if (agent_dataGrid.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = agent_dataGrid.SelectedRows[0];
                int agentId = Convert.ToInt32(selectedRow.Cells["agent_Id"].Value);

                var agent = dc.Agents.SingleOrDefault(x => x.agent_Id == agentId);

                if (agent != null)
                {
                    // Ask for confirmation before unblocking
                    DialogResult result = MessageBox.Show("Are you sure you want to unblock this agent?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        agent.agent_status = '1';
                        dc.SubmitChanges();
                        MessageBox.Show("Agent unblocked successfully.", "Update Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Failed to unblock agent. Agent not found.", "Update Result", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a row.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            RefreshGrid();
        }

        private void Btn_UnblockApplicant_Click(object sender, EventArgs e)
        {
            DBClassDataContext dc = new DBClassDataContext();

            if (applicant_dataGrid.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = applicant_dataGrid.SelectedRows[0];
                int applicantId = Convert.ToInt32(selectedRow.Cells["applicant_Id"].Value);

                var app = dc.Applicants.SingleOrDefault(x => x.applicant_Id == applicantId);

                if (app != null)
                {
                    // Ask for confirmation before unblocking
                    DialogResult result = MessageBox.Show("Are you sure you want to unblock this applicant?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        app.applicant_status = '1';
                        dc.SubmitChanges();
                        MessageBox.Show("Applicant unblocked successfully.", "Update Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Failed to unblock applicant. Applicant not found.", "Update Result", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a row.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            RefreshGrid();
        }
    }
}

