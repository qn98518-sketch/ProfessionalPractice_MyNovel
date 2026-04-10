using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyNovelProject
{
    public partial class btnTrans : Form
    {
        int checkClose = 0;
        public static string compareID = "";
        int pageSize = 6;
        int currentPage = 1;
        int currentPageSearch = 1;
        public static string idNovel = "";
        string url = "";
        public btnTrans(string id)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            txtId.Enabled = false;
            compareID = id;
            lblPage.Text = $"Page {currentPage}";
            cmbSort.Items.AddRange(new string[] { "Name", "Genre", "Status" });
            cmbSort.SelectedIndex = 0;
            cmbSort.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.AddRange(new string[] { "On going", "Finished" });
            cmbStatus.SelectedIndex = 0;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Visible = false;
            cmbGenre.Items.AddRange(new string[] { "Romance", "Comedy", "Horror" });
            cmbGenre.SelectedIndex = 0;
            cmbGenre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGenre.Visible = false;
            btnBackSearch.Visible = false;
            btnNextSearch.Visible = false;
        }

        string connectionString = @"Server=localhost\SQLEXPRESS;Database=MyNovel;Trusted_Connection=True;TrustServerCertificate=True;";

        DataTable GetNovelPage()
        {
            int offset = (currentPage - 1) * pageSize;

            string query = @"
        SELECT *
        FROM novel
        ORDER BY novel_name
        OFFSET @Offset ROWS
        FETCH NEXT @PageSize ROWS ONLY;
    ";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Offset", offset);
                cmd.Parameters.AddWithValue("@PageSize", pageSize);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }

        Panel CreateNovelCard(string name, string imagePath, Guid novelId)
        {
            Panel card = new Panel();
            card.Width = 180;
            card.Height = 260;
            card.BorderStyle = BorderStyle.FixedSingle;
            card.Margin = new Padding(10);

            PictureBox pic = new PictureBox();
            pic.Width = 160;
            pic.Height = 180;
            pic.Top = 10;
            pic.Left = 10;
            pic.SizeMode = PictureBoxSizeMode.Zoom;
            pic.Cursor = Cursors.Hand;//Co the click

            if (File.Exists(imagePath))
                pic.Image = Image.FromFile(imagePath);

            Label lblName = new Label();
            lblName.Text = name;
            lblName.Top = 200;
            lblName.Left = 10;
            lblName.Width = 160;
            lblName.Height = 40;
            lblName.TextAlign = ContentAlignment.MiddleCenter;
            lblName.Cursor = Cursors.Hand;

            pic.Tag = novelId;
            lblName.Tag = novelId;
            card.Tag = novelId;

            //pic.Click += (s, e) => check();//Gan event
            //lblName.Click += (s, e) => check();

            pic.Click += check;
            lblName.Click += check;
            card.Click += check;

            card.Controls.Add(pic);
            card.Controls.Add(lblName);

            return card;
        }

        void LoadNovelCards()
        {
            flpNovel.Controls.Clear();

            DataTable dt = GetNovelPage();

            foreach (DataRow row in dt.Rows)
            {
                string name = row["novel_name"].ToString();
                string cover = row["novel_cover"].ToString();
                Guid novelId = (Guid)row["novel_id"];

                Panel card = CreateNovelCard(name, cover, novelId);
                flpNovel.Controls.Add(card);
            }
        }

        private void check(object sender, EventArgs e)
        {
            Guid novelId = (Guid)((Control)sender).Tag;
            idNovel = Convert.ToString(novelId);
            checkClose = 1;
            LoginStatus.currentScreen = "NovelDetail";
            this.Close();
        }

        private void UserForm_Load(object sender, EventArgs e)
        {
            LoadNovelCards();
            load();
        }

        private void load()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string getAllQuery = "select * from account where account_id = @id";
                SqlCommand cmdGetAll = new SqlCommand(getAllQuery, conn);
                cmdGetAll.Parameters.AddWithValue("@id", compareID);
                SqlDataReader reader = cmdGetAll.ExecuteReader();

                if (reader.Read())
                {
                    txtUsername.Text = reader.GetString("account_username");
                    txtPassword.Text = reader.GetString("account_password");
                    txtId.Text = compareID;
                    //if (!reader.IsDBNull(reader.GetOrdinal("account_avatar"))||reader.GetString("account_avatar")=="")
                    //{
                    //    pbAvatar.Image = Image.FromFile(reader.GetString("account_avatar"));
                    //}
                    if (!reader.IsDBNull(reader.GetOrdinal("account_avatar")))
                    {
                        string path = reader.GetString(reader.GetOrdinal("account_avatar"));

                        if (!string.IsNullOrWhiteSpace(path))
                        {
                            pbAvatar.Image = Image.FromFile(path);
                            url = path;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void UserForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (checkClose == 0)
            {
                LoginStatus.xClick = true;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                lblPage.Text = $"Page {currentPage}";
                LoadNovelCards();
            }
        }

        DataTable SearchGetNovelPage()
        {
            int offset = (currentPageSearch - 1) * pageSize;

            string search = txtSearch.Text;
            int status = 1;
            if (cmbStatus.SelectedItem + "" == "On going")
            {
                status = 0;
            }
            else
            {
                status = 1;
            }
            int gerne = 0;
            switch (cmbGenre.SelectedIndex)
            {
                case 0:
                    gerne = 1; break;
                case 1:
                    gerne = 2; break;
                case 2:
                    gerne = 3; break;
            }
            string sort = cmbSort.SelectedItem + "";

            string query = @"
        SELECT *
        FROM novel
        ORDER BY novel_name
        OFFSET @Offset ROWS
        FETCH NEXT @PageSize ROWS ONLY;
    ";
            switch (sort)
            {
                case "Name":
                    query = @"
        SELECT *
        FROM novel
        where novel_name = @search
        ORDER BY novel_name
        OFFSET @Offset ROWS
        FETCH NEXT @PageSize ROWS ONLY;
    ";
                    break;
                case "Status":
                    query = @"
        SELECT *
        FROM novel
        where novel_status = @status
        ORDER BY novel_name
        OFFSET @Offset ROWS
        FETCH NEXT @PageSize ROWS ONLY;
    ";
                    break;
                case "Genre":
                    query = @"
        SELECT *
        FROM novel
        where novel_genre = @search1
        ORDER BY novel_name
        OFFSET @Offset ROWS
        FETCH NEXT @PageSize ROWS ONLY;
    ";
                    break;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Offset", offset);
                cmd.Parameters.AddWithValue("@search", search);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@search1", gerne);
                cmd.Parameters.AddWithValue("@PageSize", pageSize);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }

        void SearchLoadNovelCards()
        {
            flpNovel.Controls.Clear();

            DataTable dt = SearchGetNovelPage();

            foreach (DataRow row in dt.Rows)
            {
                string name = row["novel_name"].ToString();
                string cover = row["novel_cover"].ToString();
                Guid novelId = (Guid)row["novel_id"];

                Panel card = CreateNovelCard(name, cover, novelId);
                flpNovel.Controls.Add(card);
            }
        }

        private void btnBackSearch_Click(object sender, EventArgs e)
        {
            if (currentPageSearch > 1)
            {
                currentPageSearch--;
                lblPage.Text = $"Page {currentPageSearch}";
                SearchLoadNovelCards();
            }
        }


        private void cmbSort_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cmbSort.SelectedItem + "" == "Name")
            {
                txtSearch.Visible = true;
                cmbStatus.Visible = false;
                cmbGenre.Visible = false;
            }
            else if (cmbSort.SelectedItem + "" == "Status")
            {
                txtSearch.Visible = false;
                cmbStatus.Visible = true;
                cmbGenre.Visible = false;
            }
            else
            {
                txtSearch.Visible = false;
                cmbStatus.Visible = false;
                cmbGenre.Visible = true;
            }
        }

        private void btnNextSearch_Click_1(object sender, EventArgs e)
        {
            currentPageSearch++;
            lblPage.Text = $"Page {currentPageSearch}";
            SearchLoadNovelCards();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show($"Are you sure that you wanna logout?",
                                "Confirmation",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                checkClose = 1;
                LoginStatus.currentScreen = "LoginRequire";
                this.Close();
            }
        }

        private void btnLock_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show($"Are you sure that you wanna lock your account?",
                                "Confirmation",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                SqlConnection conn = new SqlConnection(connectionString);
                try
                {
                    conn.Open();
                    string query = "update account set account_status = 0 where account_id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", compareID);
                    int row = cmd.ExecuteNonQuery();
                    if (row > 0)
                    {
                        MessageBox.Show("Your account has been locked!");
                        checkClose = 1;
                        LoginStatus.currentScreen = "LoginRequire";
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "")
            {
                MessageBox.Show("Username must be filled!");
                return;
            }
            if (txtUsername.Text == "")
            {
                MessageBox.Show("Password must be filled!");
                return;
            }
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string checkStill = "select account_username from account where account_id = @id";
                SqlCommand stillCmd = new SqlCommand(checkStill, conn);
                stillCmd.Parameters.AddWithValue("@id", Guid.Parse(compareID));
                SqlDataReader reader2 = stillCmd.ExecuteReader();
                if (reader2.Read())
                {
                    string username = reader2["account_username"].ToString();
                    reader2.Close();
                    string updateQuery = "update account set account_username = @username, account_password = @password, account_avatar = @avatar where account_id = @id";
                    string checkUsernameQuery = "select * from account where account_username = @username";
                    SqlCommand checkCmd = new SqlCommand(checkUsernameQuery, conn);
                    checkCmd.Parameters.AddWithValue("@username", txtUsername.Text);
                    SqlDataReader reader = checkCmd.ExecuteReader();
                    if (txtUsername.Text != username)
                    {
                        if (reader.Read())
                        {
                            MessageBox.Show("Username already existed!");
                            return;
                        }
                    }

                    reader.Close();
                    SqlCommand cmd = new SqlCommand(updateQuery, conn);
                    cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text);
                    cmd.Parameters.AddWithValue("@id", txtId.Text);
                    cmd.Parameters.AddWithValue("@avatar", url);
                    int row = cmd.ExecuteNonQuery();
                    if (row > 0)
                    {
                        MessageBox.Show("Your account has been updated!");
                    }

                }

            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show($"Are you sure that you wanna delete your account?",
                                "Confirmation",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                SqlConnection conn = new SqlConnection(connectionString);
                try
                {
                    conn.Open();
                    string deleteConstrain = "update noval set novel_account = null where novel_account = @id";
                    SqlCommand cmd11 = new SqlCommand(deleteConstrain, conn);
                    cmd11.Parameters.AddWithValue("@id", txtId.Text);
                    cmd11.ExecuteNonQuery();

                    string deleteQuery = "delete account where account_id = @id";
                    SqlCommand cmd = new SqlCommand(deleteQuery, conn);
                    cmd.Parameters.AddWithValue("@id", txtId.Text);
                    int row = cmd.ExecuteNonQuery();
                    if (row > 0)
                    {
                        MessageBox.Show("Your account has been deleted");
                        checkClose = 1;
                        LoginStatus.currentScreen = "LoginRequire";
                        this.Close();
                    }
                }
                catch (SqlException ex)
                {
                    throw;
                }
            }
        }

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

        private void btnConfirm_Click_1(object sender, EventArgs e)
        {
            if (cmbSort.SelectedItem + "" == "Name")
            {
                if (txtSearch.Text == "")
                {
                    MessageBox.Show("Search textbox must be filled!");
                    return;
                }
            }
            currentPageSearch = 1;
            lblPage.Text = "Page 1";
            btnNextSearch.Visible = true;
            btnBackSearch.Visible = true;
            SearchLoadNovelCards();
        }

        private void btnUndo_Click_1(object sender, EventArgs e)
        {
            currentPage = 1;
            lblPage.Text = "Page 1";
            LoadNovelCards();
            cmbSort.SelectedIndex = 0;
            txtSearch.Visible = true;
            cmbStatus.Visible = false;
            cmbGenre.Visible = false;
            txtSearch.Text = "";
            btnNextSearch.Visible = false;
            btnBackSearch.Visible = false;
            btnNext.Visible = true;
            btnBack.Visible = true;
            load();
        }

        private void btnNext_Click_1(object sender, EventArgs e)
        {
            currentPage++;
            lblPage.Text = $"Page {currentPage}";
            LoadNovelCards();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            checkClose = 1;
            LoginStatus.currentScreen = "MyNovelStudio";
            this.Close();
        }
    }

}
