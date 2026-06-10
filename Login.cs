using Retaurant_Reservation_System;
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

namespace Retaurant_Reservation_System
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        SqlConnection conn = new SqlConnection("Data Source=DESKTOP-3RIJ8S1;Initial Catalog=Restaurant_Reservation_DB;Integrated Security=True");
        string fname = string.Empty;
        string lname = string.Empty;
        string email = string.Empty;
        string role = string.Empty;
        string password = string.Empty;
        int contact;
        int id;

        

        int checkUser(string email)
        {
            conn.Open();
            string query = "SELECT COUNT(*) FROM Users WHERE Email = @Email";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Email", email);
            int v = (int)cmd.ExecuteScalar();
            conn.Close();
            return v;
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            if (txt_email.Text != "" && txt_password.Text != "")
            {
                int v = checkUser(txt_email.Text);
                if (v == 1)
                {
                    conn.Open();
                    string query = "SELECT Id, Fname, Lname, Password, Contact, Email, Role FROM Users WHERE Email = @Email AND Password = @Password";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Email", txt_email.Text);
                    cmd.Parameters.AddWithValue("@Password", txt_password.Text);
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        id = (int)reader["Id"];
                        fname = reader["Fname"].ToString();
                        lname = reader["Lname"].ToString();
                        password = reader["Password"].ToString();
                        contact = (int)reader["Contact"];
                        email = reader["Email"].ToString();
                        role = reader["Role"].ToString();

                        MessageBox.Show("Login successful " + role);

                        if (role == "user")
                        {
                            this.Hide();
                            Restaurant_Application r = new Restaurant_Application(fname, lname, password, email, contact, id);
                            r.Show();
                        }
                        else

                        {
                            this.Hide();
                            Admin_Form adminForm = new Admin_Form();
                            adminForm.Show();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Incorrect Password");
                    }
                    conn.Close();
                }
                else
                {
                    MessageBox.Show("There is no user with this email");
                }
            }
            else
            {
                MessageBox.Show("All fields must be filled");
            }
        }

        private void btn_register_Click(object sender, EventArgs e)
        {
            Register r = new Register();
            this.Hide();
            r.Show();
        }

        private void btn_logout_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}