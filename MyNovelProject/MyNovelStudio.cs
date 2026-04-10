using Microsoft.Data.SqlClient;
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

namespace MyNovelProject
{
    public partial class MyNovelStudio : Form
    {
        string id = "";
        int checkClose = 0;
        string url = "";
        public MyNovelStudio(string id)
        {
            InitializeComponent();
            this.id = id;
            this.StartPosition = FormStartPosition.CenterScreen;
            txtId.Enabled = false;
            cmbStatus.Items.AddRange(new string[] { "On going", "Finished" });
            cmbStatus.SelectedIndex = 0;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGenre.Items.AddRange(new string[] { "Romance", "Comedy", "Horror" });
            cmbGenre.SelectedIndex = 0;
            cmbGenre.DropDownStyle = ComboBoxStyle.DropDownList;
            loadList();

        }

        string connectionString = @"Server=localhost\SQLEXPRESS;Database=MyNovel;Trusted_Connection=True;TrustServerCertificate=True;";

        private void MyNovelStudio_Load(object sender, EventArgs e)
        {

        }

        private void loadList()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string getQuery = "select * from novel where novel_account = @id";
                SqlCommand cmd = new SqlCommand(getQuery, conn);
                cmd.Parameters.AddWithValue("@id", Guid.Parse(id));

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // Thêm cột mới kiểu string
                dt.Columns.Add("status_text", typeof(string));
                dt.Columns.Add("genre_text", typeof(string));

                foreach (DataRow row in dt.Rows)
                {
                    row["status_text"] = Convert.ToInt32(row["novel_status"]) switch
                    {
                        1 => "On going",
                        2 => "Finished",
                        _ => ""
                    };

                    row["genre_text"] = Convert.ToInt32(row["novel_genre"]) switch
                    {
                        1 => "Romance",
                        2 => "Comedy",
                        3 => "Horror",
                        _ => ""
                    };
                }

                // Ẩn cột gốc sau khi bind
                dtgData.DataSource = dt;
                dtgData.Columns["novel_status"].Visible = false;
                dtgData.Columns["novel_genre"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dtgData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = dtgData.CurrentCell.RowIndex;
            string idNovel = txtId.Text;
            if (index != -1)
            {
                idNovel = dtgData.Rows[index].Cells[0].Value.ToString();
            }
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string fillQuery = "select * from novel where novel_id = @id";
                SqlCommand cmd = new SqlCommand(fillQuery, conn);
                cmd.Parameters.AddWithValue("@id", Guid.Parse(idNovel));
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtId.Text = reader["novel_id"].ToString();
                    txtName.Text = reader["novel_name"].ToString();
                    int gerne = reader.GetInt32("novel_genre");
                    switch (gerne)
                    {
                        case 1:
                            cmbGenre.SelectedItem = "Romance";
                            break;
                        case 2:
                            cmbGenre.SelectedItem = "Commedy";
                            break;
                        case 3:
                            cmbGenre.SelectedItem = "Horror";
                            break;
                    }
                    int status = reader.GetInt32("novel_status");
                    switch (status)
                    {
                        case 1:
                            cmbStatus.Text = "On going";
                            break;
                        case 2:
                            cmbStatus.Text = "Finished";
                            break;
                    }
                    txtPart.Text = reader["novel_part"].ToString();
                    rtxtContent.Text = reader["novel_content"].ToString();
                    if (reader["novel_cover"].ToString() == "")
                    {
                        pbCover.Image = null;
                    }
                    else
                    {
                        if (!reader.IsDBNull(reader.GetOrdinal("novel_cover")))
                        {
                            //saveUrl = reader["avatar"].ToString();
                            pbCover.Image = Image.FromFile(reader["novel_cover"].ToString());
                        }
                        else
                        {
                            pbCover.Image = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtPart_TextChanged(object sender, EventArgs e)
        {
            try
            {
                int part = Convert.ToInt32(txtPart.Text);
                if (part < 0)
                {
                    txtPart.Text = string.Empty;
                }
            }
            catch
            {
                txtPart.Text = string.Empty;
            }
        }

        private void MyNovelStudio_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (checkClose == 0)
            {
                LoginStatus.xClick = true;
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
                pbCover.Image = Image.FromFile(imagePath);//In ra anh tu url
                url = imagePath;
            }
        }

        private void btnLock_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "")
            {
                MessageBox.Show("Novel name must be filled!");
                return;
            }
            if (txtPart.Text == "")
            {
                MessageBox.Show("Part must be filled!");
                return;
            }

            int status = cmbStatus.SelectedIndex == 0 ? 1 : 2;
            int genre = cmbGenre.SelectedIndex + 1;

            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string insertQuery = @"INSERT INTO novel (novel_id, novel_name, novel_status, novel_genre, novel_part, novel_content, novel_cover, novel_account, created_at)
                               VALUES (NEWID(), @name, @status, @genre, @part, @content, @cover, @account, GETDATE())";
                SqlCommand cmd = new SqlCommand(insertQuery, conn);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@genre", genre);
                cmd.Parameters.AddWithValue("@part", Convert.ToInt32(txtPart.Text));
                cmd.Parameters.AddWithValue("@content", rtxtContent.Text);
                cmd.Parameters.AddWithValue("@cover", url == "" ? (object)DBNull.Value : url);
                cmd.Parameters.AddWithValue("@account", Guid.Parse(id));

                int row = cmd.ExecuteNonQuery();
                if (row > 0)
                {
                    MessageBox.Show("Novel created successfully!");
                    //btnClear_Click(sender, e);
                    btnLogout_Click(sender, e);
                    loadList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "")
            {
                MessageBox.Show("Please select a novel to update!");
                return;
            }
            if (txtName.Text == "")
            {
                MessageBox.Show("Novel name must be filled!");
                return;
            }
            if (txtPart.Text == "")
            {
                MessageBox.Show("Part must be filled!");
                return;
            }

            int status = cmbStatus.SelectedIndex == 0 ? 1 : 2;
            int genre = cmbGenre.SelectedIndex + 1;

            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string updateQuery = @"UPDATE novel SET novel_name = @name, novel_status = @status, 
                               novel_genre = @genre, novel_part = @part, novel_content = @content,
                               novel_cover = @cover WHERE novel_id = @id";
                SqlCommand cmd = new SqlCommand(updateQuery, conn);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@genre", genre);
                cmd.Parameters.AddWithValue("@part", Convert.ToInt32(txtPart.Text));
                cmd.Parameters.AddWithValue("@content", rtxtContent.Text);
                cmd.Parameters.AddWithValue("@cover", url == "" ? (object)DBNull.Value : url);
                cmd.Parameters.AddWithValue("@id", Guid.Parse(txtId.Text));

                int row = cmd.ExecuteNonQuery();
                if (row > 0)
                {
                    MessageBox.Show("Novel updated successfully!");
                    loadList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "")
            {
                MessageBox.Show("Please select a novel to delete!");
                return;
            }

            var confirm = MessageBox.Show("Are you sure you want to delete this novel?",
                                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                SqlConnection conn = new SqlConnection(connectionString);
                try
                {
                    conn.Open();
                    string deleteQuery = "DELETE FROM novel WHERE novel_id = @id";
                    SqlCommand cmd = new SqlCommand(deleteQuery, conn);
                    cmd.Parameters.AddWithValue("@id", Guid.Parse(txtId.Text));

                    int row = cmd.ExecuteNonQuery();
                    if (row > 0)
                    {
                        MessageBox.Show("Novel deleted successfully!");
                        //btnClear_Click(sender, e);
                        btnLogout_Click(sender, e);
                        loadList();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            txtId.Text = "";
            txtName.Text = "";
            txtPart.Text = "";
            rtxtContent.Text = "";
            cmbStatus.SelectedIndex = 0;
            cmbGenre.SelectedIndex = 0;
            pbCover.Image = null;
            url = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            checkClose = 1;
            LoginStatus.currentScreen = "UserForm";
            this.Close();
        }
    }
}
