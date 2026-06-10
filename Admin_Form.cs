using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Retaurant_Reservation_System
{
    public partial class Admin_Form : Form
    {
        private SqlConnection conn;

        public Admin_Form()
        {
            InitializeComponent();
            conn = new SqlConnection("Data Source=DESKTOP-3RIJ8S1;Initial Catalog=Restaurant_Reservation_DB;Integrated Security=True;Encrypt=false;");
        }

        private void Admin_Form_Load(object sender, EventArgs e)
        {
            LoadUsers();
            LoadTables();
            LoadMenu();
            LoadReservations();
            LoadOrders();
        }

        private void LoadUsers()
        {
            SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Users", conn);
            DataTable table = new DataTable();
            adapter.Fill(table);
            dataGridView_users.DataSource = table;
        }

        private void LoadTables()
        {
            SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Tables", conn);
            DataTable table = new DataTable();
            adapter.Fill(table);
            dataGridView_tables.DataSource = table;
        }

        private void LoadMenu()
        {
            SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Menu", conn);
            DataTable table = new DataTable();
            adapter.Fill(table);
            dataGridView_menu.DataSource = table;
        }

        private void LoadReservations()
        {
            SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Reservations", conn);
            DataTable table = new DataTable();
            adapter.Fill(table);
            dataGridView_reservations.DataSource = table;
        }

        private void LoadOrders()
        {
            SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Orders", conn);
            DataTable table = new DataTable();
            adapter.Fill(table);
            dataGridView_orders.DataSource = table;
        }

        private void button_deleteUser_Click(object sender, EventArgs e)
        {
            int userId = GetSelectedUserId();
            if (userId != -1)
            {
                DeleteUser(userId);
                MessageBox.Show("User deleted successfully.");
                LoadUsers();
            }
            else
            {
                MessageBox.Show("Please select a user to delete.");
            }
        }

        private void button_makeAdmin_Click(object sender, EventArgs e)
        {
            int userId = GetSelectedUserId();
            if (userId != -1)
            {
                MakeAdmin(userId);
                MessageBox.Show("User promoted to admin successfully.");
                LoadUsers();
            }
            else
            {
                MessageBox.Show("Please select a user to promote.");
            }
        }

        private void button_deleteTable_Click(object sender, EventArgs e)
        {
            int tableId = GetSelectedTableId();
            if (tableId != -1)
            {
                DeleteTable(tableId);
                MessageBox.Show("Table deleted successfully.");
                LoadTables();
            }
            else
            {
                MessageBox.Show("Please select a table to delete.");
            }
        }

        private void button_addTable_Click(object sender, EventArgs e)
        {
            string name = GetTableName();
            string description = GetTableDescription();
            string status = GetTableStatus();
            decimal price = GetTablePrice();

            AddTable(name, description, status, price);
            MessageBox.Show("Table added successfully.");
            LoadTables();
        }

        private void button_updateTable_Click(object sender, EventArgs e)
        {
            int tableId = GetSelectedTableId();
            string name = GetTableName();
            string description = GetTableDescription();
            string status = GetTableStatus();
            decimal price = GetTablePrice();

            if (tableId != -1)
            {
                UpdateTable(tableId, name, description, status, price);
                MessageBox.Show("Table updated successfully.");
                LoadTables();
            }
            else
            {
                MessageBox.Show("Please select a table to update.");
            }
        }

        private void button_deleteMenuItem_Click(object sender, EventArgs e)
        {
            int itemId = GetSelectedMenuItemId();
            if (itemId != -1)
            {
                DeleteMenuItem(itemId);
                MessageBox.Show("Menu item deleted successfully.");
                LoadMenu();
            }
            else
            {
                MessageBox.Show("Please select a menu item to delete.");
            }
        }

        private void button_addMenuItem_Click(object sender, EventArgs e)
        {
            string name = GetMenuItemName();
            string type = GetMenuItemType();
            decimal price = GetMenuItemPrice();

            AddMenuItem(name, type, price);
            MessageBox.Show("Menu item added successfully.");
            LoadMenu();
        }

        private void button_updateMenuItem_Click(object sender, EventArgs e)
        {
            int itemId = GetSelectedMenuItemId();
            string name = GetMenuItemName();
            string type = GetMenuItemType();
            decimal price = GetMenuItemPrice();

            if (itemId != -1)
            {
                UpdateMenuItem(itemId, name, type, price);
                MessageBox.Show("Menu item updated successfully.");
                LoadMenu();
            }
            else
            {
                MessageBox.Show("Please select a menu item to update.");
            }
        }

        private void button_deleteReservation_Click(object sender, EventArgs e)
        {
            int reservationId = GetSelectedReservationId();
            if (reservationId != -1)
            {
                DeleteReservation(reservationId);
                MessageBox.Show("Reservation deleted successfully.");
                LoadReservations();
            }
            else
            {
                MessageBox.Show("Please select a reservation to delete.");
            }
        }

        private void button_deleteOrder_Click(object sender, EventArgs e)
        {
            int orderId = GetSelectedOrderId();
            if (orderId != -1)
            {
                DeleteOrder(orderId);
                MessageBox.Show("Order deleted successfully.");
                LoadOrders();
            }
            else
            {
                MessageBox.Show("Please select an order to delete.");
            }
        }

        private int GetSelectedUserId()
        {
            if (dataGridView_users.SelectedRows.Count > 0)
            {
                return Convert.ToInt32(dataGridView_users.SelectedRows[0].Cells["Id"].Value);
            }
            return -1;
        }

        private int GetSelectedTableId()
        {
            if (dataGridView_tables.SelectedRows.Count > 0)
            {
                return Convert.ToInt32(dataGridView_tables.SelectedRows[0].Cells["Id"].Value);
            }
            return -1;
        }

        private int GetSelectedMenuItemId()
        {
            if (dataGridView_menu.SelectedRows.Count > 0)
            {
                return Convert.ToInt32(dataGridView_menu.SelectedRows[0].Cells["Id"].Value);
            }
            return -1;
        }

        private int GetSelectedReservationId()
        {
            if (dataGridView_reservations.SelectedRows.Count > 0)
            {
                return Convert.ToInt32(dataGridView_reservations.SelectedRows[0].Cells["Id"].Value);
            }
            return -1;
        }

        private int GetSelectedOrderId()
        {
            if (dataGridView_orders.SelectedRows.Count > 0)
            {
                return Convert.ToInt32(dataGridView_orders.SelectedRows[0].Cells["Id"].Value);
            }
            return -1;
        }

        private string GetTableName()
        {
            return textBox_TableName.Text;
        }

        private string GetTableDescription()
        {
            return textBox_TableDescription.Text;
        }

        private string GetTableStatus()
        {
            return comboBox_TableStatus.SelectedItem.ToString();
        }

        private decimal GetTablePrice()
        {
            return decimal.Parse(textBox_TablePrice.Text);
        }

        private string GetMenuItemName()
        {
            return textBox_MenuItemName.Text;
        }

        private string GetMenuItemType()
        {
            return comboBox_MenuItemType.SelectedItem.ToString();
        }

        private decimal GetMenuItemPrice()
        {
            return decimal.Parse(textBox_MenuItemPrice.Text);
        }


        public void DeleteUser(int userId)
        {
            string query = "DELETE FROM Users WHERE Id = @UserId";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
        }

        public void MakeAdmin(int userId)
        {
            string query = "UPDATE Users SET Role = 'admin' WHERE Id = @UserId";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
        }

        public void DeleteTable(int tableId)
        {
            string query = "DELETE FROM Tables WHERE Id = @TableId";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@TableId", tableId);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
        }

        public void AddTable(string name, string description, string status, decimal price)
        {
            string query = "INSERT INTO Tables (Name, Description, Status, Price) VALUES (@Name, @Description, @Status, @Price)";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Description", description);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@Price", price);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
        }

        public void UpdateTable(int tableId, string name, string description, string status, decimal price)
        {
            string query = "UPDATE Tables SET Name = @Name, Description = @Description, Status = @Status, Price = @Price WHERE Id = @TableId";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@TableId", tableId);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Description", description);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@Price", price);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
        }

        public void DeleteMenuItem(int itemId)
        {
            string query = "DELETE FROM Menu WHERE Id = @ItemId";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ItemId", itemId);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
        }

        public void AddMenuItem(string name, string type, decimal price)
        {
            string query = "INSERT INTO Menu (Name, Type, Price) VALUES (@Name, @Type, @Price)";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Type", type);
                cmd.Parameters.AddWithValue("@Price", price);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
        }

        public void UpdateMenuItem(int itemId, string name, string type, decimal price)
        {
            string query = "UPDATE Menu SET Name = @Name, Type = @Type, Price = @Price WHERE Id = @ItemId";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ItemId", itemId);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Type", type);
                cmd.Parameters.AddWithValue("@Price", price);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
        }

        public void DeleteReservation(int reservationId)
        {
            string query = "DELETE FROM Reservations WHERE Id = @ReservationId";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ReservationId", reservationId);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
        }

        public void DeleteOrder(int orderId)
        {
            string query = "DELETE FROM Orders WHERE Id = @OrderId";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@OrderId", orderId);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
        }

        private void btn_logout_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login l = new Login();
            l.Show();
        }

        private void DisplayReport()
        {
            try
            {
                // Open the connection
                conn.Open();

                // Calculate the total number of tables
                SqlCommand cmdTotalTables = new SqlCommand("SELECT COUNT(*) FROM Tables", conn);
                int totalTables = (int)cmdTotalTables.ExecuteScalar();

                // Calculate the total number of reservations
                SqlCommand cmdTotalReservations = new SqlCommand("SELECT COUNT(*) FROM Reservations", conn);
                int totalReservations = (int)cmdTotalReservations.ExecuteScalar();

                // Calculate the average success rate
                double averageSuccess = totalTables > 0 ? (double)totalReservations / totalTables : 0;

                // Find the most wanted table
                SqlCommand cmdMostWantedTable = new SqlCommand(@"
            SELECT TOP 1 T.Name, COUNT(R.Id) AS ReservationCount
            FROM Reservations R
            JOIN Tables T ON R.Table_Id = T.Id
            GROUP BY T.Name
            ORDER BY ReservationCount DESC", conn);

                SqlDataReader reader = cmdMostWantedTable.ExecuteReader();
                string mostWantedTable = string.Empty;
                int maxReservations = 0;

                if (reader.Read())
                {
                    mostWantedTable = reader["Name"].ToString();
                    maxReservations = (int)reader["ReservationCount"];
                }
                reader.Close();

                // Save the report in the Reports table
                string insertReportQuery = @"
            INSERT INTO Reports (AverageSuccessRate, MostWantedTable, ReservationCount)
            VALUES (@AverageSuccessRate, @MostWantedTable, @ReservationCount)";

                using (SqlCommand cmdInsertReport = new SqlCommand(insertReportQuery, conn))
                {
                    cmdInsertReport.Parameters.AddWithValue("@AverageSuccessRate", averageSuccess);
                    cmdInsertReport.Parameters.AddWithValue("@MostWantedTable", mostWantedTable);
                    cmdInsertReport.Parameters.AddWithValue("@ReservationCount", maxReservations);
                    cmdInsertReport.ExecuteNonQuery();
                }

                // Display the report in the txt_report text box
                txt_report.Text = $"Average Success Rate: {averageSuccess:P}\nMost Wanted Table: {mostWantedTable} (Reserved {maxReservations} times)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while generating the report: " + ex.Message);
            }
            finally
            {
                // Close the connection
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            DisplayReport();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
