namespace Retaurant_Reservation_System
{
    partial class Restaurant_Application
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        /// 
        private System.Windows.Forms.TabPage tabPage_reservations;
        private System.Windows.Forms.ListView listView_reservations;
        private System.Windows.Forms.ColumnHeader reservation_table;
        private System.Windows.Forms.ColumnHeader reservation_schedule;
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage_home = new System.Windows.Forms.TabPage();
            this.label2 = new System.Windows.Forms.Label();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.btn_reserve = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPage_reserve = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.txt_fullName = new System.Windows.Forms.TextBox();
            this.dtp_schedule = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txt_email = new System.Windows.Forms.TextBox();
            this.cb_table = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txt_contact = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.tabPage_tableList = new System.Windows.Forms.TabPage();
            this.listView1 = new System.Windows.Forms.ListView();
            this.table_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.table_desc = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.table_status = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.table_price = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabPage_reservations = new System.Windows.Forms.TabPage();
            this.listView_reservations = new System.Windows.Forms.ListView();
            this.reservation_table = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.reservation_schedule = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.button5 = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage_home.SuspendLayout();
            this.tabPage_reserve.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tabPage_tableList.SuspendLayout();
            this.tabPage_reservations.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl1.Appearance = System.Windows.Forms.TabAppearance.Buttons;
            this.tabControl1.Controls.Add(this.tabPage_home);
            this.tabControl1.Controls.Add(this.tabPage_reserve);
            this.tabControl1.Controls.Add(this.tabPage_tableList);
            this.tabControl1.Controls.Add(this.tabPage_reservations);
            this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Multiline = true;
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1512, 649);
            this.tabControl1.TabIndex = 2;
            // 
            // tabPage_home
            // 
            this.tabPage_home.BackColor = System.Drawing.Color.Silver;
            this.tabPage_home.BackgroundImage = global::Retaurant_Reservation_System.Properties.Resources._1wp2;
            this.tabPage_home.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tabPage_home.Controls.Add(this.button5);
            this.tabPage_home.Controls.Add(this.label2);
            this.tabPage_home.Controls.Add(this.button3);
            this.tabPage_home.Controls.Add(this.button4);
            this.tabPage_home.Controls.Add(this.btn_reserve);
            this.tabPage_home.Controls.Add(this.label1);
            this.tabPage_home.Location = new System.Drawing.Point(4, 37);
            this.tabPage_home.Name = "tabPage_home";
            this.tabPage_home.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_home.Size = new System.Drawing.Size(1504, 608);
            this.tabPage_home.TabIndex = 0;
            this.tabPage_home.Text = "Home     ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Kunstler Script", 72F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.Info;
            this.label2.Location = new System.Drawing.Point(185, 3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(690, 104);
            this.label2.TabIndex = 5;
            this.label2.Text = "Alkhayam Restaurant";
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.Black;
            this.button3.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.button3.Location = new System.Drawing.Point(1296, 307);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(174, 82);
            this.button3.TabIndex = 6;
            this.button3.Text = "Logout";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.Teal;
            this.button4.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button4.Location = new System.Drawing.Point(1296, 201);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(172, 83);
            this.button4.TabIndex = 4;
            this.button4.Text = "Make an Order";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // btn_reserve
            // 
            this.btn_reserve.BackColor = System.Drawing.Color.Green;
            this.btn_reserve.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_reserve.Location = new System.Drawing.Point(1296, 99);
            this.btn_reserve.Name = "btn_reserve";
            this.btn_reserve.Size = new System.Drawing.Size(174, 83);
            this.btn_reserve.TabIndex = 2;
            this.btn_reserve.Text = "Reserve a Table Now";
            this.btn_reserve.UseVisualStyleBackColor = false;
            this.btn_reserve.Click += new System.EventHandler(this.btn_reserve_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label1.Location = new System.Drawing.Point(409, 180);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(152, 40);
            this.label1.TabIndex = 1;
            this.label1.Text = "Welcome";
            // 
            // tabPage_reserve
            // 
            this.tabPage_reserve.BackColor = System.Drawing.Color.LightGray;
            this.tabPage_reserve.Controls.Add(this.groupBox1);
            this.tabPage_reserve.Location = new System.Drawing.Point(4, 37);
            this.tabPage_reserve.Name = "tabPage_reserve";
            this.tabPage_reserve.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_reserve.Size = new System.Drawing.Size(1504, 608);
            this.tabPage_reserve.TabIndex = 1;
            this.tabPage_reserve.Text = "Reserve     ";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.groupBox1.BackgroundImage = global::Retaurant_Reservation_System.Properties.Resources.BarS1prezzatura_PChang_6523_7;
            this.groupBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.groupBox1.Controls.Add(this.button2);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.txt_fullName);
            this.groupBox1.Controls.Add(this.dtp_schedule);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.txt_email);
            this.groupBox1.Controls.Add(this.cb_table);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txt_contact);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.ForeColor = System.Drawing.SystemColors.Control;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1504, 608);
            this.groupBox1.TabIndex = 16;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Reservation Form";
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Olive;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.SystemColors.Control;
            this.button2.Location = new System.Drawing.Point(646, 474);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(284, 56);
            this.button2.TabIndex = 16;
            this.button2.Text = "Check Tables";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.DodgerBlue;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.Control;
            this.button1.Location = new System.Drawing.Point(646, 398);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(284, 56);
            this.button1.TabIndex = 15;
            this.button1.Text = "Submit Reservation";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txt_fullName
            // 
            this.txt_fullName.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_fullName.Location = new System.Drawing.Point(481, 118);
            this.txt_fullName.Name = "txt_fullName";
            this.txt_fullName.Size = new System.Drawing.Size(620, 40);
            this.txt_fullName.TabIndex = 7;
            // 
            // dtp_schedule
            // 
            this.dtp_schedule.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_schedule.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtp_schedule.Location = new System.Drawing.Point(803, 322);
            this.dtp_schedule.Name = "dtp_schedule";
            this.dtp_schedule.Size = new System.Drawing.Size(298, 40);
            this.dtp_schedule.TabIndex = 14;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(705, 82);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(149, 33);
            this.label3.TabIndex = 1;
            this.label3.Text = "Full Name";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(881, 286);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(136, 33);
            this.label8.TabIndex = 6;
            this.label8.Text = "Schedule";
            // 
            // txt_email
            // 
            this.txt_email.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_email.Location = new System.Drawing.Point(803, 209);
            this.txt_email.Name = "txt_email";
            this.txt_email.Size = new System.Drawing.Size(298, 40);
            this.txt_email.TabIndex = 9;
            // 
            // cb_table
            // 
            this.cb_table.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb_table.FormattingEnabled = true;
            this.cb_table.Location = new System.Drawing.Point(481, 324);
            this.cb_table.Name = "cb_table";
            this.cb_table.Size = new System.Drawing.Size(274, 41);
            this.cb_table.TabIndex = 13;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(556, 173);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(115, 33);
            this.label4.TabIndex = 2;
            this.label4.Text = "Contact";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(901, 173);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(89, 33);
            this.label5.TabIndex = 3;
            this.label5.Text = "Email";
            // 
            // txt_contact
            // 
            this.txt_contact.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_contact.Location = new System.Drawing.Point(481, 209);
            this.txt_contact.Name = "txt_contact";
            this.txt_contact.Size = new System.Drawing.Size(274, 40);
            this.txt_contact.TabIndex = 8;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(565, 288);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(88, 33);
            this.label7.TabIndex = 5;
            this.label7.Text = "Table";
            // 
            // tabPage_tableList
            // 
            this.tabPage_tableList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.tabPage_tableList.Controls.Add(this.listView1);
            this.tabPage_tableList.Location = new System.Drawing.Point(4, 37);
            this.tabPage_tableList.Name = "tabPage_tableList";
            this.tabPage_tableList.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_tableList.Size = new System.Drawing.Size(1504, 608);
            this.tabPage_tableList.TabIndex = 2;
            this.tabPage_tableList.Text = "Table List     ";
            // 
            // listView1
            // 
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.table_name,
            this.table_desc,
            this.table_status,
            this.table_price});
            this.listView1.FullRowSelect = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(101, 78);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(1346, 491);
            this.listView1.TabIndex = 2;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // table_name
            // 
            this.table_name.Text = "Name";
            this.table_name.Width = 100;
            // 
            // table_desc
            // 
            this.table_desc.Text = "Description";
            this.table_desc.Width = 400;
            // 
            // table_status
            // 
            this.table_status.Text = "Status";
            this.table_status.Width = 150;
            // 
            // table_price
            // 
            this.table_price.Text = "Price";
            this.table_price.Width = 100;
            // 
            // tabPage_reservations
            // 
            this.tabPage_reservations.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.tabPage_reservations.Controls.Add(this.listView_reservations);
            this.tabPage_reservations.Location = new System.Drawing.Point(4, 37);
            this.tabPage_reservations.Name = "tabPage_reservations";
            this.tabPage_reservations.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_reservations.Size = new System.Drawing.Size(1504, 608);
            this.tabPage_reservations.TabIndex = 3;
            this.tabPage_reservations.Text = "My Reservations";
            // 
            // listView_reservations
            // 
            this.listView_reservations.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.reservation_table,
            this.reservation_schedule});
            this.listView_reservations.FullRowSelect = true;
            this.listView_reservations.HideSelection = false;
            this.listView_reservations.Location = new System.Drawing.Point(101, 78);
            this.listView_reservations.Name = "listView_reservations";
            this.listView_reservations.Size = new System.Drawing.Size(1300, 496);
            this.listView_reservations.TabIndex = 2;
            this.listView_reservations.UseCompatibleStateImageBehavior = false;
            this.listView_reservations.View = System.Windows.Forms.View.Details;
            // 
            // reservation_table
            // 
            this.reservation_table.Text = "Table";
            this.reservation_table.Width = 200;
            // 
            // reservation_schedule
            // 
            this.reservation_schedule.Text = "Schedule";
            this.reservation_schedule.Width = 200;
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.Black;
            this.button5.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.button5.Location = new System.Drawing.Point(1294, 410);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(174, 82);
            this.button5.TabIndex = 7;
            this.button5.Text = "Exit";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // Restaurant_Application
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1509, 648);
            this.Controls.Add(this.tabControl1);
            this.Name = "Restaurant_Application";
            this.Text = "Restaurant Application";
            this.Load += new System.EventHandler(this.Restaurant_Application_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage_home.ResumeLayout(false);
            this.tabPage_home.PerformLayout();
            this.tabPage_reserve.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tabPage_tableList.ResumeLayout(false);
            this.tabPage_reservations.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage_home;
        private System.Windows.Forms.TabPage tabPage_reserve;
        private System.Windows.Forms.TabPage tabPage_tableList;
        private System.Windows.Forms.TextBox txt_email;
        private System.Windows.Forms.TextBox txt_contact;
        private System.Windows.Forms.TextBox txt_fullName;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DateTimePicker dtp_schedule;
        private System.Windows.Forms.ComboBox cb_table;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button btn_reserve;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader table_name;
        private System.Windows.Forms.ColumnHeader table_desc;
        private System.Windows.Forms.ColumnHeader table_status;
        private System.Windows.Forms.ColumnHeader table_price;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button5;
    }
}

