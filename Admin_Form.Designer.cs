namespace Retaurant_Reservation_System
{
    partial class Admin_Form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage_users = new System.Windows.Forms.TabPage();
            this.dataGridView_users = new System.Windows.Forms.DataGridView();
            this.button_deleteUser = new System.Windows.Forms.Button();
            this.button_makeAdmin = new System.Windows.Forms.Button();
            this.tabPage_tables = new System.Windows.Forms.TabPage();
            this.label4 = new System.Windows.Forms.Label();
            this.comboBox_TableStatus = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox_TablePrice = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox_TableDescription = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox_TableName = new System.Windows.Forms.TextBox();
            this.dataGridView_tables = new System.Windows.Forms.DataGridView();
            this.button_deleteTable = new System.Windows.Forms.Button();
            this.button_addTable = new System.Windows.Forms.Button();
            this.button_updateTable = new System.Windows.Forms.Button();
            this.tabPage_menu = new System.Windows.Forms.TabPage();
            this.label7 = new System.Windows.Forms.Label();
            this.textBox_MenuItemPrice = new System.Windows.Forms.TextBox();
            this.comboBox_MenuItemType = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox_MenuItemName = new System.Windows.Forms.TextBox();
            this.dataGridView_menu = new System.Windows.Forms.DataGridView();
            this.button_deleteMenuItem = new System.Windows.Forms.Button();
            this.button_addMenuItem = new System.Windows.Forms.Button();
            this.button_updateMenuItem = new System.Windows.Forms.Button();
            this.tabPage_reservations = new System.Windows.Forms.TabPage();
            this.dataGridView_reservations = new System.Windows.Forms.DataGridView();
            this.button_deleteReservation = new System.Windows.Forms.Button();
            this.tabPage_orders = new System.Windows.Forms.TabPage();
            this.dataGridView_orders = new System.Windows.Forms.DataGridView();
            this.button_deleteOrder = new System.Windows.Forms.Button();
            this.btn_logout = new System.Windows.Forms.Button();
            this.tabPage_report = new System.Windows.Forms.TabPage();
            this.button1 = new System.Windows.Forms.Button();
            this.txt_report = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage_users.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_users)).BeginInit();
            this.tabPage_tables.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_tables)).BeginInit();
            this.tabPage_menu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_menu)).BeginInit();
            this.tabPage_reservations.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_reservations)).BeginInit();
            this.tabPage_orders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_orders)).BeginInit();
            this.tabPage_report.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage_users);
            this.tabControl1.Controls.Add(this.tabPage_tables);
            this.tabControl1.Controls.Add(this.tabPage_menu);
            this.tabControl1.Controls.Add(this.tabPage_reservations);
            this.tabControl1.Controls.Add(this.tabPage_orders);
            this.tabControl1.Controls.Add(this.tabPage_report);
            this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(10, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1484, 597);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage_users
            // 
            this.tabPage_users.BackColor = System.Drawing.Color.DarkSlateGray;
            this.tabPage_users.Controls.Add(this.dataGridView_users);
            this.tabPage_users.Controls.Add(this.button_deleteUser);
            this.tabPage_users.Controls.Add(this.button_makeAdmin);
            this.tabPage_users.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.tabPage_users.Location = new System.Drawing.Point(4, 34);
            this.tabPage_users.Name = "tabPage_users";
            this.tabPage_users.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_users.Size = new System.Drawing.Size(1476, 559);
            this.tabPage_users.TabIndex = 0;
            this.tabPage_users.Text = "Users        ";
            // 
            // dataGridView_users
            // 
            this.dataGridView_users.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_users.Location = new System.Drawing.Point(6, 6);
            this.dataGridView_users.Name = "dataGridView_users";
            this.dataGridView_users.Size = new System.Drawing.Size(1464, 335);
            this.dataGridView_users.TabIndex = 2;
            // 
            // button_deleteUser
            // 
            this.button_deleteUser.Location = new System.Drawing.Point(19, 347);
            this.button_deleteUser.Name = "button_deleteUser";
            this.button_deleteUser.Size = new System.Drawing.Size(168, 51);
            this.button_deleteUser.TabIndex = 1;
            this.button_deleteUser.Text = "Delete User";
            this.button_deleteUser.UseVisualStyleBackColor = true;
            this.button_deleteUser.Click += new System.EventHandler(this.button_deleteUser_Click);
            // 
            // button_makeAdmin
            // 
            this.button_makeAdmin.Location = new System.Drawing.Point(193, 347);
            this.button_makeAdmin.Name = "button_makeAdmin";
            this.button_makeAdmin.Size = new System.Drawing.Size(168, 51);
            this.button_makeAdmin.TabIndex = 0;
            this.button_makeAdmin.Text = "Make Admin";
            this.button_makeAdmin.UseVisualStyleBackColor = true;
            this.button_makeAdmin.Click += new System.EventHandler(this.button_makeAdmin_Click);
            // 
            // tabPage_tables
            // 
            this.tabPage_tables.BackColor = System.Drawing.Color.DarkSlateGray;
            this.tabPage_tables.Controls.Add(this.label4);
            this.tabPage_tables.Controls.Add(this.comboBox_TableStatus);
            this.tabPage_tables.Controls.Add(this.label3);
            this.tabPage_tables.Controls.Add(this.textBox_TablePrice);
            this.tabPage_tables.Controls.Add(this.label2);
            this.tabPage_tables.Controls.Add(this.textBox_TableDescription);
            this.tabPage_tables.Controls.Add(this.label1);
            this.tabPage_tables.Controls.Add(this.textBox_TableName);
            this.tabPage_tables.Controls.Add(this.dataGridView_tables);
            this.tabPage_tables.Controls.Add(this.button_deleteTable);
            this.tabPage_tables.Controls.Add(this.button_addTable);
            this.tabPage_tables.Controls.Add(this.button_updateTable);
            this.tabPage_tables.Location = new System.Drawing.Point(4, 34);
            this.tabPage_tables.Name = "tabPage_tables";
            this.tabPage_tables.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_tables.Size = new System.Drawing.Size(1476, 559);
            this.tabPage_tables.TabIndex = 1;
            this.tabPage_tables.Text = "Tables        ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.SystemColors.Control;
            this.label4.Location = new System.Drawing.Point(505, 517);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(132, 25);
            this.label4.TabIndex = 11;
            this.label4.Text = "Table Price";
            // 
            // comboBox_TableStatus
            // 
            this.comboBox_TableStatus.FormattingEnabled = true;
            this.comboBox_TableStatus.Items.AddRange(new object[] {
            "available",
            "unavailable"});
            this.comboBox_TableStatus.Location = new System.Drawing.Point(708, 475);
            this.comboBox_TableStatus.Name = "comboBox_TableStatus";
            this.comboBox_TableStatus.Size = new System.Drawing.Size(229, 33);
            this.comboBox_TableStatus.TabIndex = 10;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.SystemColors.Control;
            this.label3.Location = new System.Drawing.Point(505, 478);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(145, 25);
            this.label3.TabIndex = 9;
            this.label3.Text = "Table Status";
            // 
            // textBox_TablePrice
            // 
            this.textBox_TablePrice.Location = new System.Drawing.Point(708, 514);
            this.textBox_TablePrice.Name = "textBox_TablePrice";
            this.textBox_TablePrice.Size = new System.Drawing.Size(229, 31);
            this.textBox_TablePrice.TabIndex = 8;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.Control;
            this.label2.Location = new System.Drawing.Point(505, 441);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(197, 25);
            this.label2.TabIndex = 7;
            this.label2.Text = "Table Description";
            // 
            // textBox_TableDescription
            // 
            this.textBox_TableDescription.Location = new System.Drawing.Point(708, 438);
            this.textBox_TableDescription.Name = "textBox_TableDescription";
            this.textBox_TableDescription.Size = new System.Drawing.Size(229, 31);
            this.textBox_TableDescription.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(505, 404);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(138, 25);
            this.label1.TabIndex = 5;
            this.label1.Text = "Table Name";
            // 
            // textBox_TableName
            // 
            this.textBox_TableName.Location = new System.Drawing.Point(708, 401);
            this.textBox_TableName.Name = "textBox_TableName";
            this.textBox_TableName.Size = new System.Drawing.Size(229, 31);
            this.textBox_TableName.TabIndex = 4;
            // 
            // dataGridView_tables
            // 
            this.dataGridView_tables.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_tables.Location = new System.Drawing.Point(6, 6);
            this.dataGridView_tables.Name = "dataGridView_tables";
            this.dataGridView_tables.Size = new System.Drawing.Size(1464, 335);
            this.dataGridView_tables.TabIndex = 3;
            // 
            // button_deleteTable
            // 
            this.button_deleteTable.Location = new System.Drawing.Point(6, 347);
            this.button_deleteTable.Name = "button_deleteTable";
            this.button_deleteTable.Size = new System.Drawing.Size(157, 39);
            this.button_deleteTable.TabIndex = 2;
            this.button_deleteTable.Text = "Delete Table";
            this.button_deleteTable.UseVisualStyleBackColor = true;
            this.button_deleteTable.Click += new System.EventHandler(this.button_deleteTable_Click);
            // 
            // button_addTable
            // 
            this.button_addTable.Location = new System.Drawing.Point(1150, 347);
            this.button_addTable.Name = "button_addTable";
            this.button_addTable.Size = new System.Drawing.Size(151, 39);
            this.button_addTable.TabIndex = 1;
            this.button_addTable.Text = "Add Table";
            this.button_addTable.UseVisualStyleBackColor = true;
            this.button_addTable.Click += new System.EventHandler(this.button_addTable_Click);
            // 
            // button_updateTable
            // 
            this.button_updateTable.Location = new System.Drawing.Point(1307, 347);
            this.button_updateTable.Name = "button_updateTable";
            this.button_updateTable.Size = new System.Drawing.Size(163, 39);
            this.button_updateTable.TabIndex = 0;
            this.button_updateTable.Text = "Update Table";
            this.button_updateTable.UseVisualStyleBackColor = true;
            this.button_updateTable.Click += new System.EventHandler(this.button_updateTable_Click);
            // 
            // tabPage_menu
            // 
            this.tabPage_menu.BackColor = System.Drawing.Color.DarkSlateGray;
            this.tabPage_menu.Controls.Add(this.label7);
            this.tabPage_menu.Controls.Add(this.textBox_MenuItemPrice);
            this.tabPage_menu.Controls.Add(this.comboBox_MenuItemType);
            this.tabPage_menu.Controls.Add(this.label6);
            this.tabPage_menu.Controls.Add(this.label5);
            this.tabPage_menu.Controls.Add(this.textBox_MenuItemName);
            this.tabPage_menu.Controls.Add(this.dataGridView_menu);
            this.tabPage_menu.Controls.Add(this.button_deleteMenuItem);
            this.tabPage_menu.Controls.Add(this.button_addMenuItem);
            this.tabPage_menu.Controls.Add(this.button_updateMenuItem);
            this.tabPage_menu.Location = new System.Drawing.Point(4, 34);
            this.tabPage_menu.Name = "tabPage_menu";
            this.tabPage_menu.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_menu.Size = new System.Drawing.Size(1476, 559);
            this.tabPage_menu.TabIndex = 2;
            this.tabPage_menu.Text = "Menu        ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.SystemColors.Control;
            this.label7.Location = new System.Drawing.Point(547, 492);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(117, 25);
            this.label7.TabIndex = 14;
            this.label7.Text = "Item Price";
            // 
            // textBox_MenuItemPrice
            // 
            this.textBox_MenuItemPrice.Location = new System.Drawing.Point(708, 489);
            this.textBox_MenuItemPrice.Name = "textBox_MenuItemPrice";
            this.textBox_MenuItemPrice.Size = new System.Drawing.Size(209, 31);
            this.textBox_MenuItemPrice.TabIndex = 13;
            // 
            // comboBox_MenuItemType
            // 
            this.comboBox_MenuItemType.FormattingEnabled = true;
            this.comboBox_MenuItemType.Items.AddRange(new object[] {
            "Sandwich",
            "Meal",
            "Drink"});
            this.comboBox_MenuItemType.Location = new System.Drawing.Point(708, 446);
            this.comboBox_MenuItemType.Name = "comboBox_MenuItemType";
            this.comboBox_MenuItemType.Size = new System.Drawing.Size(209, 33);
            this.comboBox_MenuItemType.TabIndex = 12;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.SystemColors.Control;
            this.label6.Location = new System.Drawing.Point(547, 449);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(115, 25);
            this.label6.TabIndex = 11;
            this.label6.Text = "Item Type";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.SystemColors.Control;
            this.label5.Location = new System.Drawing.Point(547, 407);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(123, 25);
            this.label5.TabIndex = 7;
            this.label5.Text = "Item Name";
            // 
            // textBox_MenuItemName
            // 
            this.textBox_MenuItemName.Location = new System.Drawing.Point(708, 404);
            this.textBox_MenuItemName.Name = "textBox_MenuItemName";
            this.textBox_MenuItemName.Size = new System.Drawing.Size(209, 31);
            this.textBox_MenuItemName.TabIndex = 6;
            // 
            // dataGridView_menu
            // 
            this.dataGridView_menu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_menu.Location = new System.Drawing.Point(6, 6);
            this.dataGridView_menu.Name = "dataGridView_menu";
            this.dataGridView_menu.Size = new System.Drawing.Size(1464, 335);
            this.dataGridView_menu.TabIndex = 4;
            // 
            // button_deleteMenuItem
            // 
            this.button_deleteMenuItem.Location = new System.Drawing.Point(6, 347);
            this.button_deleteMenuItem.Name = "button_deleteMenuItem";
            this.button_deleteMenuItem.Size = new System.Drawing.Size(170, 39);
            this.button_deleteMenuItem.TabIndex = 3;
            this.button_deleteMenuItem.Text = "Delete Menu Item";
            this.button_deleteMenuItem.UseVisualStyleBackColor = true;
            this.button_deleteMenuItem.Click += new System.EventHandler(this.button_deleteMenuItem_Click);
            // 
            // button_addMenuItem
            // 
            this.button_addMenuItem.Location = new System.Drawing.Point(1195, 347);
            this.button_addMenuItem.Name = "button_addMenuItem";
            this.button_addMenuItem.Size = new System.Drawing.Size(119, 39);
            this.button_addMenuItem.TabIndex = 2;
            this.button_addMenuItem.Text = "Add Item";
            this.button_addMenuItem.UseVisualStyleBackColor = true;
            this.button_addMenuItem.Click += new System.EventHandler(this.button_addMenuItem_Click);
            // 
            // button_updateMenuItem
            // 
            this.button_updateMenuItem.Location = new System.Drawing.Point(1320, 347);
            this.button_updateMenuItem.Name = "button_updateMenuItem";
            this.button_updateMenuItem.Size = new System.Drawing.Size(149, 39);
            this.button_updateMenuItem.TabIndex = 1;
            this.button_updateMenuItem.Text = "Update Item";
            this.button_updateMenuItem.UseVisualStyleBackColor = true;
            this.button_updateMenuItem.Click += new System.EventHandler(this.button_updateMenuItem_Click);
            // 
            // tabPage_reservations
            // 
            this.tabPage_reservations.BackColor = System.Drawing.Color.DarkSlateGray;
            this.tabPage_reservations.Controls.Add(this.dataGridView_reservations);
            this.tabPage_reservations.Controls.Add(this.button_deleteReservation);
            this.tabPage_reservations.Location = new System.Drawing.Point(4, 34);
            this.tabPage_reservations.Name = "tabPage_reservations";
            this.tabPage_reservations.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_reservations.Size = new System.Drawing.Size(1476, 559);
            this.tabPage_reservations.TabIndex = 3;
            this.tabPage_reservations.Text = "Reservations        ";
            // 
            // dataGridView_reservations
            // 
            this.dataGridView_reservations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_reservations.Location = new System.Drawing.Point(6, 6);
            this.dataGridView_reservations.Name = "dataGridView_reservations";
            this.dataGridView_reservations.Size = new System.Drawing.Size(1464, 335);
            this.dataGridView_reservations.TabIndex = 5;
            // 
            // button_deleteReservation
            // 
            this.button_deleteReservation.Location = new System.Drawing.Point(6, 347);
            this.button_deleteReservation.Name = "button_deleteReservation";
            this.button_deleteReservation.Size = new System.Drawing.Size(251, 42);
            this.button_deleteReservation.TabIndex = 4;
            this.button_deleteReservation.Text = "Delete Reservation";
            this.button_deleteReservation.UseVisualStyleBackColor = true;
            this.button_deleteReservation.Click += new System.EventHandler(this.button_deleteReservation_Click);
            // 
            // tabPage_orders
            // 
            this.tabPage_orders.BackColor = System.Drawing.Color.DarkSlateGray;
            this.tabPage_orders.Controls.Add(this.dataGridView_orders);
            this.tabPage_orders.Controls.Add(this.button_deleteOrder);
            this.tabPage_orders.Location = new System.Drawing.Point(4, 34);
            this.tabPage_orders.Name = "tabPage_orders";
            this.tabPage_orders.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_orders.Size = new System.Drawing.Size(1476, 559);
            this.tabPage_orders.TabIndex = 4;
            this.tabPage_orders.Text = "Orders        ";
            // 
            // dataGridView_orders
            // 
            this.dataGridView_orders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_orders.Location = new System.Drawing.Point(6, 6);
            this.dataGridView_orders.Name = "dataGridView_orders";
            this.dataGridView_orders.Size = new System.Drawing.Size(1464, 335);
            this.dataGridView_orders.TabIndex = 6;
            // 
            // button_deleteOrder
            // 
            this.button_deleteOrder.Location = new System.Drawing.Point(6, 347);
            this.button_deleteOrder.Name = "button_deleteOrder";
            this.button_deleteOrder.Size = new System.Drawing.Size(240, 44);
            this.button_deleteOrder.TabIndex = 5;
            this.button_deleteOrder.Text = "Delete Order";
            this.button_deleteOrder.UseVisualStyleBackColor = true;
            this.button_deleteOrder.Click += new System.EventHandler(this.button_deleteOrder_Click);
            // 
            // btn_logout
            // 
            this.btn_logout.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_logout.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_logout.ForeColor = System.Drawing.SystemColors.Control;
            this.btn_logout.Location = new System.Drawing.Point(596, 611);
            this.btn_logout.Name = "btn_logout";
            this.btn_logout.Size = new System.Drawing.Size(124, 49);
            this.btn_logout.TabIndex = 1;
            this.btn_logout.Text = "Logout";
            this.btn_logout.UseVisualStyleBackColor = false;
            this.btn_logout.Click += new System.EventHandler(this.btn_logout_Click);
            // 
            // tabPage_report
            // 
            this.tabPage_report.Controls.Add(this.txt_report);
            this.tabPage_report.Controls.Add(this.button1);
            this.tabPage_report.Location = new System.Drawing.Point(4, 34);
            this.tabPage_report.Name = "tabPage_report";
            this.tabPage_report.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_report.Size = new System.Drawing.Size(1476, 559);
            this.tabPage_report.TabIndex = 5;
            this.tabPage_report.Text = "Report";
            this.tabPage_report.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(262, 241);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(223, 94);
            this.button1.TabIndex = 0;
            this.button1.Text = "Make a Report";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txt_report
            // 
            this.txt_report.Location = new System.Drawing.Point(720, 87);
            this.txt_report.Multiline = true;
            this.txt_report.Name = "txt_report";
            this.txt_report.Size = new System.Drawing.Size(691, 407);
            this.txt_report.TabIndex = 1;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.SystemColors.Control;
            this.button2.Location = new System.Drawing.Point(761, 611);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(124, 49);
            this.button2.TabIndex = 2;
            this.button2.Text = "Exit";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // Admin_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1506, 664);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btn_logout);
            this.Controls.Add(this.tabControl1);
            this.Name = "Admin_Form";
            this.Text = "Admin Form";
            this.Load += new System.EventHandler(this.Admin_Form_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage_users.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_users)).EndInit();
            this.tabPage_tables.ResumeLayout(false);
            this.tabPage_tables.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_tables)).EndInit();
            this.tabPage_menu.ResumeLayout(false);
            this.tabPage_menu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_menu)).EndInit();
            this.tabPage_reservations.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_reservations)).EndInit();
            this.tabPage_orders.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_orders)).EndInit();
            this.tabPage_report.ResumeLayout(false);
            this.tabPage_report.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage_users;
        private System.Windows.Forms.DataGridView dataGridView_users;
        private System.Windows.Forms.Button button_deleteUser;
        private System.Windows.Forms.Button button_makeAdmin;
        private System.Windows.Forms.TabPage tabPage_tables;
        private System.Windows.Forms.DataGridView dataGridView_tables;
        private System.Windows.Forms.Button button_deleteTable;
        private System.Windows.Forms.Button button_addTable;
        private System.Windows.Forms.Button button_updateTable;
        private System.Windows.Forms.TabPage tabPage_menu;
        private System.Windows.Forms.DataGridView dataGridView_menu;
        private System.Windows.Forms.Button button_deleteMenuItem;
        private System.Windows.Forms.Button button_addMenuItem;
        private System.Windows.Forms.Button button_updateMenuItem;
        private System.Windows.Forms.TabPage tabPage_reservations;
        private System.Windows.Forms.DataGridView dataGridView_reservations;
        private System.Windows.Forms.Button button_deleteReservation;
        private System.Windows.Forms.TabPage tabPage_orders;
        private System.Windows.Forms.DataGridView dataGridView_orders;
        private System.Windows.Forms.Button button_deleteOrder;
        private System.Windows.Forms.TextBox textBox_TableName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox_TablePrice;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox_TableDescription;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboBox_TableStatus;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox_MenuItemName;
        private System.Windows.Forms.ComboBox comboBox_MenuItemType;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textBox_MenuItemPrice;
        private System.Windows.Forms.Button btn_logout;
        private System.Windows.Forms.TabPage tabPage_report;
        private System.Windows.Forms.TextBox txt_report;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}
