using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Job_Portal
{
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
            UC_AdminDash uc_ = new UC_AdminDash();
            addUserControl(uc_);
        }


        private void moveImageBox(object sender)
        {
            Guna2Button b = (Guna2Button)sender;
            imgSlide.Location = new Point(b.Location.X + 23, b.Location.Y - 25);
            imgSlide.SendToBack();
        }

        private void addUserControl(UserControl uc)
        {
            panelContainer.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            uc.BringToFront();
            panelContainer.Controls.Add(uc);
        }
        private void Guna2Button4_CheckedChanged(object sender, EventArgs e)
        {
            moveImageBox(sender);   
        }

        private void Btn_home_Click(object sender, EventArgs e)
        {
            UC_AdminDash uc_ = new UC_AdminDash();
            addUserControl(uc_);
        }

        private void Btn_users_Click(object sender, EventArgs e)
        {

            UC_User uc_ = new UC_User();
            addUserControl(uc_);
        }

        private void Btn_block_Click(object sender, EventArgs e)
        {
            UC_BlockUsers uc_ = new UC_BlockUsers();
            addUserControl(uc_);
        }
        private void Btn_comments_Click(object sender, EventArgs e)
        {
            UC_Comment uc_ = new UC_Comment();
            addUserControl(uc_);
        }
        private void Btn_adminLogout_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Hide();

        }

        private void Btn_listVacancy_Click(object sender, EventArgs e)
        {
            UC_AdminListVacancy uc_ = new UC_AdminListVacancy();
            addUserControl(uc_);
        }

        private void AgentProfile_Click(object sender, EventArgs e)
        {

        }

        private void PanelContainer_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
