using Microsoft.Data.SqlClient;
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
    public partial class NovelDetail : Form
    {
        int checkClose = 0;
        string getID = "";
        public static string novelID = "";
        public NovelDetail(string id)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            getID = id;
        }

        string connectionString = @"Server=localhost\SQLEXPRESS;Database=MyNovel;Trusted_Connection=True;TrustServerCertificate=True;";

        private void btnRead_Click(object sender, EventArgs e)
        {
            checkClose = 1;
            LoginStatus.currentScreen = "ReadForm";
            this.Close();
        }

        private void NovelDetail_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (checkClose == 0)
            {
                LoginStatus.xClick = true;
            }
        }

        private void NovelDetail_Load(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string loadQuery = "select * from novel where novel_id = @id";
                SqlCommand cmd = new SqlCommand(loadQuery, conn);
                cmd.Parameters.AddWithValue("@id", Guid.Parse(getID));
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    lblName.Text = reader.GetString("novel_name");
                    int gerne = reader.GetInt32("novel_genre");
                    switch (gerne)
                    {
                        case 1:
                            lblGerne.Text = "Romance";
                            break;
                        case 2:
                            lblGerne.Text = "Commedy";
                            break;
                        case 3:
                            lblGerne.Text = "Horror";
                            break;
                    }
                    int status = reader.GetInt32("novel_status");
                    switch (status)
                    {
                        case 1:
                            lblStatus.Text = "On going";
                            break;
                        case 2:
                            lblStatus.Text = "Finished";
                            break;
                    }
                    if (reader.IsDBNull(reader.GetOrdinal("novel_part")))
                    {
                        lblPart.Text = "One shot";
                    }
                    else
                    {
                        lblPart.Text = reader.GetInt32(reader.GetOrdinal("novel_part")).ToString();
                    }
                    lblCreatedAt.Text = Convert.ToString(reader.GetDateTime("created_at"));
                    string url = reader.GetString("novel_cover");
                    pbAvatar.Image = Image.FromFile(url);
                    Guid getAuthor = reader.GetGuid("novel_account");
                    novelID = Convert.ToString(reader.GetGuid("novel_id"));
                    reader.Close();

                    string getAuthorQuery = "select account_username from account where account_id = @id";
                    SqlCommand sqlCommand = new SqlCommand(getAuthorQuery, conn);
                    sqlCommand.Parameters.AddWithValue("@id", getAuthor);
                    SqlDataReader reader2 = sqlCommand.ExecuteReader();
                    if (reader2.Read())
                    {
                        lblAuthor.Text = reader2.GetString("account_username");
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            checkClose = 1;
            LoginStatus.currentScreen = "UserForm";
            this.Close();
        }
    }
}
