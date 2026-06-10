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
    public partial class Takeout : Form
    {
        string fname = string.Empty;
        string password = string.Empty;
        string lname = string.Empty;
        string email = string.Empty;
        int contact;
        int id;
        public Takeout(string fname, string lname, string password, string email, int contact, int id)
        {
            InitializeComponent();
            this.fname = fname;
            this.lname = lname;
            this.password = password;
            this.email = email;
            this.contact = contact;
            this.id = id;
        }

        SqlConnection conn = new SqlConnection("Data Source=DESKTOP-3RIJ8S1;Initial Catalog=Restaurant_Reservation_DB;Integrated Security=True");
        SqlDataReader reader = null;
        string query = null;
        SqlCommand cmd = null;

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Restaurant_Application r = new Restaurant_Application(fname, lname, password, email, contact, id);
            r.Show();
        }

        private void Takeout_Load(object sender, EventArgs e)
        {
            conn.Open();
            query = "select * from Menu Where type='Sandwich'";
            cmd = new SqlCommand(query, conn);
            reader = cmd.ExecuteReader();
            ListViewItem itm;
            while (reader.Read())
            {
                itm = new ListViewItem(reader.GetString(1));
                itm.SubItems.Add(reader.GetDouble(3).ToString());
                lst_sandwich.Items.Add(itm);
            }
            reader.Close();
            query = "select * from Menu Where type='Meal'";
            cmd = new SqlCommand(query, conn);
            reader = cmd.ExecuteReader();
            ListViewItem itm1;
            while (reader.Read())
            {
                itm1 = new ListViewItem(reader.GetString(1));
                itm1.SubItems.Add(reader.GetDouble(3).ToString());
                lst_meal.Items.Add(itm1);
            }
            reader.Close();
            query = "select * from Menu Where type='Drink'";
            cmd = new SqlCommand(query, conn);
            reader = cmd.ExecuteReader();
            ListViewItem itm2;
            while (reader.Read())
            {
                itm2 = new ListViewItem(reader.GetString(1));
                itm2.SubItems.Add(reader.GetDouble(3).ToString());
                lst_drink.Items.Add(itm2);
            }
            reader.Close();
            conn.Close();

            label1.Text = "Welcome " + fname + " " + lname;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage2;
            txt_fullName.Text = fname + " " + lname;
            txt_email.Text = email;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage3;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                int userId = this.id;
                double totalPrice = 0.0;
                foreach (ListViewItem item in lst_sandwich.CheckedItems)
                {
                    totalPrice += Convert.ToDouble(item.SubItems[1].Text);
                }
                foreach (ListViewItem item in lst_meal.CheckedItems)
                {
                    totalPrice += Convert.ToDouble(item.SubItems[1].Text);
                }
                foreach (ListViewItem item in lst_drink.CheckedItems)
                {
                    totalPrice += Convert.ToDouble(item.SubItems[1].Text);
                }
                string address = txt_address.Text;
                DateTime schedule = dtp_schedule.Value;
                using (SqlConnection conn = new SqlConnection("Data Source=DESKTOP-3RIJ8S1;Initial Catalog=Restaurant_Reservation_DB;Integrated Security=True"))
                {
                    conn.Open();
                    string query = "INSERT INTO Orders (User_id, Full_Price, Address, Schedule) VALUES (@UserId, @FullPrice, @Address, @Schedule)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserId", userId);
                        cmd.Parameters.AddWithValue("@FullPrice", totalPrice);
                        cmd.Parameters.AddWithValue("@Address", address);
                        cmd.Parameters.AddWithValue("@Schedule", schedule);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Order submitted successfully! \n The Total Price is : " + totalPrice);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login l = new Login();
            l.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
