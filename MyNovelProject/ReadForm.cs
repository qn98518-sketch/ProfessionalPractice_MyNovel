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
    public partial class ReadForm : Form
    {
        int checkClose = 0;
        string getID = "";
        public ReadForm(string id)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            getID = id;
            rtxtRead.Enabled = false;
        }

        string connectionString = @"Server=localhost\SQLEXPRESS;Database=MyNovel;Trusted_Connection=True;TrustServerCertificate=True;";

        private void ReadForm_Load(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string loadQuery = "select * from novel where novel_id = @id";
                SqlCommand cmd = new SqlCommand(loadQuery, conn);
                cmd.Parameters.AddWithValue("@id", getID);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    rtxtRead.Text = reader.GetString("novel_content");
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
            LoginStatus.currentScreen = "NovelDetail";
            this.Close();
        }

        private void ReadForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (checkClose == 0)
            {
                LoginStatus.xClick = true;
            }
        }
    }
}
