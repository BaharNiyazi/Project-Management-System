
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ProjectManagement2
{
    public partial class Form1 : Form
    {
        private TextBox txtFullName;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private ComboBox cmbRole;
        private DataGridView dataGridView1;

        private int selectedUserID = -1;

        private Color purple = Color.FromArgb(126, 87, 194);
        private Color lightPurple = Color.FromArgb(245, 240, 250);

        public Form1()
        {
            InitializeComponent();

            CreateUI();
            LoadUsers();
            ClearFields();
        }

        private void CreateUI()
        {
            Text = "Project Management System";
            Size = new Size(1050, 780);
            MinimumSize = new Size(1050, 780);
            StartPosition = FormStartPosition.CenterScreen;

            FormBorderStyle = FormBorderStyle.Sizable;
            ControlBox = true;
            MinimizeBox = true;
            MaximizeBox = true;

            BackColor = Color.FromArgb(248, 246, 252);

            Panel header = new Panel();
            header.Size = new Size(1050, 125);
            header.Location = new Point(0, 0);
            header.BackColor = purple;
            Controls.Add(header);

            Label title = new Label();
            title.Text = "PROJECT MANAGEMENT SYSTEM";
            title.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            title.ForeColor = Color.White;
            title.Location = new Point(30, 30);
            title.AutoSize = true;
            header.Controls.Add(title);

            Label subtitle = new Label();
            subtitle.Text = "USER MANAGEMENT";
            subtitle.Font = new Font("Segoe UI", 10);
            subtitle.ForeColor = Color.WhiteSmoke;
            subtitle.Location = new Point(35, 75);
            subtitle.AutoSize = true;
            header.Controls.Add(subtitle);

            Panel formPanel = new Panel();
            formPanel.Location = new Point(30, 150);
            formPanel.Size = new Size(970, 230);
            formPanel.BackColor = Color.White;
            Controls.Add(formPanel);

            txtFullName = CreateTextBox(formPanel, "Full Name", 30, 30);
            txtUsername = CreateTextBox(formPanel, "Username", 510, 30);
            txtPassword = CreateTextBox(formPanel, "Password", 30, 120);

            txtPassword.UseSystemPasswordChar = true;

            Label lblRole = new Label();
            lblRole.Text = "Role";
            lblRole.Location = new Point(510, 120);
            lblRole.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblRole.AutoSize = true;
            formPanel.Controls.Add(lblRole);

            cmbRole = new ComboBox();
            cmbRole.Location = new Point(510, 150);
            cmbRole.Size = new Size(410, 35);
            cmbRole.Font = new Font("Segoe UI", 11);
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbRole.Items.AddRange(new object[]
            {
                "Admin", "Manager", "User"
            });

            cmbRole.SelectedIndex = -1;
            formPanel.Controls.Add(cmbRole);

            CreateButton("ADD", 30, 405,
                Color.FromArgb(46, 160, 100), btnAdd_Click);

            CreateButton("UPDATE", 270, 405,
                Color.FromArgb(55, 125, 210), btnUpdate_Click);

            CreateButton("DELETE", 510, 405,
                Color.FromArgb(220, 75, 90), btnDelete_Click);

            CreateButton("SEARCH", 750, 405,
                Color.FromArgb(235, 145, 45), btnSearch_Click);

            dataGridView1 = new DataGridView();

            dataGridView1.Location = new Point(30, 475);
            dataGridView1.Size = new Size(970, 235);

            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;

            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.RowHeadersVisible = false;

            dataGridView1.EnableHeadersVisualStyles = false;

            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = purple;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dataGridView1.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dataGridView1.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            dataGridView1.DefaultCellStyle.BackColor = Color.White;

            dataGridView1.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(220, 205, 240);

            dataGridView1.DefaultCellStyle.SelectionForeColor =
                Color.Black;

            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor =
                lightPurple;

            dataGridView1.SelectionChanged +=
                dataGridView1_SelectionChanged;

            Controls.Add(dataGridView1);
        }

        private TextBox CreateTextBox(
            Control parent, string title, int x, int y)
        {
            Label lbl = new Label();

            lbl.Text = title;
            lbl.Location = new Point(x, y);
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            parent.Controls.Add(lbl);

            TextBox txt = new TextBox();

            txt.Location = new Point(x, y + 30);
            txt.Size = new Size(410, 32);
            txt.Font = new Font("Segoe UI", 11);

            parent.Controls.Add(txt);

            return txt;
        }

        private void CreateButton(
            string title, int x, int y,
            Color color, EventHandler action)
        {
            Button btn = new Button();

            btn.Text = title;
            btn.Location = new Point(x, y);
            btn.Size = new Size(220, 48);

            btn.BackColor = color;
            btn.ForeColor = Color.White;

            btn.UseVisualStyleBackColor = false;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;

            btn.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;

            btn.Click += action;

            Controls.Add(btn);
        }

        private void LoadUsers()
        {
            try
            {
                dataGridView1.SelectionChanged -=
                    dataGridView1_SelectionChanged;

                using (SqlConnection con = Class1.GetConnection())
                {
                    con.Open();

                    string query = @"
                        SELECT UserID, FullName, Username, Role, Password
                        FROM Users";

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(query, con);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dataGridView1.DataSource = table;
                }

                dataGridView1.ClearSelection();
                selectedUserID = -1;
            }
            catch
            {
                // No message
            }
            finally
            {
                dataGridView1.SelectionChanged +=
                    dataGridView1_SelectionChanged;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                cmbRole.SelectedIndex == -1)
                return;

            try
            {
                using (SqlConnection con = Class1.GetConnection())
                {
                    con.Open();

                    string query = @"
                        INSERT INTO Users
                        (FullName, Username, Role, Password)
                        VALUES
                        (@name, @username, @role, @password)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@name", txtFullName.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@username", txtUsername.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@role", cmbRole.Text);

                        cmd.Parameters.AddWithValue(
                            "@password", txtPassword.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                LoadUsers();
                ClearFields();
            }
            catch
            {
                // No message
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedUserID == -1)
                return;

            try
            {
                using (SqlConnection con = Class1.GetConnection())
                {
                    con.Open();

                    string query = @"
                        UPDATE Users SET
                        FullName = @name,
                        Username = @username,
                        Role = @role,
                        Password = @password
                        WHERE UserID = @id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@name", txtFullName.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@username", txtUsername.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@role", cmbRole.Text);

                        cmd.Parameters.AddWithValue(
                            "@password", txtPassword.Text);

                        cmd.Parameters.AddWithValue(
                            "@id", selectedUserID);

                        if (cmd.ExecuteNonQuery() > 0)
                        {
                            LoadUsers();
                            ClearFields();
                        }
                    }
                }
            }
            catch
            {
                // No message
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedUserID == -1)
                return;

            int userID = selectedUserID;

            using (SqlConnection con = Class1.GetConnection())
            {
                con.Open();

                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        string deleteTasks = @"
                            DELETE FROM Tasks
                            WHERE ProjectID IN
                            (
                                SELECT ProjectID
                                FROM Projects
                                WHERE UserID = @id
                            )";

                        using (SqlCommand cmd = new SqlCommand(
                            deleteTasks, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", userID);
                            cmd.ExecuteNonQuery();
                        }

                        string deleteProjects = @"
                            DELETE FROM Projects
                            WHERE UserID = @id";

                        using (SqlCommand cmd = new SqlCommand(
                            deleteProjects, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", userID);
                            cmd.ExecuteNonQuery();
                        }

                        string deleteUser = @"
                            DELETE FROM Users
                            WHERE UserID = @id";

                        using (SqlCommand cmd = new SqlCommand(
                            deleteUser, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", userID);

                            if (cmd.ExecuteNonQuery() == 0)
                                throw new Exception("User not found");
                        }

                        transaction.Commit();

                        selectedUserID = -1;
                        LoadUsers();
                        ClearFields();
                    }
                    catch
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch
                        {
                            // Rollback failed
                        }
                    }
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string search = txtFullName.Text.Trim();

                using (SqlConnection con = Class1.GetConnection())
                {
                    con.Open();

                    string query = @"
                        SELECT UserID, FullName, Username, Role, Password
                        FROM Users
                        WHERE FullName LIKE @search
                        OR Username LIKE @search
                        OR Role LIKE @search";

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(query, con))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue(
                            "@search", "%" + search + "%");

                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        dataGridView1.DataSource = table;
                    }
                }

                selectedUserID = -1;
                dataGridView1.ClearSelection();
                ClearFields();
            }
            catch
            {
                // No message
            }
        }

        private void dataGridView1_SelectionChanged(
            object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null ||
                dataGridView1.CurrentRow.IsNewRow)
                return;

            DataGridViewRow row = dataGridView1.CurrentRow;

            if (row.Cells["UserID"].Value == null ||
                row.Cells["UserID"].Value == DBNull.Value)
                return;

            selectedUserID =
                Convert.ToInt32(row.Cells["UserID"].Value);

            txtFullName.Text =
                Convert.ToString(row.Cells["FullName"].Value);

            txtUsername.Text =
                Convert.ToString(row.Cells["Username"].Value);

            txtPassword.Text =
                Convert.ToString(row.Cells["Password"].Value);

            cmbRole.Text =
                Convert.ToString(row.Cells["Role"].Value);
        }

        private void ClearFields()
        {
            selectedUserID = -1;

            txtFullName.Clear();
            txtUsername.Clear();
            txtPassword.Clear();

            cmbRole.SelectedIndex = -1;

            if (dataGridView1 != null)
                dataGridView1.ClearSelection();
        }
    }
}
