using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyNovelProject
{
    public partial class LoginRequire : Form
    {
        int checkClose = 0;
        public LoginRequire()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void LoginRequire_Load(object sender, EventArgs e)
        {

        }

        private void LoginRequire_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (checkClose == 0)
            {
                LoginStatus.xClick = true;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            checkClose = 1;
            LoginStatus.currentScreen = "default";
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            checkClose = 1;
            LoginStatus.currentScreen = "LoginForm";
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            checkClose = 1;
            LoginStatus.currentScreen = "RegisterForm";
            this.Close();
        }
    }
}
