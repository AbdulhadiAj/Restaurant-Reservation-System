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

namespace Retaurant_Reservation_System
{
    public partial class Restaurant_Application : Form
    {
        string fname = string.Empty;
        string password = string.Empty;
        string lname = string.Empty;
        string email = string.Empty;
        int contact;
        int id;
        public Restaurant_Application(string fname, string lname, string password, string email, int contact, int id)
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

        private void Restaurant_Application_Load(object sender, EventArgs e)
        {
            conn.Open();
            string query = "Select name, description, status, price from Tables";
            SqlCommand cmd = new SqlCommand(query, conn);
            reader = cmd.ExecuteReader();
            ListViewItem itm;
            while (reader.Read())
            {
                itm = new ListViewItem(reader.GetString(0));
                itm.SubItems.Add(reader.GetString(1));
                itm.SubItems.Add(reader.GetString(2));
                itm.SubItems.Add(reader.GetDouble(3).ToString());
                listView1.Items.Add(itm);
            }
            reader.Close();
            conn.Close();

            dtp_schedule.Value = DateTime.Now;

            query = "select * from Tables where status = 'available'";
            cmd = new SqlCommand(query, conn);
            DataTable dt_tables = new DataTable();
            conn.Open();
            reader = cmd.ExecuteReader();
            dt_tables.Load(reader);
            reader.Close();
            cb_table.DataSource = dt_tables;
            cb_table.DisplayMember = "name";
            cb_table.ValueMember = "id";
            conn.Close();

            label1.Text = "Welcome " + fname + " " + lname;
            txt_fullName.Text = fname + " " + lname;
            txt_contact.Text = contact.ToString();
            txt_email.Text = email;

            LoadReservations();
        }

        private void btn_reserve_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage_reserve;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (cb_table.SelectedIndex != -1)
            {
                conn.Open();
                string query = "insert into reservations values(" + (int)cb_table.SelectedValue + ", " + id + ", '" + dtp_schedule.Value + "')";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();
                query = "update tables set status='unavailable' where Id = " + (int)cb_table.SelectedValue;
                cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Reservation added successfully");

                listView1.Items.Clear();
                Restaurant_Application_Load(sender, e);
            }
            else
            {
                MessageBox.Show("All fields must be filled");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage_tableList;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Takeout t = new Takeout(fname, lname, password, email, contact, id);
            t.Show();
        }

        private void LoadReservations()
        {
            listView_reservations.Items.Clear();
            conn.Open();
            string query = "SELECT t.name, r.schedule FROM reservations r INNER JOIN tables t ON r.Table_Id = t.Id WHERE r.User_Id = @UserId";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@UserId", id);
            SqlDataReader reader = cmd.ExecuteReader();
            ListViewItem itm;
            while (reader.Read())
            {
                itm = new ListViewItem(reader.GetString(0));
                itm.SubItems.Add(reader.GetString(1));
                listView_reservations.Items.Add(itm);
            }
            reader.Close();
            conn.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login l = new Login();
            l.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
