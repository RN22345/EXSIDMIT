using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;
using System.Drawing.Text;

namespace EXSIDMIT
{
    public partial class form_login : Form
    {
        string connectionString = "Data Source=Exsidmit_SQLITE.db";
        SqlConnection connect = new SqlConnection("Data Source=DESKTOP-ESA53A6\\SQLEXPRESS;Initial Catalog=ExSidMit_DB;Integrated Security=True;Encrypt=False");
        public form_login()
        {
            InitializeComponent();
        }

        private void BT_login_Click(object sender, EventArgs e)
        {
            newalgo();
        }

        private void BT_register_Click(object sender, EventArgs e)
        {
            registerpage mForm = new registerpage();
            mForm.Show();
            this.Hide();
        }

        private void form_login_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
        private void oldalgo()
        {
            if (TB_Username.Text == "" || TB_Password.Text == "")
            {
                MessageBox.Show("Please fil all blank fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (connect.State != ConnectionState.Open)
                {
                    try
                    {
                        connect.Open();

                        String selectData = "SELECT * FROM login_credentials WHERE username = @username AND userpassword = @pass";
                        using (SqlCommand cmd = new SqlCommand(selectData, connect))
                        {
                            cmd.Parameters.AddWithValue("@username", TB_Username.Text);
                            cmd.Parameters.AddWithValue("@pass", TB_Password.Text);
                            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                            DataTable table = new DataTable();
                            adapter.Fill(table);

                            if (table.Rows.Count >= 1)
                            {
                                MessageBox.Show("Logged In successfully", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                mainform mForm = new mainform();
                                mForm.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Incorrect Username/Password", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error Connecting: " + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        connect.Close();
                    }
                }
            }
        }

        private void newalgo()
        {
            if (TB_Username.Text == "" || TB_Password.Text == "")
            {
                MessageBox.Show("Please fil all blank fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT COUNT(*) FROM admin WHERE username = @username AND userpassword = @password";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", TB_Username.Text);
                        command.Parameters.AddWithValue("@password", TB_Password.Text); // Consider hashing passwords in a real application

                        int userCount = Convert.ToInt32(command.ExecuteScalar());

                        if (userCount > 0)
                        {
                            Key.KeyID = TB_Username.Text;
                            insertadmininfo();
                            MessageBox.Show("Logged In As Admin", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            adminform mForm = new adminform();
                            mForm.Show();
                            this.Hide();
                        }
                        else
                        {
                            newalgo2();
                        }
                    }
                }
            }
        }
        private void newalgo2()
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM student WHERE username = @username AND userpassword = @password";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", TB_Username.Text);
                    command.Parameters.AddWithValue("@password", TB_Password.Text); // Consider hashing passwords in a real application
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Key.KeyID = TB_Username.Text;
                            insertuserinfo();
                            MessageBox.Show("Logged In successfully", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            mainform mForm = new mainform();
                            mForm.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Incorrect Username/Password", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }
        private void insertuserinfo()
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT * FROM student WHERE username = '" + Key.KeyID + "'"; // Example query
                using (var command = new SQLiteCommand(query, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read()) // Check if there's a row to read
                        {
                            CurrentUser.UserId = reader["student_id"].ToString();
                            CurrentUser.Username = reader["username"].ToString();
                            CurrentUser.Password = reader["userpassword"].ToString();
                            CurrentUser.Course = reader["course"].ToString();
                            CurrentUser.YearLevel = reader["yearlevel"].ToString();
                            CurrentUser.Age = reader["age"].ToString();
                            CurrentUser.sex = reader["sex"].ToString();// Get string from the first column (index 0)
                                                                    // Get integer from the second column (index 1)
                                                                 // Alternatively, by column name:
                                                                 // retrievedName = reader["Name"].ToString();
                                                                 // retrievedAge = Convert.ToInt32(reader["Age"]);
                        }
                    }
                }
            }
            
        }
        private void insertadmininfo()
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT * FROM admin WHERE username = " + Key.KeyID; // Example query
                using (var command = new SQLiteCommand(query, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read()) // Check if there's a row to read
                        {
                            CurrentAdmin.AdminId = reader["admin_id"].ToString();
                            CurrentAdmin.Username = reader["username"].ToString();
                            CurrentAdmin.Password = reader["userpassword"].ToString();// Get string from the first column (index 0)
                                                                  // Get integer from the second column (index 1)
                                                                  // Alternatively, by column name:
                                                                  // retrievedName = reader["Name"].ToString();
                                                                  // retrievedAge = Convert.ToInt32(reader["Age"]);
                        }
                    }
                }
            }
        }
    }
}

        