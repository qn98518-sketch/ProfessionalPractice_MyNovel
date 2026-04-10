using System.Data;
using Microsoft.Data.SqlClient;


namespace MyNovelProject
{
    public partial class Form1 : Form
    {
        int pageSize = 6;
        int currentPage = 1;
        int checkClose = 0;
        int currentPageSearch = 1;

        string connectionString = @"Server=localhost\SQLEXPRESS;Database=MyNovel;Trusted_Connection=True;TrustServerCertificate=True;";
        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            lblPage.Text = $"Page {currentPage}";
            cmbSort.Items.AddRange(new string[] { "Name", "Genre", "Status" });
            cmbSort.SelectedIndex = 0;
            cmbSort.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.AddRange(new string[] { "On going", "Finished" });
            cmbStatus.SelectedIndex = 0;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Visible = false;
            cmbGenre.Items.AddRange(new string[] { "Romance", "Comedy", "Horror"});
            cmbGenre.SelectedIndex = 0;
            cmbGenre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGenre.Visible = false;
            btnBackSearch.Visible = false;
            btnNextSearch.Visible = false;
        }

        DataTable GetNovelPage()
        {
            int offset = (currentPage - 1) * pageSize;

            string query = @"
        SELECT novel_name, novel_cover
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

        Panel CreateNovelCard(string name, string imagePath)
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

            pic.Click += (s, e) => check();//Gan event
            lblName.Click += (s, e) => check();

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

                Panel card = CreateNovelCard(name, cover);
                flpNovel.Controls.Add(card);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadNovelCards();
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

        private void btnNext_Click(object sender, EventArgs e)
        {
            currentPage++;
            lblPage.Text = $"Page {currentPage}";
            LoadNovelCards();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void check()
        {
            if (LoginStatus.currentScreen == "default")
            {
                checkClose = 1;
                LoginStatus.currentScreen = "LoginRequire";
                this.Close();
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (checkClose == 0)
            {
                LoginStatus.xClick = true;
            }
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
        SELECT novel_name, novel_cover
        FROM novel
        ORDER BY novel_name
        OFFSET @Offset ROWS
        FETCH NEXT @PageSize ROWS ONLY;
    ";
            switch (sort)
            {
                case "Name":
                    query = @"
        SELECT novel_name, novel_cover
        FROM novel
        where novel_name = @search
        ORDER BY novel_name
        OFFSET @Offset ROWS
        FETCH NEXT @PageSize ROWS ONLY;
    ";
                    break;
                case "Status":
                    query = @"
        SELECT novel_name, novel_cover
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
                cmd.Parameters.AddWithValue("@search", search);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@search1", gerne);
                cmd.Parameters.AddWithValue("@Offset", offset);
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

                Panel card = CreateNovelCard(name, cover);
                flpNovel.Controls.Add(card);
            }
        }
        private void btnConfirm_Click(object sender, EventArgs e)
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
            //SqlConnection conn = new SqlConnection(connectionString);
            //try
            //{
            //    conn.Open();
            //    string search = txtSearch.Text;
            //    string sort = cmbSort.SelectedItem + "";
            //    string searchQuery = $"select * from"
            //}
            //catch (Exception ex)
            //{
            //    throw;
            //}
        }

        private void cmbSort_SelectedIndexChanged(object sender, EventArgs e)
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

        private void btnBackSearch_Click(object sender, EventArgs e)
        {
            if (currentPageSearch > 1)
            {
                currentPageSearch--;
                lblPage.Text = $"Page {currentPageSearch}";
                SearchLoadNovelCards();
            }
        }

        private void btnNextSearch_Click(object sender, EventArgs e)
        {
            currentPageSearch++;
            lblPage.Text = $"Page {currentPageSearch}";
            SearchLoadNovelCards();
        }

        private void btnUndo_Click(object sender, EventArgs e)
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
        }
    }
}
