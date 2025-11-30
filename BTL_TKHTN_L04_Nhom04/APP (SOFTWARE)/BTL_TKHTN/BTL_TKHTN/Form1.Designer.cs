namespace BTL_TKHTN
{
    partial class BTL_TKHTN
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
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BTL_TKHTN));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tab_home = new System.Windows.Forms.TabPage();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.textbox_dust = new System.Windows.Forms.TextBox();
            this.textbox_hum = new System.Windows.Forms.TextBox();
            this.textbox_temp = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tab_setting = new System.Windows.Forms.TabPage();
            this.label3 = new System.Windows.Forms.Label();
            this.label_status = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.button_connect = new System.Windows.Forms.Button();
            this.combox_baud = new System.Windows.Forms.ComboBox();
            this.combox_port = new System.Windows.Forms.ComboBox();
            this.label_baudrate = new System.Windows.Forms.Label();
            this.label_port = new System.Windows.Forms.Label();
            this.serCOM = new System.IO.Ports.SerialPort(this.components);
            this.label9 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.tabControl1.SuspendLayout();
            this.tab_home.SuspendLayout();
            this.tab_setting.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Alignment = System.Windows.Forms.TabAlignment.Left;
            this.tabControl1.Controls.Add(this.tab_home);
            this.tabControl1.Controls.Add(this.tab_setting);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.ItemSize = new System.Drawing.Size(100, 25);
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Multiline = true;
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1387, 876);
            this.tabControl1.SizeMode = System.Windows.Forms.TabSizeMode.FillToRight;
            this.tabControl1.TabIndex = 0;
            // 
            // tab_home
            // 
            this.tab_home.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tab_home.Controls.Add(this.pictureBox2);
            this.tab_home.Controls.Add(this.label9);
            this.tab_home.Controls.Add(this.label8);
            this.tab_home.Controls.Add(this.label7);
            this.tab_home.Controls.Add(this.label6);
            this.tab_home.Controls.Add(this.textbox_dust);
            this.tab_home.Controls.Add(this.textbox_hum);
            this.tab_home.Controls.Add(this.textbox_temp);
            this.tab_home.Controls.Add(this.label5);
            this.tab_home.Controls.Add(this.label4);
            this.tab_home.Controls.Add(this.label1);
            this.tab_home.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tab_home.Location = new System.Drawing.Point(29, 4);
            this.tab_home.Name = "tab_home";
            this.tab_home.Padding = new System.Windows.Forms.Padding(3);
            this.tab_home.Size = new System.Drawing.Size(1354, 868);
            this.tab_home.TabIndex = 0;
            this.tab_home.Text = "Home";
            this.tab_home.Click += new System.EventHandler(this.tabPage1_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(874, 667);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(182, 61);
            this.label8.TabIndex = 8;
            this.label8.Text = " µg/m³";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(874, 448);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(75, 61);
            this.label7.TabIndex = 7;
            this.label7.Text = "%";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(861, 258);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(88, 61);
            this.label6.TabIndex = 6;
            this.label6.Text = "°C";
            // 
            // textbox_dust
            // 
            this.textbox_dust.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textbox_dust.Location = new System.Drawing.Point(551, 661);
            this.textbox_dust.Name = "textbox_dust";
            this.textbox_dust.Size = new System.Drawing.Size(283, 67);
            this.textbox_dust.TabIndex = 5;
            // 
            // textbox_hum
            // 
            this.textbox_hum.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textbox_hum.Location = new System.Drawing.Point(551, 448);
            this.textbox_hum.Name = "textbox_hum";
            this.textbox_hum.Size = new System.Drawing.Size(283, 67);
            this.textbox_hum.TabIndex = 4;
            // 
            // textbox_temp
            // 
            this.textbox_temp.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textbox_temp.Location = new System.Drawing.Point(551, 258);
            this.textbox_temp.Name = "textbox_temp";
            this.textbox_temp.Size = new System.Drawing.Size(283, 67);
            this.textbox_temp.TabIndex = 3;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(346, 664);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(190, 61);
            this.label5.TabIndex = 2;
            this.label5.Text = "DUST:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(230, 454);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(306, 61);
            this.label4.TabIndex = 1;
            this.label4.Text = "HUMIDITY:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(85, 258);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(451, 61);
            this.label1.TabIndex = 0;
            this.label1.Text = "TEMPERATURE:";
            // 
            // tab_setting
            // 
            this.tab_setting.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tab_setting.Controls.Add(this.pictureBox1);
            this.tab_setting.Controls.Add(this.label3);
            this.tab_setting.Controls.Add(this.label_status);
            this.tab_setting.Controls.Add(this.label2);
            this.tab_setting.Controls.Add(this.button_connect);
            this.tab_setting.Controls.Add(this.combox_baud);
            this.tab_setting.Controls.Add(this.combox_port);
            this.tab_setting.Controls.Add(this.label_baudrate);
            this.tab_setting.Controls.Add(this.label_port);
            this.tab_setting.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tab_setting.Location = new System.Drawing.Point(29, 4);
            this.tab_setting.Name = "tab_setting";
            this.tab_setting.Padding = new System.Windows.Forms.Padding(3);
            this.tab_setting.Size = new System.Drawing.Size(1354, 868);
            this.tab_setting.TabIndex = 1;
            this.tab_setting.Text = "Setting";
            this.tab_setting.Click += new System.EventHandler(this.tabPage2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Tai Le", 25.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(495, 82);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(319, 88);
            this.label3.TabIndex = 7;
            this.label3.Text = "SETTING";
            // 
            // label_status
            // 
            this.label_status.AutoSize = true;
            this.label_status.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_status.Location = new System.Drawing.Point(428, 554);
            this.label_status.Name = "label_status";
            this.label_status.Size = new System.Drawing.Size(281, 61);
            this.label_status.TabIndex = 6;
            this.label_status.Text = "Connected";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(151, 554);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(256, 61);
            this.label2.TabIndex = 5;
            this.label2.Text = "STATUS:";
            // 
            // button_connect
            // 
            this.button_connect.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_connect.Location = new System.Drawing.Point(861, 322);
            this.button_connect.Name = "button_connect";
            this.button_connect.Size = new System.Drawing.Size(369, 123);
            this.button_connect.TabIndex = 4;
            this.button_connect.Text = "CONNECT";
            this.button_connect.UseVisualStyleBackColor = true;
            this.button_connect.Click += new System.EventHandler(this.button_connect_Click);
            // 
            // combox_baud
            // 
            this.combox_baud.FormattingEnabled = true;
            this.combox_baud.Location = new System.Drawing.Point(439, 427);
            this.combox_baud.Name = "combox_baud";
            this.combox_baud.Size = new System.Drawing.Size(245, 33);
            this.combox_baud.TabIndex = 3;
            // 
            // combox_port
            // 
            this.combox_port.FormattingEnabled = true;
            this.combox_port.Location = new System.Drawing.Point(439, 273);
            this.combox_port.Name = "combox_port";
            this.combox_port.Size = new System.Drawing.Size(245, 33);
            this.combox_port.TabIndex = 2;
            // 
            // label_baudrate
            // 
            this.label_baudrate.AutoSize = true;
            this.label_baudrate.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_baudrate.Location = new System.Drawing.Point(70, 411);
            this.label_baudrate.Name = "label_baudrate";
            this.label_baudrate.Size = new System.Drawing.Size(337, 61);
            this.label_baudrate.TabIndex = 1;
            this.label_baudrate.Text = "BAUDRATE:";
            // 
            // label_port
            // 
            this.label_port.AutoSize = true;
            this.label_port.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_port.Location = new System.Drawing.Point(223, 260);
            this.label_port.Name = "label_port";
            this.label_port.Size = new System.Drawing.Size(193, 61);
            this.label_port.TabIndex = 0;
            this.label_port.Text = "PORT:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(101, 82);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(1155, 73);
            this.label9.TabIndex = 9;
            this.label9.Text = "HỆ THỐNG THEO DÕI MÔI TRƯỜNG";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(1226, 773);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(93, 73);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(1226, 773);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(93, 73);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 10;
            this.pictureBox2.TabStop = false;
            // 
            // BTL_TKHTN
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(1387, 876);
            this.Controls.Add(this.tabControl1);
            this.Name = "BTL_TKHTN";
            this.Text = "BTL_TKHTN";
            this.tabControl1.ResumeLayout(false);
            this.tab_home.ResumeLayout(false);
            this.tab_home.PerformLayout();
            this.tab_setting.ResumeLayout(false);
            this.tab_setting.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tab_home;
        private System.Windows.Forms.TabPage tab_setting;
        private System.Windows.Forms.Label label_port;
        private System.Windows.Forms.ComboBox combox_baud;
        private System.Windows.Forms.ComboBox combox_port;
        private System.Windows.Forms.Label label_baudrate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button_connect;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label_status;
        private System.Windows.Forms.TextBox textbox_dust;
        private System.Windows.Forms.TextBox textbox_hum;
        private System.Windows.Forms.TextBox textbox_temp;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.IO.Ports.SerialPort serCOM;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}

