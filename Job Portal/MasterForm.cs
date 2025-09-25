using Guna.UI2.WinForms;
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

namespace Job_Portal
{
    public partial class MasterForm : Form
    {
        private int loggedInApplicantId;
        public MasterForm(int id)
        {
            InitializeComponent();

            loggedInApplicantId = id;

            UC_HomePage uc_ = new UC_HomePage();
            addUserControl(uc_);

            DisplayApplicanttImage(loggedInApplicantId);
            DisplayApplicantInfo(loggedInApplicantId);

            bool isLoggedIn = (loggedInApplicantId != 0);
            applicantProfile.Visible = isLoggedIn;
            lbl_applicantName.Visible = isLoggedIn;
        }


        private void DisplayApplicantInfo(int applicantId)
        {
            // Retrieve the agent's information from your data source
            DBClassDataContext dc = new DBClassDataContext();
            var applicant = dc.Applicants.FirstOrDefault(x => x.applicant_Id == applicantId);
            if (applicant != null)
            {
                applicant_profileName.Text = applicant.name;
                lbl_applicantNameProfile.Text = applicant.name + " Profile :";
                lbl_applicantName.Text = applicant.name;
                applicant_profileEmail.Text = applicant.email;
                applicant_profilePhoneNumber.Text = applicant.phoneNumber;
                applicant_profileAddress.Text = applicant.address;
                dob_applicant.Value = applicant.dob;

                // Set gender radio button
                if (applicant.gender == "Male")
                {
                    rd_male.Checked = true;
                    rd_female.Checked = false;
                }
                else if (applicant.gender == "Female")
                {
                    rd_male.Checked = false;
                    rd_female.Checked = true;
                }
            }
        }



        private void DisplayApplicanttImage(int applicantId)
        {
            DBClassDataContext dc = new DBClassDataContext();
            var applicant = dc.Applicants.FirstOrDefault(x => x.applicant_Id == applicantId);
            if (applicant != null)
            {
                //Assuming the image path is stored in a column named 'pic' in the Agents table
                string applicantImagePath = applicant.pic;

                //Check if the image path is not empty
                if (!string.IsNullOrEmpty(applicantImagePath))
                {
                    //Load the image from the file using a stream
                    try
                    {
                        using (FileStream fs = new FileStream(applicantImagePath, FileMode.Open, FileAccess.Read))
                        {
                            Image applicantImage = Image.FromStream(fs);

                            ////Set the image on the PictureBox control
                            applicantProfile.Image = applicantImage;
                            applicant_profileImage.Image = applicantImage;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error loading agent image: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }


        private void addUserControl(UserControl uc)
        {
            panelContainer.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            uc.BringToFront();
            panelContainer.Controls.Add(uc);
        }

        private void moveImageBox(object sender)
        {
            Guna2Button b = (Guna2Button)sender;
            imgSlide.Location = new Point(b.Location.X + 139, b.Location.Y + -30);
            imgSlide.SendToBack();
        }
        private void Guna2Button4_CheckedChanged(object sender, EventArgs e)
        {
            moveImageBox(sender);
        }

        private void Guna2Button5_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Btn_home_Click(object sender, EventArgs e)
        {
            imgSlide.Show();

            UC_HomePage uc_ = new UC_HomePage();
            addUserControl(uc_);
        }

        private void Btn_findJob_Click(object sender, EventArgs e)
        {
            imgSlide.Show();

            UC_FindJobPage uc_ = new UC_FindJobPage(loggedInApplicantId);
            addUserControl(uc_);
        }

        private void Btn_contact_Click(object sender, EventArgs e)
        {
            imgSlide.Show();

            UC_ContactPage uc_ = new UC_ContactPage(loggedInApplicantId);
            addUserControl(uc_);
        }

        private void Btn_aboutUs_Click(object sender, EventArgs e)
        {
            imgSlide.Show();

            UC_aboutUsPage uc_ = new UC_aboutUsPage();
            addUserControl(uc_);
        }

        private void ApplicantProfile_Click(object sender, EventArgs e)
        {
            // Clear panelContainer controls except pnl_agentProfile
            panelContainer.Controls.Clear();
            panelContainer.Controls.Add(pnl_applicantProfile);



            // Update the state of other buttons or controls
            btn_home.Checked = false;
            btn_findJob.Checked = false;
            btn_contact.Checked = false;
            btn_aboutUs.Checked = false;


            imgSlide.Hide(); // Hide imgSlide control if necessary
        }

        private void TextBox_TextChanged(object sender, EventArgs e)
        {
            Guna2TextBox textBox = (Guna2TextBox)sender;
            ValidateTextBox(textBox);
        }

        private void ValidateTextBox(Guna2TextBox textBox)
        {
            string errorMessage = "";

            // Determine which textbox is being validated
            if (textBox == applicant_profileName)
            {
                errorMessage = ValidateApplicantName();
            }
            else if (textBox == applicant_profileEmail)
            {
                errorMessage = ValidateApplicantEmail();
            }
            else if (textBox == applicant_profilePhoneNumber)
            {
                errorMessage = ValidateApplicantPhoneNumber();
            }
            else if (textBox == applicant_profileAddress)
            {
                errorMessage = ValidateApplicantAddress();
            }
            else if (textBox == applicant_profilePassword)
            {
                errorMessage = ValidateApplicantPassword();
            }
            else if (textBox == applicant_profileRePassword)
            {
                errorMessage = ValidateConfirmPassword();
            }


            applicant_profilePassword.Enabled = !ch_oldPass.Checked;
            applicant_profileRePassword.Enabled = !ch_oldPass.Checked;


            // Set the border color based on the validation result
            if (string.IsNullOrEmpty(errorMessage))
            {
                textBox.FocusedState.BorderColor = Color.FromArgb(94, 148, 255); // Set the border color to the correct color
            }
            else
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
            }

        }


        private void ClearError(Guna2TextBox textBox)
        {
            textBox.FocusedState.BorderColor = Color.FromArgb(213, 218, 223); // Set the default border color
        }

        private string ValidateApplicantName()
        {
            Guna2TextBox textBox = applicant_profileName;
            string agentName = textBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(agentName))
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "name is required.";
            }
            else if (agentName.Length < 3)
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "name must have at least 3 characters.";
            }
            else if (agentName.Any(char.IsDigit))
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "name must not contain numbers.";
            }
            else if (!char.IsLetter(agentName[0]))
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "name must start with a letter.";
            }

            ClearError(textBox); // Clear the error and set the default border color
            return ""; // Empty string represents no error
        }

        private string ValidateApplicantEmail()
        {
            Guna2TextBox textBox = applicant_profileEmail;
            string agentEmail = textBox.Text.Trim();
            string emailPattern = @"^[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+$";

            if (string.IsNullOrWhiteSpace(agentEmail))
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "Agent email is required.";
            }
            else if (!Regex.IsMatch(agentEmail, emailPattern))
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "Invalid email format.";
            }

            ClearError(textBox); // Clear the error and set the default border color
            return ""; // Empty string represents no error
        }

        private string ValidateApplicantPhoneNumber()
        {
            Guna2TextBox textBox = applicant_profilePhoneNumber;
            string agentPhoneNumber = textBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(agentPhoneNumber))
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "Phone number is required.";
            }
            else if (agentPhoneNumber.Length != 9 || !agentPhoneNumber.All(char.IsDigit))
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "Phone number must be a 9-digit number.";
            }

            // Update the first digit to 7 if it is not already 7
            if (agentPhoneNumber[0] != '7')
            {
                agentPhoneNumber = '7' + agentPhoneNumber.Substring(1);
                textBox.Text = agentPhoneNumber;
            }

            ClearError(textBox); // Clear the error and set the default border color
            return ""; // Empty string represents no error
        }

        private string ValidateApplicantAddress()
        {
            Guna2TextBox textBox = applicant_profileAddress;
            string agentAddress = textBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(agentAddress))
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "Agent address is required.";
            }
            else if (agentAddress.Length < 3)
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "Agent address must have at least 3 characters.";
            }
            else if (char.IsDigit(agentAddress[0]))
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "Agent address must not start with a number.";
            }

            ClearError(textBox); // Clear the error and set the default border color
            return ""; // Empty string represents no error
        }

        private string ValidateApplicantPassword()
        {
            Guna2TextBox textBox = applicant_profilePassword;
            string agentPassword = textBox.Text;

            if (!ch_oldPass.Checked && string.IsNullOrWhiteSpace(agentPassword))
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "Password is required.";
            }

            ClearError(textBox); // Clear the error and set the default border color
            return ""; // Empty string represents no error
        }

        private string ValidateConfirmPassword()
        {
            Guna2TextBox textBox = applicant_profileRePassword;

            // Skip validation if the checkbox is checked
            if (ch_oldPass.Checked)
            {
                ClearError(textBox);
                return ""; // Skip validation, return no error
            }

            string agentPassword = applicant_profilePassword.Text;
            string confirmPassword = textBox.Text;

            if (string.IsNullOrWhiteSpace(confirmPassword))
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "Confirm password is required.";
            }

            if (agentPassword != confirmPassword)
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "Passwords do not match.";
            }

            ClearError(textBox); // Clear the error and set the default border color
            return ""; // Empty string represents no error
        }
        private void Ch_oldPass_CheckedChanged(object sender, EventArgs e)
        {
            // Enable or disable the textboxes based on the checkbox's state
            applicant_profilePassword.Enabled = !ch_oldPass.Checked;
            applicant_profileRePassword.Enabled = !ch_oldPass.Checked;

        }

        private void Btn_logout_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.LogoutValue = 0; // Set the logout value to 0 or any desired value
            loginForm.Show();
            this.Hide();
        }

        private void Btn_updateProfile_Click(object sender, EventArgs e)
        {
            List<string> errorMessages = new List<string>();

            // Validate Agent Name
            string nameValidationResult = ValidateApplicantName();
            if (!string.IsNullOrEmpty(nameValidationResult))
            {
                errorProvider1.SetError(applicant_profileName, nameValidationResult);
                errorMessages.Add(nameValidationResult);
            }
            else
            {
                errorProvider1.SetError(applicant_profileName, ""); // Clear error if validation passes
            }

            // Validate Agent Email
            string emailValidationResult = ValidateApplicantEmail();
            if (!string.IsNullOrEmpty(emailValidationResult))
            {
                errorProvider1.SetError(applicant_profileEmail, emailValidationResult);
                errorMessages.Add(emailValidationResult);
            }
            else
            {
                errorProvider1.SetError(applicant_profileEmail, ""); // Clear error if validation passes
            }

            // Validate Agent Phone Number
            string phoneNumberValidationResult = ValidateApplicantPhoneNumber();
            if (!string.IsNullOrEmpty(phoneNumberValidationResult))
            {
                errorProvider1.SetError(applicant_profilePhoneNumber, phoneNumberValidationResult);
                errorMessages.Add(phoneNumberValidationResult);
            }
            else
            {
                errorProvider1.SetError(applicant_profilePhoneNumber, ""); // Clear error if validation passes
            }

            // Validate Agent Address
            string addressValidationResult = ValidateApplicantAddress();
            if (!string.IsNullOrEmpty(addressValidationResult))
            {
                errorProvider1.SetError(applicant_profileAddress, addressValidationResult);
                errorMessages.Add(addressValidationResult);
            }
            else
            {
                errorProvider1.SetError(applicant_profileAddress, ""); // Clear error if validation passes
            }

            // Validate Agent Password
            string passwordValidationResult = ValidateApplicantPassword();
            if (!string.IsNullOrEmpty(passwordValidationResult))
            {
                errorProvider1.SetError(applicant_profilePassword, passwordValidationResult);
                errorMessages.Add(passwordValidationResult);
            }
            else
            {
                errorProvider1.SetError(applicant_profilePassword, ""); // Clear error if validation passes
            }

            // Validate Confirm Password
            string confirmPasswordValidationResult = ValidateConfirmPassword();
            if (!string.IsNullOrEmpty(confirmPasswordValidationResult))
            {
                errorProvider1.SetError(applicant_profileRePassword, confirmPasswordValidationResult);
                errorMessages.Add(confirmPasswordValidationResult);
            }
            else
            {
                errorProvider1.SetError(applicant_profileRePassword, ""); // Clear error if validation passes

            }

            if (dob_applicant.Value >= DateTime.Now.Date.AddYears(-18))
            {
                MessageBox.Show("You must be at least 18 years old to proceed.", "Age Restriction", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Abort further processing
            }

            if (errorMessages.Count > 0)
            {
                string errorMessage = string.Join("\n", errorMessages);
                MessageBox.Show(errorMessage, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DBClassDataContext dc = new DBClassDataContext();
            var applicant = dc.Applicants.FirstOrDefault(x => x.applicant_Id == loggedInApplicantId);

            if (applicant != null)
            {
                applicant.name = applicant_profileName.Text;
                applicant.email = applicant_profileEmail.Text;
                applicant.phoneNumber = applicant_profilePhoneNumber.Text;
                applicant.address = applicant_profileAddress.Text;

                if (rd_male.Checked)
                {
                    applicant.gender = rd_male.Text;
                }
                else if (rd_female.Checked)
                {
                    applicant.gender = rd_female.Text;
                }

                applicant.dob = dob_applicant.Value.Date;



                if (applicant_profileImage.Image != null)
                {
                    // Save the uploaded image to a temporary file
                    string tempImagePath = Path.GetTempFileName();

                    try
                    {
                        // Save the new image to the temporary file using Bitmap
                        Bitmap bitmap = new Bitmap(applicant_profileImage.Image);
                        bitmap.Save(tempImagePath, System.Drawing.Imaging.ImageFormat.Jpeg);

                        // Delete the previous image if it exists
                        if (File.Exists(applicant.pic))
                        {
                            File.Delete(applicant.pic);
                        }

                        // Move the temporary file to the destination
                        File.Copy(tempImagePath, applicant.pic, true);

                        // Delete the temporary file
                        File.Delete(tempImagePath);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error saving agent image: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                try
                {
                    dc.SubmitChanges();

                    // Call the DisplayAgentInfo method again to update the displayed agent information
                    DisplayApplicantInfo(loggedInApplicantId);
                    // Call the DisplayAgentImage method again to update the displayed image
                    DisplayApplicanttImage(loggedInApplicantId);

                    MessageBox.Show("profile has been updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    UC_HomePage uc_ = new UC_HomePage();
                    addUserControl(uc_);

                    imgSlide.Show();
                    btn_home.Checked = true;


                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating agent profile: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void showImage(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "JPEG Images (*.jpg; *.jpeg)|*.jpg; *.jpeg";
            openFileDialog1.InitialDirectory = @"C:\Users\Gx\Desktop\Job Portal 29 - Last Version\Job Portal\Job Portal\Images\Agents";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Determine which PictureBox to update based on the sender object
                PictureBox pictureBox = null;
                if (sender == applicant_profileImage || sender == lbl_updateApplicantImg)
                {
                    pictureBox = applicant_profileImage;
                }

                // Load image into the corresponding PictureBox
                if (pictureBox != null)
                {
                    string fileName = Path.GetFileName(openFileDialog1.FileName);
                    string basePath = @"C:\Users\Gx\Desktop\Job Portal 29 - Last Version\Job Portal\Job Portal\Images\Agents";
                    string newPath = Path.Combine(basePath, fileName);

                    pictureBox.Image = Image.FromFile(newPath);
                }
            }
        }


        private void Guna2ControlBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

