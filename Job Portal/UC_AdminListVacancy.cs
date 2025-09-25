using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using iTextFont = iTextSharp.text.Font;

namespace Job_Portal
{
    public partial class UC_AdminListVacancy : UserControl
    {
        public UC_AdminListVacancy()
        {
            InitializeComponent();
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            DBClassDataContext dc = new DBClassDataContext();

            var vacancyDetails = from vacancy in dc.GetTable<Vacancy>()
                                 join agent in dc.GetTable<Agent>() on vacancy.agent_Id equals agent.agent_Id
                                 join applied in dc.GetTable<AppliedVacancy>() on vacancy.vacancy_Id equals applied.vacancy_Id
                                 join applicant in dc.GetTable<Applicant>() on applied.applicant_Id equals applicant.applicant_Id
                                 select new
                                 {
                                     AgentName = agent.name,
                                     VacancyTitle = vacancy.job_title,
                                     ApplicantName = applicant.name
                                 };

            vacancy_dataGrid.DataSource = vacancyDetails.ToList();
            vacancy_dataGrid.Columns["AgentName"].HeaderText = "Agent Name";
            vacancy_dataGrid.Columns["VacancyTitle"].HeaderText = "Vacancy Title";
            vacancy_dataGrid.Columns["ApplicantName"].HeaderText = "Applicant Name";
        }

        private void Btn_CleanVacancy_Click(object sender, EventArgs e)
        {
            ClearTextBox();
        }

        private void ClearTextBox()
        {
            foreach (Control control in pnl_vacancy.Controls)
            {
                control.Text = "";
            }
        }

        private void DataGrid_vacancy_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            txb_Agent.Text = vacancy_dataGrid.CurrentRow.Cells[0].Value.ToString();
            txb_Vacancy.Text = vacancy_dataGrid.CurrentRow.Cells[1].Value.ToString();
            txb_Applicant.Text = vacancy_dataGrid.CurrentRow.Cells[2].Value.ToString();
        }

        // ✅ تصدير البيانات إلى Excel
        private void ExporttoExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (vacancy_dataGrid.Rows.Count == 0)
                {
                    MessageBox.Show("No data to export!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                SaveFileDialog saveFile = new SaveFileDialog
                {
                    Filter = "Excel Files|*.xlsx",
                    FileName = "Vacancies.xlsx"
                };

                if (saveFile.ShowDialog() == DialogResult.OK)
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var ws = workbook.Worksheets.Add("Vacancies");

                        // العناوين
                        for (int i = 0; i < vacancy_dataGrid.Columns.Count; i++)
                        {
                            ws.Cell(1, i + 1).Value = vacancy_dataGrid.Columns[i].HeaderText;
                        }

                        // البيانات
                        for (int i = 0; i < vacancy_dataGrid.Rows.Count; i++)
                        {
                            for (int j = 0; j < vacancy_dataGrid.Columns.Count; j++)
                            {
                                ws.Cell(i + 2, j + 1).Value = vacancy_dataGrid.Rows[i].Cells[j].Value?.ToString();
                            }
                        }

                        workbook.SaveAs(saveFile.FileName);
                    }

                    MessageBox.Show("Exported to Excel Successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting Excel: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ✅ استيراد البيانات من Excel
        private void ImportExcel_Click(object sender, EventArgs e)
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
                        var ws = workbook.Worksheet(1); // أول ورقة
                        DataTable dt = new DataTable();
                        bool firstRow = true;

                        foreach (var row in ws.RowsUsed())
                        {
                            if (firstRow)
                            {
                                foreach (var cell in row.Cells())
                                    dt.Columns.Add(cell.Value.ToString());
                                firstRow = false;
                            }
                            else
                            {
                                dt.Rows.Add(row.Cells().Select(c => c.Value.ToString()).ToArray());
                            }
                        }

                        vacancy_dataGrid.DataSource = dt;
                    }

                    MessageBox.Show("Imported from Excel Successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error importing Excel: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ✅ تصدير البيانات إلى PDF
        private void ExportAgentstoPDF_Click(object sender, EventArgs e)
        {
            try
            {
                if (vacancy_dataGrid.Rows.Count == 0)
                {
                    MessageBox.Show("No data to export!", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                SaveFileDialog saveFile = new SaveFileDialog
                {
                    Filter = "PDF Files|*.pdf",
                    FileName = "Vacancies.pdf"
                };

                if (saveFile.ShowDialog() == DialogResult.OK)
                {
                    Document doc = new Document(PageSize.A4, 10f, 10f, 10f, 10f);
                    PdfWriter.GetInstance(doc, new FileStream(saveFile.FileName, FileMode.Create));
                    doc.Open();

                    Paragraph title = new Paragraph("Vacancies Report",
                        new iTextFont(iTextFont.FontFamily.HELVETICA, 16, iTextFont.BOLD))
                    {
                        Alignment = Element.ALIGN_CENTER
                    };

                    doc.Add(title);
                    doc.Add(new Paragraph("\n"));

                    PdfPTable table = new PdfPTable(vacancy_dataGrid.Columns.Count)
                    {
                        WidthPercentage = 100
                    };

                    // العناوين
                    foreach (DataGridViewColumn column in vacancy_dataGrid.Columns)
                        table.AddCell(new Phrase(column.HeaderText));

                    // البيانات
                    foreach (DataGridViewRow row in vacancy_dataGrid.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            foreach (DataGridViewCell cell in row.Cells)
                                table.AddCell(cell.Value?.ToString() ?? "");
                        }
                    }

                    doc.Add(table);
                    doc.Close();

                    MessageBox.Show("Exported to PDF Successfully!", "Success",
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
