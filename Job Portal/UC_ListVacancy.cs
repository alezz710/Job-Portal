using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.IO;
using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextFont = iTextSharp.text.Font;


namespace Job_Portal
{
    public partial class UC_ListVacancy : UserControl
    {
        private int loggedInAgentId;

        public UC_ListVacancy(int agentId)
        {
            InitializeComponent();
            loggedInAgentId = agentId;
            RefreshGrid();
        }

        private void ClearTextBox()
        {
            foreach (Control control in pnl_data.Controls)
            {
                control.Text = "";
            }
        }

        private void RefreshGrid()
        {
            DBClassDataContext dc = new DBClassDataContext();
            var vacancyDetails = from x in dc.GetTable<Vacancy>()
                                 where x.agent_Id == loggedInAgentId
                                 select x;

            dataGrid_vacancy.DataSource = vacancyDetails;
            dataGrid_vacancy.Columns["vacancy_id"].HeaderText = "ID";
            dataGrid_vacancy.Columns["salary"].HeaderText = "Salary";
        }
    
    private void Vacancy_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Btn_CleanVacancy_Click(object sender, EventArgs e)
        {
            ClearTextBox();
        }

        private void Btn_DeleteVacancy_Click(object sender, EventArgs e)
        {
            DBClassDataContext dc = new DBClassDataContext();
            if(dataGrid_vacancy.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row from the DataGrid.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Ask for confirmation before deleting
            DialogResult result = MessageBox.Show("Are you sure you want to delete this vacancy?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                int vacancyId = int.Parse(txb_VacancyId.Text);
                Vacancy vacancy = dc.Vacancies.SingleOrDefault(x => x.vacancy_Id == vacancyId);

                if (vacancy != null)
                {
                    dc.Vacancies.DeleteOnSubmit(vacancy);
                    dc.SubmitChanges();
                    RefreshGrid();
                    ClearTextBox();
                    MessageBox.Show("Deleted Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Vacancy not found.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void vacancies(object sender, EventArgs e )
        {
            RefreshGrid();
        }
       

        private void DataGrid_vacancy_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            
            txb_VacancyId.Text = dataGrid_vacancy.CurrentRow.Cells[0].Value.ToString();
            txb_JobTitel.Text = dataGrid_vacancy.CurrentRow.Cells[1].Value.ToString();
            cmb_education.Text = dataGrid_vacancy.CurrentRow.Cells[2].Value.ToString();
            txb_requirement.Text = dataGrid_vacancy.CurrentRow.Cells[3].Value.ToString();
            txb_Description.Text = dataGrid_vacancy.CurrentRow.Cells[4].Value.ToString();
            num_experience.Value = Convert.ToDecimal(dataGrid_vacancy.CurrentRow.Cells[5].Value);
            date_LastApply.Value = Convert.ToDateTime(dataGrid_vacancy.CurrentRow.Cells[7].Value.ToString());
            cmb_JobPeriod.Text = dataGrid_vacancy.CurrentRow.Cells[8].Value.ToString();
            txb_Salary.Text = dataGrid_vacancy.CurrentRow.Cells[9].Value.ToString();
           


        }

        private void Btn_UpdateVacancy_Click(object sender, EventArgs e)
        {
            DBClassDataContext dc = new DBClassDataContext();
            if(dataGrid_vacancy.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row from the DataGrid.");
                return;
            }
            else
            {
                var rowData = dataGrid_vacancy.SelectedRows[0].Cells;

                var app = dc.Vacancies.Single(x => x.vacancy_Id == int.Parse(txb_VacancyId.Text));

                app.job_title = txb_JobTitel.Text;
                app.education = cmb_education.Text;
                app.requirements = txb_requirement.Text;
                app.description = txb_Description.Text;
                decimal numExperience = num_experience.Value;
                byte experienceByte = Convert.ToByte(numExperience);
                app.experience = experienceByte;
                app.lastdate_apply = date_LastApply.Value.Date;
                app.job_period = cmb_JobPeriod.Text;
                


                string salaryText = txb_Salary.Text.TrimStart('0');
                txb_Salary.Text = salaryText;
                app.salary = salaryText;

                dc.SubmitChanges();
                RefreshGrid();
                ClearTextBox();

                MessageBox.Show("Updated Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Txb_Salary_KeyPress(object sender, KeyPressEventArgs e)
        {
          
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
               
                e.Handled = true;
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    OpenFileDialog openFile = new OpenFileDialog();
                    openFile.Filter = "Excel Files|*.xlsx";
                    openFile.Title = "Select Excel File";

                    if (openFile.ShowDialog() == DialogResult.OK)
                    {
                        using (var workbook = new XLWorkbook(openFile.FileName))
                        {
                            var ws = workbook.Worksheet(1); // أول شيت
                            DataTable dt = new DataTable();
                            bool firstRow = true;

                            foreach (var row in ws.RowsUsed())
                            {
                                if (firstRow)
                                {
                                    // إضافة الأعمدة من أول صف
                                    foreach (var cell in row.Cells())
                                        dt.Columns.Add(cell.Value.ToString());
                                    firstRow = false;
                                }
                                else
                                {
                                    dt.Rows.Add(row.Cells().Select(c => c.Value.ToString()).ToArray());
                                }
                            }

                            // عرض البيانات في DataGrid
                            dataGrid_vacancy.DataSource = dt;

                            MessageBox.Show("Imported from Excel Successfully!",
                                            "Success",
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error importing Excel: " + ex.Message,
                                    "Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2HtmlLabel8_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel7_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel9_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel6_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel5_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel4_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel3_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel2_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void pnl_data_Paint(object sender, PaintEventArgs e)
        {

        }

        private void date_LastApply_ValueChanged(object sender, EventArgs e)
        {

        }

        private void num_experience_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cmb_education_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmb_JobPeriod_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txb_Description_TextChanged(object sender, EventArgs e)
        {

        }

        private void txb_JobTitel_TextChanged(object sender, EventArgs e)
        {

        }

        private void txb_Salary_TextChanged(object sender, EventArgs e)
        {

        }

        private void txb_requirement_TextChanged(object sender, EventArgs e)
        {

        }

        private void txb_VacancyId_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGrid_vacancy.Rows.Count == 0)
                {
                    MessageBox.Show("No data to export!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                SaveFileDialog saveFile = new SaveFileDialog();
                saveFile.Filter = "Excel Files|*.xlsx";
                saveFile.FileName = "Vacancies.xlsx";

                if (saveFile.ShowDialog() == DialogResult.OK)
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var ws = workbook.Worksheets.Add("Vacancies");

                        // العناوين
                        for (int i = 0; i < dataGrid_vacancy.Columns.Count; i++)
                        {
                            ws.Cell(1, i + 1).Value = dataGrid_vacancy.Columns[i].HeaderText;
                        }

                        // البيانات
                        for (int i = 0; i < dataGrid_vacancy.Rows.Count; i++)
                        {
                            for (int j = 0; j < dataGrid_vacancy.Columns.Count; j++)
                            {
                                ws.Cell(i + 2, j + 1).Value = dataGrid_vacancy.Rows[i].Cells[j].Value?.ToString();
                            }
                        }

                        workbook.SaveAs(saveFile.FileName);
                    }

                    MessageBox.Show("Exported to Excel Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting to Excel: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGrid_vacancy.Rows.Count == 0)
                {
                    MessageBox.Show("No data to export!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                SaveFileDialog saveFile = new SaveFileDialog();
                saveFile.Filter = "PDF Files|*.pdf";
                saveFile.FileName = "Vacancies.pdf";

                if (saveFile.ShowDialog() == DialogResult.OK)
                {
                    Document doc = new Document(PageSize.A4, 10f, 10f, 10f, 10f);
                    PdfWriter.GetInstance(doc, new FileStream(saveFile.FileName, FileMode.Create));
                    doc.Open();

                    // العنوان
                    Paragraph title = new Paragraph("Vacancies Report",
                        new iTextFont(iTextFont.FontFamily.HELVETICA, 16, iTextFont.BOLD));
                    title.Alignment = Element.ALIGN_CENTER;
                    doc.Add(title);
                    doc.Add(new Paragraph("\n"));

                    // الجدول
                    PdfPTable table = new PdfPTable(dataGrid_vacancy.Columns.Count);
                    table.WidthPercentage = 100;

                    // العناوين
                    foreach (DataGridViewColumn column in dataGrid_vacancy.Columns)
                    {
                        table.AddCell(new Phrase(column.HeaderText));
                    }

                    // البيانات
                    foreach (DataGridViewRow row in dataGrid_vacancy.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                table.AddCell(cell.Value?.ToString() ?? "");
                            }
                        }
                    }

                    doc.Add(table);
                    doc.Close();

                    MessageBox.Show("Exported to PDF Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting to PDF: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
