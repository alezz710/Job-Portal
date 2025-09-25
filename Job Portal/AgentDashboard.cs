using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Job_Portal
{
    public partial class AgentDashboard : Form
    {

        private int loggedInAgentId;
  


    public AgentDashboard(int id)
    {
        InitializeComponent();

        loggedInAgentId = id;


            DisplayAgentImage(loggedInAgentId);
            DisplayAgentInfo(loggedInAgentId);


        UC_AgentDash ucAgentDash = new UC_AgentDash(loggedInAgentId);
        addUserControl(ucAgentDash);
        imgSlide.Show();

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
            imgSlide.Location = new Point(b.Location.X + 21, b.Location.Y - 25);
            imgSlide.SendToBack();

        }
        private void Guna2Button4_BackColorChanged(object sender, EventArgs e)
        {
            moveImageBox(sender);
        }



        private void AgentLogout_Click(object sender, EventArgs e)
        {
            // Show the login form and pass the logout value
            LoginForm loginForm = new LoginForm();
            loginForm.LogoutValue = 0; // Set the logout value to 0 or any desired value
            loginForm.Show();
            this.Hide();
        }

        private void AgentProfile_Click(object sender, EventArgs e)
        {
            // Clear panelContainer controls except pnl_agentProfile
            panelContainer.Controls.Clear();
            panelContainer.Controls.Add(pnl_agentProfile);

            

            // Update the state of other buttons or controls
            btn_home.Checked = false;
            btn_newVacancy.Checked = false;
            btn_listVacancy.Checked = false;
  

            imgSlide.Hide(); // Hide imgSlide control if necessary
        }

        private void Btn_home_Click(object sender, EventArgs e)
        {
            UC_AgentDash uc_ = new UC_AgentDash(loggedInAgentId);
            addUserControl(uc_);

            imgSlide.Show();

        }
        private void Btn_newVacancy_Click(object sender, EventArgs e)
        {

            UC_NewVacancy uc_ = new UC_NewVacancy(loggedInAgentId);
            addUserControl(uc_);

            imgSlide.Show();
        }

        private void Btn_listVacancy_Click(object sender, EventArgs e)
        {
            UC_ListVacancy uc_ = new UC_ListVacancy(loggedInAgentId);
            addUserControl(uc_);

            imgSlide.Show();
        }


        private void Btn_appliedAppiicant_Click(object sender, EventArgs e)
        {
            UC_AppliedVacancy uc_ = new UC_AppliedVacancy(loggedInAgentId);
            addUserControl(uc_);

            imgSlide.Show();
        }



        private void DisplayAgentInfo(int agentId)
        {
            // Retrieve the agent's information from your data source
            DBClassDataContext dc = new DBClassDataContext();
            var agent = dc.Agents.FirstOrDefault(x => x.agent_Id == agentId);
            if (agent != null)
            {
                agent_profileName.Text = agent.name;
                lbl_agentNameProfile.Text = agent.name + " Profile :";
                lbl_agentName.Text = agent.name;
                agent_profileEmail.Text = agent.email;
                agent_profilePhoneNumber.Text = agent.phoneNumber;
                agent_profileAddress.Text = agent.address;
                agent_profileWebsite.Text = agent.website;
            }
        }



        private void DisplayAgentImage(int agentId)
        {
            DBClassDataContext dc = new DBClassDataContext();
            var agent = dc.Agents.FirstOrDefault(x => x.agent_Id == agentId);
            if (agent != null)
            {
                // Assuming the image path is stored in a column named 'pic' in the Agents table
                string agentImagePath = agent.pic;

                // Check if the image path is not empty
                if (!string.IsNullOrEmpty(agentImagePath))
                {
                    // Load the image from the file using a stream
                    try
                    {
                        using (FileStream fs = new FileStream(agentImagePath, FileMode.Open, FileAccess.Read))
                        {
                            Image agentImage = Image.FromStream(fs);

                            // Set the image on the PictureBox control
                            agentProfile.Image = agentImage;
                            agent_profileImage.Image = agentImage;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error loading agent image: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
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
            if (textBox == agent_profileName)
            {
                errorMessage = ValidateAgentName();
            }
            else if (textBox == agent_profileEmail)
            {
                errorMessage = ValidateAgentEmail();
            }
            else if (textBox == agent_profilePhoneNumber)
            {
                errorMessage = ValidateAgentPhoneNumber();
            }
            else if (textBox == agent_profileAddress)
            {
                errorMessage = ValidateAgentAddress();
            }
            else if (textBox == agent_profilePassword)
            {
                errorMessage = ValidateAgentPassword();
            }
            else if (textBox == agent_profileRePassword)
            {
                errorMessage = ValidateConfirmPassword();
            }
            else if (textBox == agent_profileWebsite)
            {
                errorMessage = ValidateAgentWebsite();
            }

            agent_profilePassword.Enabled = !ch_oldPass.Checked;
            agent_profileRePassword.Enabled = !ch_oldPass.Checked;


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

        private string ValidateAgentName()
        {
            Guna2TextBox textBox = agent_profileName;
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

        private string ValidateAgentEmail()
        {
            Guna2TextBox textBox = agent_profileEmail;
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

        private string ValidateAgentPhoneNumber()
        {
            Guna2TextBox textBox = agent_profilePhoneNumber;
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

            ClearError(textBox); // Clear the error and set the default border color
            return ""; // Empty string represents no error
        }

        private string ValidateAgentAddress()
        {
            Guna2TextBox textBox = agent_profileAddress;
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

        private string ValidateAgentPassword()
        {
            Guna2TextBox textBox = agent_profilePassword;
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
            Guna2TextBox textBox = agent_profileRePassword;

            // Skip validation if the checkbox is checked
            if (ch_oldPass.Checked)
            {
                ClearError(textBox);
                return ""; // Skip validation, return no error
            }

            string agentPassword = agent_profilePassword.Text;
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

        private string ValidateAgentWebsite()
        {
            Guna2TextBox textBox = agent_profileWebsite;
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

        private void Btn_updateProfile_Click(object sender, EventArgs e)
        {
            List<string> errorMessages = new List<string>();

            // Validate Agent Name
            string nameValidationResult = ValidateAgentName();
            if (!string.IsNullOrEmpty(nameValidationResult))
            {
                errorProvider1.SetError(agent_profileName, nameValidationResult);
                errorMessages.Add(nameValidationResult);
            }
            else
            {
                errorProvider1.SetError(agent_profileName, ""); // Clear error if validation passes
            }

            // Validate Agent Email
            string emailValidationResult = ValidateAgentEmail();
            if (!string.IsNullOrEmpty(emailValidationResult))
            {
                errorProvider1.SetError(agent_profileEmail, emailValidationResult);
                errorMessages.Add(emailValidationResult);
            }
            else
            {
                errorProvider1.SetError(agent_profileEmail, ""); // Clear error if validation passes
            }

            // Validate Agent Phone Number
            string phoneNumberValidationResult = ValidateAgentPhoneNumber();
            if (!string.IsNullOrEmpty(phoneNumberValidationResult))
            {
                errorProvider1.SetError(agent_profilePhoneNumber, phoneNumberValidationResult);
                errorMessages.Add(phoneNumberValidationResult);
            }
            else
            {
                errorProvider1.SetError(agent_profilePhoneNumber, ""); // Clear error if validation passes
            }

            // Validate Agent Address
            string addressValidationResult = ValidateAgentAddress();
            if (!string.IsNullOrEmpty(addressValidationResult))
            {
                errorProvider1.SetError(agent_profileAddress, addressValidationResult);
                errorMessages.Add(addressValidationResult);
            }
            else
            {
                errorProvider1.SetError(agent_profileAddress, ""); // Clear error if validation passes
            }

            // Validate Agent Password
            string passwordValidationResult = ValidateAgentPassword();
            if (!string.IsNullOrEmpty(passwordValidationResult))
            {
                errorProvider1.SetError(agent_profilePassword, passwordValidationResult);
                errorMessages.Add(passwordValidationResult);
            }
            else
            {
                errorProvider1.SetError(agent_profilePassword, ""); // Clear error if validation passes
            }

            // Validate Confirm Password
            string confirmPasswordValidationResult = ValidateConfirmPassword();
            if (!string.IsNullOrEmpty(confirmPasswordValidationResult))
            {
                errorProvider1.SetError(agent_profileRePassword, confirmPasswordValidationResult);
                errorMessages.Add(confirmPasswordValidationResult);
            }
            else
            {
                errorProvider1.SetError(agent_profileRePassword, ""); // Clear error if validation passes
            }

            // Validate Agent Website
            string websiteValidationResult = ValidateAgentWebsite();
            if (!string.IsNullOrEmpty(websiteValidationResult))
            {
                errorProvider1.SetError(agent_profileWebsite, websiteValidationResult);
                errorMessages.Add(websiteValidationResult);
            }
            else
            {
                errorProvider1.SetError(agent_profileWebsite, ""); // Clear error if validation passes
            }

            // Display overall error message if any validation fails
            if (errorMessages.Count > 0)
            {
                string errorMessage = string.Join("\n", errorMessages);
                MessageBox.Show(errorMessage, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DBClassDataContext dc = new DBClassDataContext();
            var agent = dc.Agents.FirstOrDefault(x => x.agent_Id == loggedInAgentId);

            if (agent != null)
            {
                agent.name = agent_profileName.Text;
                agent.email = agent_profileEmail.Text;
                agent.phoneNumber = agent_profilePhoneNumber.Text;
                agent.address = agent_profileAddress.Text;
                agent.website = agent_profileWebsite.Text;

                if (agent_profileImage.Image != null)
                {
                    // Save the uploaded image to a temporary file
                    string tempImagePath = Path.GetTempFileName();

                    try
                    {
                        // Save the new image to the temporary file using Bitmap
                        Bitmap bitmap = new Bitmap(agent_profileImage.Image);
                        bitmap.Save(tempImagePath, System.Drawing.Imaging.ImageFormat.Jpeg);

                        // Delete the previous image if it exists
                        if (File.Exists(agent.pic))
                        {
                            File.Delete(agent.pic);
                        }

                        // Move the temporary file to the destination
                        File.Copy(tempImagePath, agent.pic, true);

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
                    DisplayAgentInfo(loggedInAgentId);
                    // Call the DisplayAgentImage method again to update the displayed image
                    DisplayAgentImage(loggedInAgentId);

                    MessageBox.Show("profile has been updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    UC_AgentDash uc_ = new UC_AgentDash(loggedInAgentId);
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

            private void Ch_oldPass_CheckedChanged(object sender, EventArgs e)
        {
                // Enable or disable the textboxes based on the checkbox's state
                agent_profilePassword.Enabled = !ch_oldPass.Checked;
                agent_profileRePassword.Enabled = !ch_oldPass.Checked;
            
        }


        private void showImage(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "JPEG Images (*.jpg; *.jpeg)|*.jpg; *.jpeg";
            openFileDialog1.InitialDirectory = @"C:\Users\Gx\Desktop\Job Portal 29 - Last Version\Job Portal\Job Portal\Images\Agents";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Determine which PictureBox to update based on the sender object
                PictureBox pictureBox = null;
                if (sender == agent_profileImage || sender == lbl_updateAgentImg)
                {
                    pictureBox = agent_profileImage;
                }

                // Load image into the corresponding PictureBox
                if (pictureBox != null)
                {
                    string fileName = Path.GetFileName(openFileDialog1.FileName);
                    string basePath = @"C:\Users\Gx\Desktop\Job Portal 29 - Last Version\Job Portal\Job Portal\Images\Agents";
                    string newPath = Path.Combine(basePath, fileName);

                    // انسخ الصورة إلى مجلد Images Agents لو مش موجودة
                    if (!File.Exists(newPath))
                    {
                        File.Copy(openFileDialog1.FileName, newPath, true);
                    }

                    // اعرض الصورة من المجلد الجديد
                    pictureBox.Image = Image.FromFile(newPath);
                }
            }
        }


        private void ToolTip1_Popup(object sender, PopupEventArgs e)
        {

        }

        private void Pnl_agentProfile_Paint(object sender, PaintEventArgs e)
        {
            
        }
    }
}

