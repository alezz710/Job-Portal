using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.IO;  // مهم لإدارة الملفات
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Job_Portal
{
    public partial class UC_FindJobPage : UserControl
    {
        private int LoggedInApplicantId;

        public UC_FindJobPage(int ApplicantId)
        {
            InitializeComponent();
            LoggedInApplicantId = ApplicantId;
        }

        private void GenerateDynamicUserControl()
        {
            flowLayoutPanel1.Controls.Clear();

            using (var dc = new DBClassDataContext())
            {
                var vacancies = dc.Vacancies
                    .Join(dc.Agents, v => v.agent_Id, a => a.agent_Id, (v, a) => new
                    {
                        AgentImagePath = a.pic,
                        a.agent_Id,
                        a.name,
                        a.address,
                        a.phoneNumber,
                        a.website,
                        v.vacancy_Id,
                        v.job_title,
                        v.salary,
                        v.publish_date,
                        v.lastdate_apply,
                        v.description,
                        v.requirements,
                        v.education,
                        v.experience,
                        v.job_period
                    })
                    .ToList();

                foreach (var vacancy in vacancies)
                {
                    uc_Vacancies vacanciesControl = new uc_Vacancies(LoggedInApplicantId);
                    vacanciesControl.ApplicantID = LoggedInApplicantId;

                    // 🔹 إعداد مجلد الصور (داخل المشروع)
                    string imageFolder = Path.Combine(Application.StartupPath, "Images");

                    // 🔹 إذا كان قاعدة البيانات تحفظ الاسم فقط
                    string imagePath = Path.Combine(imageFolder, vacancy.AgentImagePath ?? "");

                    // 🔹 التحقق من وجود الصورة
                    if (!string.IsNullOrEmpty(vacancy.AgentImagePath) && File.Exists(imagePath))
                    {
                        vacanciesControl.AgentImage = Image.FromFile(imagePath);
                    }
                    else
                    {
                        // 🔹 صورة افتراضية
                        string defaultImage = Path.Combine(imageFolder, "default.jpg");
                        if (File.Exists(defaultImage))
                        {
                            vacanciesControl.AgentImage = Image.FromFile(defaultImage);
                        }
                        else
                        {
                            vacanciesControl.AgentImage = null; // ما يعرض صورة إذا حتى الافتراضية مش موجودة
                        }
                    }

                    vacanciesControl.VacancyTitle = vacancy.job_title;
                    vacanciesControl.AgentName = vacancy.name;
                    vacanciesControl.AgentLocation = vacancy.address;
                    vacanciesControl.VacancySalary = vacancy.salary;
                    vacanciesControl.VacancyPublished = vacancy.publish_date.ToString("yyyy-MM-dd");

                    // Additional properties retrieved from the database
                    vacanciesControl.AgentID = vacancy.agent_Id.ToString();
                    vacanciesControl.VacancyID = vacancy.vacancy_Id.ToString();
                    vacanciesControl.AgentPhone = vacancy.phoneNumber;
                    vacanciesControl.AgentWebsite = vacancy.website;
                    vacanciesControl.VacancyDescription = vacancy.description;
                    vacanciesControl.VacancyRequirements = vacancy.requirements;
                    vacanciesControl.VacancyEducation = vacancy.education;
                    vacanciesControl.VacancyExperience = vacancy.experience.ToString();
                    vacanciesControl.VacancyLastDate = vacancy.lastdate_apply.ToString("yyyy-MM-dd");
                    vacanciesControl.VacancyNature = vacancy.job_period;

                    flowLayoutPanel1.Controls.Add(vacanciesControl);
                }
            }
        }

        private void UC_FindJobPage_Load(object sender, EventArgs e)
        {
            GenerateDynamicUserControl();
        }
    }
}
