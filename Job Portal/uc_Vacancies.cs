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


    public partial class uc_Vacancies : UserControl
    {
        private int loggedInApplicantId;
        public uc_Vacancies(int ApplicantId)
        {
            InitializeComponent();
            loggedInApplicantId = ApplicantId;
        }



        private void btn_seeDetailVacancy_Click(object sender, EventArgs e)
        {
            // Create an instance of UC_VacancyDetails
            UC_VacancyDetailsPage vacancyDetails = new UC_VacancyDetailsPage(loggedInApplicantId);
            
           



            vacancyDetails.ApplicantID = ApplicantID.ToString();

            vacancyDetails.VacancyID = VacancyID;
            vacancyDetails.VacancyName = VacancyTitle;
            vacancyDetails.VacancyDescription = VacancyDescription;
            vacancyDetails.VacancyRequirement = VacancyRequirements;
            vacancyDetails.VacancyEducation = VacancyEducation;
            vacancyDetails.VacancyExperience = VacancyExperience;
            vacancyDetails.VacancySalary = VacancySalary;
            vacancyDetails.VacancyNature = VacancyNature;
            vacancyDetails.VacancyPublished = VacancyPublished;
            vacancyDetails.VacancyLastDate= VacancyLastDate;

            vacancyDetails.AgentID = AgentID;
            vacancyDetails.AgentLocation = AgentLocation;
            vacancyDetails.AgentName = AgentName;
            vacancyDetails.AgentPhoneNumber = AgentPhone;
            vacancyDetails.AgentWebsite = AgentWebsite;
            // Set other required properties or values

            // Add UC_VacancyDetails to the parent container (Form)
            Form parentForm = this.FindForm();
            parentForm.Controls.Clear();  // Clear any existing controls in the form
            parentForm.Controls.Add(vacancyDetails);

        }


        private string vacName;
        private string vacSalary;
        private DateTime postedDate;

        private Image pic;
        private string agentName;
        private string agentLocation;






        //[Category("Custom props")]
        public int ApplicantID { get; set; }



        //[Category("Custom props")]

        public Image AgentImage
        {
            get { return pic; }
            set { pic = value; pic_AgentPic.Image = value; }
        }

        //[Category("Custom props")]

        public string AgentName
        {
            get { return agentName; }
            set { agentName = value; lbl_AgentName.Text = value; }
        }


        //[Category("Custom props")]

        public string AgentLocation
        {
            get { return agentLocation; }
            set { agentLocation = value; lbl_AgentLocation.Text = value; }
        }


        //[Category("Custom props")]

        public string VacancySalary
        {
            get { return vacSalary; }
            set { vacSalary = value; lbl_VacancySalary.Text = value; }
        }


        //[Category("Custom props")]


        public string VacancyTitle
        {
            get { return vacName; }
            set { vacName = value; lbl_VacancyTitle.Text = value; }
        }

        //[Category("Custom props")]

        public string VacancyPublished
        {
            get { return postedDate.ToString("yyyy-MM-dd"); }
            set
            {
                if (DateTime.TryParse(value, out DateTime result))
                {
                    postedDate = result;
                    lbl_postedDate.Text = postedDate.ToString("yyyy-MM-dd");
                }
                else
                {
                    throw new ArgumentException("Invalid datetime format");
                }
            }
        }


        //[Category("Custom props")]
        public string AgentID { get; set; }

        //[Category("Custom props")]
        public string AgentPhone { get; set; }

        //[Category("Custom props")]
        public string AgentWebsite { get; set; }




        //[Category("Custom props")]
        public string VacancyID { get; set; }

        //[Category("Custom props")]
        public string VacancyDescription { get; set; }

        //[Category("Custom props")]
        public string VacancyRequirements { get; set; }

        //[Category("Custom props")]
        public string VacancyEducation { get; set; }

        //[Category("Custom props")]
        public string VacancyExperience { get; set; }

        //[Category("Custom props")]
        public string VacancyNature { get; set; }

        //[Category("Custom props")]
        public string VacancyLastDate { get; set; }


    }
}
