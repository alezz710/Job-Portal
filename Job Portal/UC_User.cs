using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using iTextFont = iTextSharp.text.Font;

namespace Job_Portal
{
    public partial class UC_User : UserControl
    {
        public UC_User()
        {
            InitializeComponent();
            RefreshGrid();

        }

        private void RefreshGrid()
        {
            DBClassDataContext dc = new DBClassDataContext();

            var agentDetails = from x in dc.GetTable<Agent>()
                               where x.agent_status == '1'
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
            agent_dataGrid.Columns["agent_id"].HeaderText = "ID";

            agent_dataGrid.Columns["PhoneNumber"].HeaderText = "Phone Number";
            agent_dataGrid.Columns["PhoneNumber"].HeaderCell.Style.WrapMode = DataGridViewTriState.False;


            var applicantDetails = from x in dc.GetTable<Applicant>()
                                   where x.applicant_status == '1'
                                   select new
                                   {
                                       x.applicant_Id,
                                       x.name,
                                       x.email,
                                       x.phoneNumber,
                                       dob = ConvertDateToNumbers(x.dob),
                                       x.gender,
                                       x.address
                                   };

            applicant_dataGrid.DataSource = applicantDetails;
            applicant_dataGrid.Columns["applicant_id"].HeaderText = "ID";
            //applicant_dataGrid.Columns["applicant_Id"].Width = 50;

            applicant_dataGrid.Columns["PhoneNumber"].HeaderText = "Phone Number";
            applicant_dataGrid.Columns["PhoneNumber"].HeaderCell.Style.WrapMode = DataGridViewTriState.False;
            //applicant_dataGrid.Columns["PhoneNumber"].Width = 122;
            applicant_dataGrid.Columns["dob"].HeaderText = "Age";

        }

        private int ConvertDateToNumbers(DateTime date)
        {
            // Calculate the difference between the current year and the year of the given date
            int difference = DateTime.Now.Year - date.Year;

            // Return the calculated difference
            return difference;
        }

        private void ClearTextBox()
        {
            foreach (Control control in pnl_Agent.Controls)
            {
                control.Text = "";
            }

            foreach (Control control in pnl_Applicants.Controls)
            {
                control.Text = "";
            }
        }


        private void Agent_dataGrid_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            txb_AgentId.Text = agent_dataGrid.CurrentRow.Cells[0].Value.ToString();
            txb_AgentName.Text = agent_dataGrid.CurrentRow.Cells[1].Value.ToString();
            txb_AgentEmail.Text = agent_dataGrid.CurrentRow.Cells[2].Value.ToString();
            txb_AgentWebsite.Text = agent_dataGrid.CurrentRow.Cells[3].Value.ToString();
            txb_AgentPhoneNumber.Text = agent_dataGrid.CurrentRow.Cells[4].Value.ToString();
            txb_AgentAddress.Text = agent_dataGrid.CurrentRow.Cells[5].Value.ToString();
        }

        private void Btn_CleanAgent_Click(object sender, EventArgs e)
        {
            ClearTextBox();
        }

        private void Btn_DeleteAgent_Click(object sender, EventArgs e)
        {
            DBClassDataContext dc = new DBClassDataContext();

            if (agent_dataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row from the DataGrid.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Ask for confirmation before deleting
            DialogResult result = MessageBox.Show("Are you sure you want to delete this agent?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                int agentId = int.Parse(txb_AgentId.Text);
                Agent agent = dc.Agents.SingleOrDefault(x => x.agent_Id == agentId);

                if (agent != null)
                {
                    dc.Agents.DeleteOnSubmit(agent);
                    dc.SubmitChanges();
                    RefreshGrid();
                    ClearTextBox();
                    MessageBox.Show("Deleted Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Agent not found.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }



        private void Btn_Clean_Click(object sender, EventArgs e)
        {
            ClearTextBox();
        }



        private void Btn_DeleteApp_Click(object sender, EventArgs e)
        {
            DBClassDataContext dc = new DBClassDataContext();

            if (applicant_dataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row from the DataGrid.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Ask for confirmation before deleting
            DialogResult result = MessageBox.Show("Are you sure you want to delete this applicant?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                int applicantId = int.Parse(txb_applicantsId.Text);
                Applicant app = dc.Applicants.SingleOrDefault(x => x.applicant_Id == applicantId);

                if (app != null)
                {
                    // Delete the applicant from the database
                    dc.Applicants.DeleteOnSubmit(app);
                    dc.SubmitChanges();
                    RefreshGrid();
                    ClearTextBox();
                    MessageBox.Show("Deleted Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Applicant not found.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Btn_BlockApp_Click(object sender, EventArgs e)
        {
            DBClassDataContext dc = new DBClassDataContext();

            if (applicant_dataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row from the DataGrid.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Ask for confirmation before blocking
            DialogResult result = MessageBox.Show("Are you sure you want to block this applicant?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                var rowData = applicant_dataGrid.SelectedRows[0].Cells;
                int applicantId = int.Parse(txb_applicantsId.Text);

                var app = dc.Applicants.SingleOrDefault(x => x.applicant_Id == applicantId);

                if (app != null)
                {
                    app.applicant_status = '0';
                    dc.SubmitChanges();
                    RefreshGrid();
                    ClearTextBox();
                    MessageBox.Show("Blocked Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Applicant not found.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Btn_BlockAgent_Click(object sender, EventArgs e)
        {
            DBClassDataContext dc = new DBClassDataContext();

            if (agent_dataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row from the DataGrid.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Ask for confirmation before blocking
            DialogResult result = MessageBox.Show("Are you sure you want to block this agent?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                var rowData = agent_dataGrid.SelectedRows[0].Cells;
                int agentId = Convert.ToInt32(rowData["agent_Id"].Value);

                var agent = dc.Agents.SingleOrDefault(x => x.agent_Id == agentId);

                if (agent != null)
                {
                    agent.agent_status = '0';
                    dc.SubmitChanges();
                    RefreshGrid();
                    ClearTextBox();
                    MessageBox.Show("Blocked Successfully", "Update Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Failed to block agent. Agent not found.", "Update Result", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void Applicant_dataGrid_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            txb_applicantsId.Text = applicant_dataGrid.CurrentRow.Cells[0].Value.ToString();
            txb_applicantsName.Text = applicant_dataGrid.CurrentRow.Cells[1].Value.ToString();
            txb_applicantsEmail.Text = applicant_dataGrid.CurrentRow.Cells[2].Value.ToString();
            txb_applicantsPhoneNumber.Text = applicant_dataGrid.CurrentRow.Cells[3].Value.ToString();
            cmb_applicantsGender.Text = applicant_dataGrid.CurrentRow.Cells[5].Value.ToString();
            txb_applicantsAddress.Text = applicant_dataGrid.CurrentRow.Cells[6].Value.ToString();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {

            try
            {
                SaveFileDialog saveFile = new SaveFileDialog
                {
                    Filter = "Excel Files|*.xlsx",
                    Title = "Save Excel File",
                    FileName = "UsersExport.xlsx"
                };

                if (saveFile.ShowDialog() == DialogResult.OK)
                {
                    using (var workbook = new XLWorkbook())
                    {
                        // Agents
                        var wsAgents = workbook.Worksheets.Add("Agents");
                        for (int i = 0; i < agent_dataGrid.Columns.Count; i++)
                            wsAgents.Cell(1, i + 1).Value = agent_dataGrid.Columns[i].HeaderText;

                        for (int i = 0; i < agent_dataGrid.Rows.Count; i++)
                        {
                            for (int j = 0; j < agent_dataGrid.Columns.Count; j++)
                                wsAgents.Cell(i + 2, j + 1).Value = agent_dataGrid.Rows[i].Cells[j].Value?.ToString();
                        }
                        wsAgents.Columns().AdjustToContents();

                        // Applicants
                        var wsApplicants = workbook.Worksheets.Add("Applicants");
                        for (int i = 0; i < applicant_dataGrid.Columns.Count; i++)
                            wsApplicants.Cell(1, i + 1).Value = applicant_dataGrid.Columns[i].HeaderText;

                        for (int i = 0; i < applicant_dataGrid.Rows.Count; i++)
                        {
                            for (int j = 0; j < applicant_dataGrid.Columns.Count; j++)
                                wsApplicants.Cell(i + 2, j + 1).Value = applicant_dataGrid.Rows[i].Cells[j].Value?.ToString();
                        }
                        wsApplicants.Columns().AdjustToContents();

                        workbook.SaveAs(saveFile.FileName);
                    }

                    MessageBox.Show("Exported to Excel Successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting to Excel: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        

        private void UsersTabControl_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void agent_dataGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void pnl_Agent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txb_AgentWebsite_TextChanged(object sender, EventArgs e)
        {

        }

        private void txb_AgentPhoneNumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void txb_AgentAddress_TextChanged(object sender, EventArgs e)
        {

        }

        private void txb_AgentEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void txb_AgentName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txb_AgentId_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void applicant_dataGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnl_Applicants_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cmb_applicantsGender_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txb_applicantsPhoneNumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void txb_applicantsAddress_TextChanged(object sender, EventArgs e)
        {

        }

        private void txb_applicantsEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void txb_applicantsName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txb_applicantsId_TextChanged(object sender, EventArgs e)
        {

        }

        private void pnl_Applicant_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cmb_applicantGender_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txb_applicantPhoneNumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void txb_applicantAddress_TextChanged(object sender, EventArgs e)
        {

        }

        private void txb_applicantEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void txb_applicantName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txb_applicantId_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFile = new OpenFileDialog
                {
                    Filter = "Excel Files|*.xlsx",
                    Title = "Select Excel File"
                };

                if (openFile.ShowDialog() == DialogResult.OK)
                {
                    using (var workbook = new XLWorkbook(openFile.FileName))
                    {
                        // Agents
                        if (!workbook.Worksheets.Any(w => w.Name == "Agents"))
                        {
                            MessageBox.Show("Excel file does not contain a sheet named 'Agents'.",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        var wsAgents = workbook.Worksheet("Agents");
                        DataTable dtAgents = new DataTable();
                        bool firstRow = true;
                        foreach (var row in wsAgents.RowsUsed())
                        {
                            if (firstRow)
                            {
                                foreach (var cell in row.Cells())
                                    dtAgents.Columns.Add(cell.Value.ToString());
                                firstRow = false;
                            }
                            else
                                dtAgents.Rows.Add(row.Cells().Select(c => c.Value.ToString()).ToArray());
                        }
                        agent_dataGrid.DataSource = dtAgents;

                        // Applicants
                        if (workbook.Worksheets.Any(w => w.Name == "Applicants"))
                        {
                            var wsApplicants = workbook.Worksheet("Applicants");
                            DataTable dtApplicants = new DataTable();
                            firstRow = true;
                            foreach (var row in wsApplicants.RowsUsed())
                            {
                                if (firstRow)
                                {
                                    foreach (var cell in row.Cells())
                                        dtApplicants.Columns.Add(cell.Value.ToString());
                                    firstRow = false;
                                }
                                else
                                    dtApplicants.Rows.Add(row.Cells().Select(c => c.Value.ToString()).ToArray());
                            }
                            applicant_dataGrid.DataSource = dtApplicants;
                        }
                    }

                    MessageBox.Show("Imported from Excel Successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error importing from Excel: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {


            try
            {
                if (applicant_dataGrid.Rows.Count == 0)
                {
                    MessageBox.Show("No data to export!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                SaveFileDialog saveFile = new SaveFileDialog();
                saveFile.Filter = "PDF Files|*.pdf";
                saveFile.FileName = "Applicants.pdf";

                if (saveFile.ShowDialog() == DialogResult.OK)
                {
                    Document doc = new Document(PageSize.A4, 10f, 10f, 10f, 10f);
                    PdfWriter.GetInstance(doc, new FileStream(saveFile.FileName, FileMode.Create));
                    doc.Open();

                    // عنوان
                    Paragraph title = new Paragraph("Applicants Data",
                        new iTextFont(iTextFont.FontFamily.HELVETICA, 16, iTextFont.BOLD));
                    title.Alignment = Element.ALIGN_CENTER;
                    doc.Add(title);
                    doc.Add(new Paragraph("\n"));

                    // جدول
                    PdfPTable table = new PdfPTable(applicant_dataGrid.Columns.Count);
                    table.WidthPercentage = 100;

                    // العناوين
                    foreach (DataGridViewColumn column in applicant_dataGrid.Columns)
                        table.AddCell(new Phrase(column.HeaderText));

                    // البيانات
                    foreach (DataGridViewRow row in applicant_dataGrid.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            foreach (DataGridViewCell cell in row.Cells)
                                table.AddCell(cell.Value?.ToString() ?? "");
                        }
                    }

                    doc.Add(table);
                    doc.Close();

                    MessageBox.Show("PDF Exported Successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting PDF: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
        try
    {
        if (agent_dataGrid.Rows.Count == 0)
        {
            MessageBox.Show("No data to export!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        SaveFileDialog saveFile = new SaveFileDialog();
        saveFile.Filter = "PDF Files|*.pdf";
        saveFile.FileName = "Agents.pdf";

        if (saveFile.ShowDialog() == DialogResult.OK)
        {
            Document doc = new Document(PageSize.A4, 10f, 10f, 10f, 10f);
            PdfWriter.GetInstance(doc, new FileStream(saveFile.FileName, FileMode.Create));
            doc.Open();

            // العنوان
            Paragraph title = new Paragraph("Agents Data",
                new iTextFont(iTextFont.FontFamily.HELVETICA, 16, iTextFont.BOLD));
            title.Alignment = Element.ALIGN_CENTER;
            doc.Add(title);
            doc.Add(new Paragraph("\n"));

            // الجدول
            PdfPTable table = new PdfPTable(agent_dataGrid.Columns.Count);
            table.WidthPercentage = 100;

            // العناوين
            foreach (DataGridViewColumn column in agent_dataGrid.Columns)
                table.AddCell(new Phrase(column.HeaderText));

            // البيانات
            foreach (DataGridViewRow row in agent_dataGrid.Rows)
            {
                if (!row.IsNewRow)
                {
                    foreach (DataGridViewCell cell in row.Cells)
                        table.AddCell(cell.Value?.ToString() ?? "");
                }
            }

            doc.Add(table);
            doc.Close();

            MessageBox.Show("PDF Exported Successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show("Error exporting PDF: " + ex.Message, "Error",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
        }
    }
}


