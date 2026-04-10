using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace MyNovelProject
{
    public partial class RegisterForm : Form
    {
        int checkClose = 0;
        public RegisterForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        string url = "";
        string connectionString = @"Server=localhost\SQLEXPRESS;Database=MyNovel;Trusted_Connection=True;TrustServerCertificate=True;";

        private void btnChoose_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Chọn ảnh";
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string imagePath = ofd.FileName;
                pbAvatar.Image = Image.FromFile(imagePath);//In ra anh tu url
                url = imagePath;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            checkClose = 1;
            LoginStatus.currentScreen = "default";
            this.Close();
        }

        private void RegisterForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (checkClose == 0)
            {
                LoginStatus.xClick = true;
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "")
            {
                MessageBox.Show("Username must be filled!");
                return;
            }
            if (txtPassword.Text == "")
            {
                MessageBox.Show("Password must be filled!");
                return;
            }

            SqlConnection conn = new SqlConnection(connectionString);

            try
            {
                string pic = "";
                if(url != "")
                {
                    pic = url;
                }
                conn.Open();
                string username = txtUsername.Text;
                string password = txtPassword.Text;
                string queryUsername = $"select * from account where account_username = '{username}'";
                string createQuery = $"insert into account(account_username, account_password, account_avatar, account_role, account_status) values ('{username}', '{password}', '{pic}', 2, 1)";
                SqlCommand cmdUsername = new SqlCommand(queryUsername, conn);
                SqlDataReader readerusername = cmdUsername.ExecuteReader();
                if (readerusername.Read() == true)
                {
                    MessageBox.Show("Username already exist!");
                    return;
                }
                readerusername.Close();

                SqlCommand cmdCreate = new SqlCommand(createQuery, conn);
                int rowsAffected = cmdCreate.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Your account has been registered successfully!");
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
