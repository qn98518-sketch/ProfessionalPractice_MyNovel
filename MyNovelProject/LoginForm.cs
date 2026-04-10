using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace MyNovelProject
{
    public partial class LoginForm : Form
    {
        int checkClose = 0;
        public static string id = "";
        public LoginForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        string connectionString = @"Server=localhost\SQLEXPRESS;Database=MyNovel;Trusted_Connection=True;TrustServerCertificate=True;";

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (checkClose == 0)
            {
                LoginStatus.xClick = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            checkClose = 1;
            LoginStatus.currentScreen = "default";
            this.Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if(txtUsername.Text == "")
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
                conn.Open();
                string username = txtUsername.Text;
                string password = txtPassword.Text;
                string query = $"select * from account where account_username = '{username}' and account_password = '{password}' and account_status = 1";
                string queryUsername = $"select * from account where account_username = '{username}'";
                string queryStatus = $"select * from account where account_username = '{username}' and account_status = 1";

                SqlCommand cmdUsername = new SqlCommand(queryUsername, conn);
                SqlDataReader readerusername = cmdUsername.ExecuteReader();
                if (readerusername.Read() == false)
                {
                    MessageBox.Show("Username does not exist!");
                    return;
                }
                readerusername.Close();

                SqlCommand cmdStatus = new SqlCommand(queryStatus, conn);
                SqlDataReader statusReader = cmdStatus.ExecuteReader();
                if (statusReader.Read() == false)
                {
                    MessageBox.Show("Account has been locked!");
                    return;
                }
                statusReader.Close();

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                
                if (reader.Read() == true)
                {
                    checkClose = 1;
                    MessageBox.Show("Login sucessfully!");
                    reader.Close();
                    string checkRoleQuery = "select * from account where account_username = @username";
                    SqlCommand cmdCheckRole = new SqlCommand(checkRoleQuery, conn);
                    cmdCheckRole.Parameters.AddWithValue("@username",username);
                    SqlDataReader readerCheckRole = cmdCheckRole.ExecuteReader();
                    if(readerCheckRole.Read() == true)
                    {
                        int role = readerCheckRole.GetInt32("account_role");
                        id = Convert.ToString(readerCheckRole.GetGuid("account_id"));
                        if (role == 1)
                        {
                            
                        }
                        else if (role == 2)
                        {
                            LoginStatus.currentScreen = "UserForm";
                            this.Close();
                        }
                        else
                        {

                        }
                    }
                }
                else
                {
                    MessageBox.Show("Wrong password!");
                    return;
                }
            }
            catch (Exception ex) 
            {
                throw;
            }
        }
    }
}
