using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Job_Portal
{
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
        }

        private void ClearTextBox()
        {
            foreach (Control control in pnl_agent.Controls)
            {
                control.Text = "";
            }


            foreach (Control control in pnl_applicant.Controls)
            {
                control.Text = "";
            }

            rd_male.Checked = false;
            rd_Female.Checked = false;

            dob_applicant.Value = DateTime.Now;

            agentImage.Image = null;
            applicantImage.Image = null;
        }

        private int activeTabIndex = 0;

        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Update the activeTabIndex variable with the index of the active tab
            activeTabIndex = tabControl.SelectedIndex;
        }


        public void ValidateTextBox_TextChanged(object sender, EventArgs e)
        {
            Guna2TextBox textBox = (Guna2TextBox)sender;

            // Check the active tab and call the corresponding validation method
            if (activeTabIndex == 0)
            {
                ValidateTextBox(textBox, "agent");
            }
            else if (activeTabIndex == 1)
            {
                ValidateTextBox(textBox, "applicant");
            }
        }

        private void ClearError(Guna2TextBox textBox)
        {
            textBox.FocusedState.BorderColor = Color.FromArgb(213, 218, 223); // Set the default border color
        }


        private void Btn_createAgent_Click(object sender, EventArgs e)
        {

            List<string> errorMessages = new List<string>();

            // Validate Agent Name
            string agentNameValidationResult = ValidateName(txb_agentName, txb_agentName.Text.Trim(), "Agent");

            if (!string.IsNullOrEmpty(agentNameValidationResult))
            {
                errorProvider1.SetError(txb_agentName, agentNameValidationResult);
                errorMessages.Add(agentNameValidationResult);
            }
            else
            {
                errorProvider1.SetError(txb_agentName, ""); // Clear error if validation passes
            }

            // Validate Agent Email
            string emailValidationResult = ValidateEmail(txb_agentEmail, txb_agentEmail.Text.Trim(), "Agents");
            if (!string.IsNullOrEmpty(emailValidationResult))
            {
                errorProvider1.SetError(txb_agentEmail, emailValidationResult);
                errorMessages.Add(emailValidationResult);
            }
            else
            {
                errorProvider1.SetError(txb_agentEmail, ""); // Clear error if validation passes
            }


            // Validate Agent Phone Number
            string agentPhoneNumberValidationResult = ValidatePhoneNumber(txb_agentPhoneNumber, txb_agentPhoneNumber.Text.Trim(), "Agent");

            if (!string.IsNullOrEmpty(agentPhoneNumberValidationResult))
            {
                errorProvider1.SetError(txb_agentPhoneNumber, agentPhoneNumberValidationResult);
                errorMessages.Add(agentPhoneNumberValidationResult);
            }
            else
            {
                errorProvider1.SetError(txb_agentPhoneNumber, ""); // Clear error if validation passes
            }

            // Validate Agent Address
            string agentAddressValidationResult = ValidateAddress(txb_agentAddress, txb_agentAddress.Text.Trim(), "Agent");

            if (!string.IsNullOrEmpty(agentAddressValidationResult))
            {
                errorProvider1.SetError(txb_agentAddress, agentAddressValidationResult);
                errorMessages.Add(agentAddressValidationResult);
            }
            else
            {
                errorProvider1.SetError(txb_agentAddress, ""); // Clear error if validation passes
            }

            // Validate Agent Password
            string agentPasswordValidationResult = ValidatePassword(txb_agentPassword, txb_agentPassword.Text, "Agent");

            if (!string.IsNullOrEmpty(agentPasswordValidationResult))
            {
                errorProvider1.SetError(txb_agentPassword, agentPasswordValidationResult);
                errorMessages.Add(agentPasswordValidationResult);
            }
            else
            {
                errorProvider1.SetError(txb_agentPassword, ""); // Clear error if validation passes
            }


            // Validate Confirm Password
            string agentConfirmPasswordValidationResult = ValidateConfirmPassword(txb_agentRePassword, txb_agentPassword.Text, txb_agentRePassword.Text, "Agent");

            if (!string.IsNullOrEmpty(agentConfirmPasswordValidationResult))
            {
                errorProvider1.SetError(txb_agentRePassword, agentConfirmPasswordValidationResult);
                errorMessages.Add(agentConfirmPasswordValidationResult);
            }
            else
            {
                errorProvider1.SetError(txb_agentRePassword, ""); // Clear error if validation passes
            }

            // Validate Agent Website
            string websiteValidationResult = ValidateAgentWebsite();
            if (!string.IsNullOrEmpty(websiteValidationResult))
            {
                errorProvider1.SetError(txb_agentWebsite, websiteValidationResult);
                errorMessages.Add(websiteValidationResult);
            }
            else
            {
                errorProvider1.SetError(txb_agentWebsite, ""); // Clear error if validation passes
            }



            // Display overall error message if any validation fails
            if (errorMessages.Count > 0)
            {
                string errorMessage = string.Join("\n", errorMessages);
                MessageBox.Show(errorMessage, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Create Agent Account
            DBClassDataContext dc = new DBClassDataContext();
            Agent agent = new Agent();

            if (agentImage.Image != null)
            {
                agent.name = txb_agentName.Text;
                agent.email = txb_agentEmail.Text;
                agent.password = txb_agentPassword.Text;
                agent.address = txb_agentAddress.Text;
                agent.phoneNumber = txb_agentPhoneNumber.Text;
                agent.website = txb_agentWebsite.Text;
                agent.agent_status = '1';

                // Get the maximum agent ID from the database
                int? maxAgentId = dc.Agents.Max(a => (int?)a.agent_Id);

                if (maxAgentId == null)
                {
                    agent.agent_Id = 1; // Set the agent ID to 1 for the first record
                }
                else
                {
                    agent.agent_Id = maxAgentId.Value + 1; // Set the agent ID to the next available ID
                }

                // ...
                string Imagename = agent.agent_Id + ".jpg";
                string folder = @"C:\Users\Gx\Desktop\Job Portal 29 - Last Version\Job Portal\Job Portal\Images\Agents";
                string pathstring = Path.Combine(folder, Imagename);

                // Copy image file to the specified path
                Image image = agentImage.Image;
                image.Save(pathstring, ImageFormat.Jpeg);

                agent.pic = pathstring;
                // ...

                try
                {
                    dc.Agents.InsertOnSubmit(agent);
                    dc.SubmitChanges();
                    ClearTextBox();

                    MessageBox.Show("Added Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    loggedInAgentId = agent.agent_Id; // Store the agent's ID
                    OpenAgentDashboard(loggedInAgentId); // Open the agent dash

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error inserting agent data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Choose a Picture", "Image Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private int loggedInAgentId;
        private int loggedInApplicantId;

        private void OpenAgentDashboard(int agentId)
        {
            AgentDashboard agentForm = new AgentDashboard(agentId);
            agentForm.Show();
            this.Hide(); // Hide the current registration form if desired
        }

        private void OpenApplicantDashboard(int id)
        {
            //MasterPage masterForm = new MasterPage(id);
            //masterForm.Show();
            //this.Hide(); // Hide the current login form if desired

            MasterForm masterForm = new MasterForm(id);
            masterForm.Show();
            this.Hide(); // Hide the current login form if desired

        }



        private void showImage(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "JPEG Images (*.jpg; *.jpeg)|*.jpg; *.jpeg";
            openFileDialog1.InitialDirectory = @"C:\Users\Gx\Desktop\Job Portal 29 - Last Version\Job Portal\Job Portal\Images\Agents";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Determine which PictureBox to update based on the sender object
                PictureBox pictureBox = null;
                if (sender == agentImage || sender == btn_agentImage)
                {
                    pictureBox = agentImage;
                }
                else if (sender == applicantImage || sender == btn_applicantImage)
                {
                    pictureBox = applicantImage;
                }

                // Load image into the corresponding PictureBox
                if (pictureBox != null)
                {
                    string fileName = openFileDialog1.FileName;
                    string fileExtension = Path.GetExtension(fileName).ToLower();

                    if (fileExtension == ".jpg" || fileExtension == ".jpeg")
                    {
                        pictureBox.Image = Image.FromFile(fileName);
                    }
                    else
                    {
                        MessageBox.Show("Please select a JPEG image.", "Invalid Image Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }



        private void loginLink(object sender, EventArgs e)
        {
            LoginForm loginFrm = new LoginForm();
            this.Hide();
            loginFrm.Show();
        }


        private void Btn_createApplicant_Click(object sender, EventArgs e)
        {
            List<string> errorMessages = new List<string>();

            // Validate applicant name
            string applicantNameValidationResult = ValidateName(txb_applicantName, txb_applicantName.Text.Trim(), "Applicant");

            if (!string.IsNullOrEmpty(applicantNameValidationResult))
            {
                errorProvider1.SetError(txb_applicantName, applicantNameValidationResult);
                errorMessages.Add(applicantNameValidationResult);
            }
            else
            {
                errorProvider1.SetError(txb_applicantName, ""); // Clear error if validation passes
            }

            // Validate applicant email
            string applicantEmailValidationResult = ValidateEmail(txb_applicantEmail, txb_applicantEmail.Text.Trim(), "Applicants");
            if (!string.IsNullOrEmpty(applicantEmailValidationResult))
            {
                errorProvider1.SetError(txb_applicantEmail, applicantEmailValidationResult);
                errorMessages.Add(applicantEmailValidationResult);
            }
            else
            {
                errorProvider1.SetError(txb_applicantEmail, ""); // Clear error if validation passes
            }

            // Validate applicant phone number
            string applicantPhoneNumberValidationResult = ValidatePhoneNumber(txb_applicantPhoneNumber, txb_applicantPhoneNumber.Text.Trim(), "Applicant");

            if (!string.IsNullOrEmpty(applicantPhoneNumberValidationResult))
            {
                errorProvider1.SetError(txb_applicantPhoneNumber, applicantPhoneNumberValidationResult);
                errorMessages.Add(applicantPhoneNumberValidationResult);
            }
            else
            {
                errorProvider1.SetError(txb_applicantPhoneNumber, ""); // Clear error if validation passes
            }

            // Validate applicant address
            string applicantAddressValidationResult = ValidateAddress(txb_applicantAddress, txb_applicantAddress.Text.Trim(), "Applicant");

            if (!string.IsNullOrEmpty(applicantAddressValidationResult))
            {
                errorProvider1.SetError(txb_applicantAddress, applicantAddressValidationResult);
                errorMessages.Add(applicantAddressValidationResult);
            }
            else
            {
                errorProvider1.SetError(txb_applicantAddress, ""); // Clear error if validation passes
            }

            // Validate applicant password
            string applicantPasswordValidationResult = ValidatePassword(txb_applicantPassword, txb_applicantPassword.Text, "Applicant");

            if (!string.IsNullOrEmpty(applicantPasswordValidationResult))
            {
                errorProvider1.SetError(txb_applicantPassword, applicantPasswordValidationResult);
                errorMessages.Add(applicantPasswordValidationResult);
            }
            else
            {
                errorProvider1.SetError(txb_applicantPassword, ""); // Clear error if validation passes
            }


            // Validate confirm password
            string applicantConfirmPasswordValidationResult = ValidateConfirmPassword(txb_applicantRePassword, txb_applicantPassword.Text, txb_applicantRePassword.Text, "Applicant");

            if (!string.IsNullOrEmpty(applicantConfirmPasswordValidationResult))
            {
                errorProvider1.SetError(txb_applicantRePassword, applicantConfirmPasswordValidationResult);
                errorMessages.Add(applicantConfirmPasswordValidationResult);
            }
            else
            {
                errorProvider1.SetError(txb_applicantRePassword, ""); // Clear error if validation passes
            }

            // Validate radio buttons
            if (!rd_male.Checked && !rd_Female.Checked)
            {
                errorMessages.Add("Please select a gender.");
            }

            // Validate datetimepicker
            if (dob_applicant.Value >= DateTime.Now.Date.AddYears(-18))
            {
                MessageBox.Show("You must be at least 18 years old to proceed.", "Age Restriction", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Abort further processing
            }

            if (errorMessages.Count > 0)
            {
                MessageBox.Show(string.Join("\n", errorMessages), "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validation successful, proceed with further actions

            DBClassDataContext dc = new DBClassDataContext();
            Applicant app = new Applicant();

            // Get the maximum applicant ID from the database
            int? maxApplicantId = dc.Applicants.Max(a => (int?)a.applicant_Id);

            if (maxApplicantId == null)
            {
                app.applicant_Id = 1; // Set the applicant ID to 1 for the first record
            }
            else
            {
                app.applicant_Id = maxApplicantId.Value + 1; // Set the applicant ID to the next available ID
            }

            if (applicantImage.Image == null)
            {
                // Use the default image path if no image is uploaded
                string defaultImagePath = @"C:\Users\Gx\Desktop\Job Portal 29 - Last Version\Job Portal\Job Portal\Images\Agents\1.jpg";

                // Check if the default image file exists
                if (File.Exists(defaultImagePath))
                {
                    // Use the default image path as the picture for the applicant
                    app.pic = defaultImagePath;
                }
                else
                {
                    MessageBox.Show("Default image file not found.", "Image File Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                // Save the uploaded image to a file
                string folder = @"C:\Users\Gx\Desktop\Job Portal 29 - Last Version\Job Portal\Job Portal\Images";
                string imagePath = Path.Combine(folder, app.applicant_Id + ".jpg");

                try
                {
                    // Save the image as a JPEG file
                    applicantImage.Image.Save(imagePath, System.Drawing.Imaging.ImageFormat.Jpeg);
                    app.pic = imagePath;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving applicant image: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
                
            /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            if (string.IsNullOrEmpty(selectedFilePath))
            {
                errorProvider1.SetError(la_PDF, "Please select a PDF file.");
                return;
            }

            // Clear any previous error provider icon
            errorProvider1.SetError(la_PDF, "");



            // Specify the folder where you want to save the uploaded PDF files
            string folder2 = @"C:\Users\Gx\Desktop\Job Portal 29 - Last Version\Job Portal\Job Portal\Images\Agents";

            // Generate a unique filename for the uploaded PDF
            string fileName2 = app.applicant_Id + ".pdf";

            // Combine the folder and filename to create the complete file path
            string destinationFilePath = Path.Combine(folder2, fileName2);

            try
            {
                // Copy the selected PDF file to the specified path
                File.Copy(selectedFilePath, destinationFilePath);

                // Store the file path in the applicant object
                app.cv = destinationFilePath;



                // Display a success message or perform any other necessary actions
                MessageBox.Show("PDF file uploaded successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving applicant PDF: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Common code for both cases (with or without an uploaded image)
            app.name = txb_applicantName.Text;
            app.email = txb_applicantEmail.Text;
            app.password = txb_applicantPassword.Text;
            app.address = txb_applicantAddress.Text;
            app.phoneNumber = txb_applicantPhoneNumber.Text;

            if (rd_male.Checked)
            {
                app.gender = rd_male.Text;
            }
            else if (rd_Female.Checked)
            {
                app.gender = rd_Female.Text;
            }

            app.dob = dob_applicant.Value.Date;
            app.applicant_status = '1';

            try
            {
                dc.Applicants.InsertOnSubmit(app);
                dc.SubmitChanges();
                ClearTextBox();

                MessageBox.Show("Added Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                loggedInApplicantId = app.applicant_Id; // Store the agent's ID
                OpenApplicantDashboard(loggedInApplicantId); // Open the agent dash
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inserting applicant data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private string ValidateName(Guna2TextBox textBox, string name, string entityName)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "Name is required.";
            }
            else if (name.Length < 3)
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "Name must have at least 3 characters.";
            }
            else if (name.Any(char.IsDigit))
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "Name must not contain numbers.";
            }


            ClearError(textBox); // Clear the error and set the default border color
            return ""; // Empty string represents no error
        }



        private string ValidateEmail(Guna2TextBox textBox, string email, string tableName)
        {
            string emailPattern = @"^[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+$";

            if (string.IsNullOrWhiteSpace(email))
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "Email is required.";
            }
            else if (!Regex.IsMatch(email, emailPattern))
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "Invalid email format. Example: example@gmail.com.";
            }
            else
            {
                // Check if the email already exists in the database
                DBClassDataContext dc = new DBClassDataContext();
                bool emailExists = dc.Agents.Any(agent => agent.email == email) ||
                                   dc.Applicants.Any(applicant => applicant.email == email);

                if (emailExists)
                {
                    textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                    return "Email already exists.";
                }
            }

            ClearError(textBox); // Clear the error and set the default border color
            return ""; // Empty string represents no error
        }


        private string ValidatePhoneNumber(Guna2TextBox textBox, string phoneNumber, string entityName)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "Phone number is required.";
            }
            else if (phoneNumber.Length != 9 || !phoneNumber.All(char.IsDigit))
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return $"{entityName} phone number must be a 9-digit number.";
            }

            ClearError(textBox); // Clear the error and set the default border color
            return ""; // Empty string represents no error
        }

        private string ValidateAddress(Guna2TextBox textBox, string address, string entityName)
        {
            if (string.IsNullOrWhiteSpace(address))
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "Address is required.";
            }
            else if (address.Length < 3)
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "Address must have at least 3 characters.";
            }
            else if (char.IsDigit(address[0]))
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "Address must not start with a number.";
            }

            ClearError(textBox); // Clear the error and set the default border color
            return ""; // Empty string represents no error
        }


        private string ValidatePassword(Guna2TextBox textBox, string password, string entityName)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "Password is required.";
            }

            ClearError(textBox); // Clear the error and set the default border color
            return ""; // Empty string represents no error
        }


        private string ValidateConfirmPassword(Guna2TextBox textBox, string password, string confirmPassword, string entityName)
        {
            if (string.IsNullOrWhiteSpace(confirmPassword))
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "Confirm password is required.";
            }

            if (password != confirmPassword)
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "Passwords do not match.";
            }

            ClearError(textBox); // Clear the error and set the default border color
            return ""; // Empty string represents no error
        }

        private string ValidateAgentWebsite()
        {
            Guna2TextBox textBox = txb_agentWebsite;
            string agentWebsite = textBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(agentWebsite))
            {
                textBox.FocusedState.BorderColor = Color.Red; // Set the border color to red for validation error
                return "Agent website is required.";
            }

            // Check if the entered website is a valid URL
            if (!Uri.TryCreate(agentWebsite, UriKind.Absolute, out Uri uriResult) ||
                (uriResult.Scheme != Uri.UriSchemeHttp && uriResult.Scheme != Uri.UriSchemeHttps))
            {
                textBox.FocusedState.BorderColor = Color.Red;
                return "Invalid agent website URL.";
            }

            ClearError(textBox); // Clear the error and set the default border color
            return ""; // Empty string represents no error
        }


        private void ValidateTextBox(Guna2TextBox textBox, string type)
        {
            string errorMessage = "";

            // Determine which textbox is being validated based on the type parameter
            if (type == "agent")
            {
                if (textBox == txb_agentName)
                {
                    errorMessage = ValidateName(textBox, textBox.Text, "Agent");
                }
                else if (textBox == txb_agentEmail)
                {
                    errorMessage = ValidateEmail(textBox, textBox.Text, "Agents");
                }
                else if (textBox == txb_agentPhoneNumber)
                {
                    errorMessage = ValidatePhoneNumber(textBox, textBox.Text, "Agent");
                }
                else if (textBox == txb_agentAddress)
                {
                    errorMessage = ValidateAddress(textBox, textBox.Text, "Agent");
                }
                else if (textBox == txb_agentPassword)
                {
                    errorMessage = ValidatePassword(textBox, textBox.Text, "Agent");
                }
                else if (textBox == txb_agentRePassword)
                {
                    errorMessage = ValidateConfirmPassword(textBox, txb_agentPassword.Text, textBox.Text, "Agent");
                }
                else if (textBox == txb_agentWebsite)
                {
                    errorMessage = ValidateAgentWebsite();
                }
            }
            else if (type == "applicant")
            {
                if (textBox == txb_applicantName)
                {
                    errorMessage = ValidateName(textBox, textBox.Text, "Applicant");
                }
                else if (textBox == txb_applicantEmail)
                {
                    errorMessage = ValidateEmail(textBox, textBox.Text, "Applicant");
                }
                else if (textBox == txb_applicantPhoneNumber)
                {
                    errorMessage = ValidatePhoneNumber(textBox, textBox.Text, "Applicant");
                }
                else if (textBox == txb_applicantAddress)
                {
                    errorMessage = ValidateAddress(textBox, textBox.Text, "Applicant");
                }
                else if (textBox == txb_applicantPassword)
                {
                    errorMessage = ValidatePassword(textBox, textBox.Text, "Applicant");
                }
                else if (textBox == txb_applicantRePassword)
                {
                    errorMessage = ValidateConfirmPassword(textBox, txb_applicantPassword.Text, textBox.Text, "Applicant");
                }
            }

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

        private void CommonValidateTextBox(Guna2TextBox textBox, string type)
        {
            ValidateTextBox(textBox, type);
        }

        private void AgentTextBox_Validating(object sender, CancelEventArgs e)
        {
            Guna2TextBox textBox = (Guna2TextBox)sender;
            CommonValidateTextBox(textBox, "agent");
        }

        private void ApplicantTextBox_Validating(object sender, CancelEventArgs e)
        {
            Guna2TextBox textBox = (Guna2TextBox)sender;
            CommonValidateTextBox(textBox, "applicant");
        }

        private string selectedFilePath;
        private void La_PDF_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "PDF Files (*.pdf)|*.pdf";
            openFileDialog.Title = "Select a PDF File";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                selectedFilePath = openFileDialog.FileName;
                string cvFileName;
                cvFileName = Path.GetFileName(selectedFilePath);
                lbl_fileName.Text = cvFileName;
                //Clear the error provider icon when a PDF file is selected
                errorProvider1.SetError(la_PDF, "");
                lbl_fileName.Visible = true;

            }
        }
    }
}
