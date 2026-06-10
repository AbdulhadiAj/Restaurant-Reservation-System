using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

namespace Retaurant_Reservation_System
{
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
        }

        SqlConnection conn = new SqlConnection("Data Source=DESKTOP-3RIJ8S1;Initial Catalog=Restaurant_Reservation_DB;Integrated Security=True");
        string fname = string.Empty;
        string password = string.Empty;
        string lname = string.Empty;
        string email = string.Empty;
        int contact;
        int id;

        private void button1_Click(object sender, EventArgs e)
        {
            Login l = new Login();
            this.Hide();
            l.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(txt_firstName.Text != "" && txt_lastName.Text != "" && txt_username.Text != "" && txt_password.Text != "" && txt_contact.Text != "" && txt_email.Text != "")
            {
                int v = checkUser(txt_email.Text);
                if (v == 0)
                {
                    conn.Open();

                    fname = txt_firstName.Text;
                    lname = txt_lastName.Text;
                    password = txt_password.Text;
                    contact = Convert.ToInt32(txt_contact.Text);
                    email = txt_email.Text;
                    if (CheckEmail(email))
                    {
                        string query = "insert into users values ('" + fname + "', '" + lname + "', '" + txt_username.Text + "', '" + password + "', " + contact + ", '" + email + "', " + "'user' )";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("registered successfully");

                        query = "select id from users where email = '" + email + "'";
                        cmd = new SqlCommand(query, conn);
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            id = reader.GetInt32(0);
                            this.Hide();
                            Restaurant_Application r = new Restaurant_Application(fname, lname, password, email, contact, id);
                            r.Show();
                        }
                    }
                    else
                    {
                        MessageBox.Show("this email is not valid");
                    }
                    conn.Close();
                }
                else
                {
                    MessageBox.Show("this email already exists");
                }
            } else
            {
                MessageBox.Show("all fields must be filled");
            }

        }

        int checkUser(string email)
        {
            conn.Open();
            string query = "SELECT count(*) FROM Users WHERE email = '" + email +"'";
            SqlCommand command = new SqlCommand(query, conn);
            int v = (int)command.ExecuteScalar();
            conn.Close();
            return v;
        }

        public static bool CheckEmail(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return false;
            }

            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, emailPattern);
        }

        private void btn_logout_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
