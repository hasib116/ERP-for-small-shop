namespace SBA
{
    partial class Dashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.lblcreate = new System.Windows.Forms.LinkLabel();
            this.guna2Button5 = new Guna.UI2.WinForms.Guna2Button();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.btnremoveitem = new Guna.UI2.WinForms.Guna2Button();
            this.btnupdateitem = new Guna.UI2.WinForms.Guna2Button();
            this.btnadditem = new Guna.UI2.WinForms.Guna2Button();
            this.btnorder = new Guna.UI2.WinForms.Guna2Button();
            this.guna2CustomGradientPanel1 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.userremove1 = new SBA.alluser.Userremove();
            this.userupdate1 = new SBA.alluser.Userupdate();
            this.useradd1 = new SBA.alluser.Useradd();
            this.userdashboard1 = new SBA.alluser.Userdashboard();
            this.userorder1 = new SBA.alluser.Userorder();
            this.userCreateac1 = new SBA.alluser.UserCreateac();
            this.guna2Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            this.guna2CustomGradientPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.Controls.Add(this.lblcreate);
            this.guna2Panel1.Controls.Add(this.guna2Button5);
            this.guna2Panel1.Controls.Add(this.pictureBox4);
            this.guna2Panel1.Controls.Add(this.btnremoveitem);
            this.guna2Panel1.Controls.Add(this.btnupdateitem);
            this.guna2Panel1.Controls.Add(this.btnadditem);
            this.guna2Panel1.Controls.Add(this.btnorder);
            this.guna2Panel1.Location = new System.Drawing.Point(12, 12);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(200, 626);
            this.guna2Panel1.TabIndex = 0;
            // 
            // lblcreate
            // 
            this.lblcreate.AutoSize = true;
            this.lblcreate.Location = new System.Drawing.Point(50, 527);
            this.lblcreate.Name = "lblcreate";
            this.lblcreate.Size = new System.Drawing.Size(106, 20);
            this.lblcreate.TabIndex = 13;
            this.lblcreate.TabStop = true;
            this.lblcreate.Text = "create account";
            this.lblcreate.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblcreate_LinkClicked);
            // 
            // guna2Button5
            // 
            this.guna2Button5.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button5.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button5.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button5.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button5.FillColor = System.Drawing.Color.White;
            this.guna2Button5.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.guna2Button5.ForeColor = System.Drawing.Color.Black;
            this.guna2Button5.Location = new System.Drawing.Point(42, 566);
            this.guna2Button5.Name = "guna2Button5";
            this.guna2Button5.Size = new System.Drawing.Size(114, 32);
            this.guna2Button5.TabIndex = 12;
            this.guna2Button5.Text = "Logout";
            this.guna2Button5.Click += new System.EventHandler(this.guna2Button5_Click);
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox4.Image")));
            this.pictureBox4.Location = new System.Drawing.Point(0, 0);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(34, 34);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox4.TabIndex = 11;
            this.pictureBox4.TabStop = false;
            this.pictureBox4.Click += new System.EventHandler(this.pictureBox4_Click);
            // 
            // btnremoveitem
            // 
            this.btnremoveitem.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnremoveitem.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnremoveitem.CheckedState.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnremoveitem.CheckedState.FillColor = System.Drawing.Color.White;
            this.btnremoveitem.CheckedState.ForeColor = System.Drawing.Color.Black;
            this.btnremoveitem.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnremoveitem.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnremoveitem.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnremoveitem.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnremoveitem.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnremoveitem.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(185)))), ((int)(((byte)(149)))));
            this.btnremoveitem.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnremoveitem.ForeColor = System.Drawing.Color.Black;
            this.btnremoveitem.Location = new System.Drawing.Point(42, 248);
            this.btnremoveitem.Name = "btnremoveitem";
            this.btnremoveitem.Size = new System.Drawing.Size(180, 45);
            this.btnremoveitem.TabIndex = 3;
            this.btnremoveitem.Text = "Remove Items";
            this.btnremoveitem.Click += new System.EventHandler(this.btnremoveitem_Click);
            // 
            // btnupdateitem
            // 
            this.btnupdateitem.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnupdateitem.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnupdateitem.CheckedState.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnupdateitem.CheckedState.FillColor = System.Drawing.Color.White;
            this.btnupdateitem.CheckedState.ForeColor = System.Drawing.Color.Black;
            this.btnupdateitem.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnupdateitem.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnupdateitem.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnupdateitem.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnupdateitem.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnupdateitem.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(185)))), ((int)(((byte)(149)))));
            this.btnupdateitem.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnupdateitem.ForeColor = System.Drawing.Color.Black;
            this.btnupdateitem.Location = new System.Drawing.Point(42, 184);
            this.btnupdateitem.Name = "btnupdateitem";
            this.btnupdateitem.Size = new System.Drawing.Size(180, 45);
            this.btnupdateitem.TabIndex = 2;
            this.btnupdateitem.Text = "Update Items";
            this.btnupdateitem.Click += new System.EventHandler(this.btnupdateitem_Click);
            // 
            // btnadditem
            // 
            this.btnadditem.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnadditem.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnadditem.CheckedState.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnadditem.CheckedState.FillColor = System.Drawing.Color.White;
            this.btnadditem.CheckedState.ForeColor = System.Drawing.Color.Black;
            this.btnadditem.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnadditem.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnadditem.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnadditem.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnadditem.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnadditem.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(185)))), ((int)(((byte)(149)))));
            this.btnadditem.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnadditem.ForeColor = System.Drawing.Color.Black;
            this.btnadditem.Location = new System.Drawing.Point(42, 120);
            this.btnadditem.Name = "btnadditem";
            this.btnadditem.Size = new System.Drawing.Size(180, 45);
            this.btnadditem.TabIndex = 1;
            this.btnadditem.Text = "Add Items";
            this.btnadditem.Click += new System.EventHandler(this.btnadditem_Click);
            // 
            // btnorder
            // 
            this.btnorder.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnorder.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnorder.CheckedState.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnorder.CheckedState.FillColor = System.Drawing.Color.White;
            this.btnorder.CheckedState.ForeColor = System.Drawing.Color.Black;
            this.btnorder.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnorder.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnorder.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnorder.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnorder.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnorder.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(185)))), ((int)(((byte)(149)))));
            this.btnorder.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnorder.ForeColor = System.Drawing.Color.Black;
            this.btnorder.Location = new System.Drawing.Point(42, 56);
            this.btnorder.Name = "btnorder";
            this.btnorder.Size = new System.Drawing.Size(180, 45);
            this.btnorder.TabIndex = 0;
            this.btnorder.Text = "Place Order";
            this.btnorder.Click += new System.EventHandler(this.btnorder_Click_1);
            // 
            // guna2CustomGradientPanel1
            // 
            this.guna2CustomGradientPanel1.Controls.Add(this.userCreateac1);
            this.guna2CustomGradientPanel1.Controls.Add(this.userremove1);
            this.guna2CustomGradientPanel1.Controls.Add(this.userupdate1);
            this.guna2CustomGradientPanel1.Controls.Add(this.useradd1);
            this.guna2CustomGradientPanel1.Controls.Add(this.userdashboard1);
            this.guna2CustomGradientPanel1.Controls.Add(this.userorder1);
            this.guna2CustomGradientPanel1.Location = new System.Drawing.Point(212, 12);
            this.guna2CustomGradientPanel1.Name = "guna2CustomGradientPanel1";
            this.guna2CustomGradientPanel1.Size = new System.Drawing.Size(775, 626);
            this.guna2CustomGradientPanel1.TabIndex = 1;
            // 
            // userremove1
            // 
            this.userremove1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.userremove1.Location = new System.Drawing.Point(0, 0);
            this.userremove1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.userremove1.Name = "userremove1";
            this.userremove1.Size = new System.Drawing.Size(775, 626);
            this.userremove1.TabIndex = 4;
            // 
            // userupdate1
            // 
            this.userupdate1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.userupdate1.Location = new System.Drawing.Point(0, 0);
            this.userupdate1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.userupdate1.Name = "userupdate1";
            this.userupdate1.Size = new System.Drawing.Size(775, 626);
            this.userupdate1.TabIndex = 3;
            // 
            // useradd1
            // 
            this.useradd1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.useradd1.Location = new System.Drawing.Point(0, 0);
            this.useradd1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.useradd1.Name = "useradd1";
            this.useradd1.Size = new System.Drawing.Size(775, 626);
            this.useradd1.TabIndex = 2;
            // 
            // userdashboard1
            // 
            this.userdashboard1.BackColor = System.Drawing.Color.White;
            this.userdashboard1.Location = new System.Drawing.Point(0, 0);
            this.userdashboard1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.userdashboard1.Name = "userdashboard1";
            this.userdashboard1.Size = new System.Drawing.Size(775, 626);
            this.userdashboard1.TabIndex = 1;
            // 
            // userorder1
            // 
            this.userorder1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.userorder1.Location = new System.Drawing.Point(0, 0);
            this.userorder1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.userorder1.Name = "userorder1";
            this.userorder1.Size = new System.Drawing.Size(775, 626);
            this.userorder1.TabIndex = 0;
            // 
            // userCreateac1
            // 
            this.userCreateac1.BackColor = System.Drawing.Color.White;
            this.userCreateac1.Location = new System.Drawing.Point(0, 0);
            this.userCreateac1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.userCreateac1.Name = "userCreateac1";
            this.userCreateac1.Size = new System.Drawing.Size(775, 626);
            this.userCreateac1.TabIndex = 5;
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(185)))), ((int)(((byte)(149)))));
            this.ClientSize = new System.Drawing.Size(1004, 650);
            this.Controls.Add(this.guna2CustomGradientPanel1);
            this.Controls.Add(this.guna2Panel1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Dashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard";
            this.Load += new System.EventHandler(this.Dashboard_Load_1);
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            this.guna2CustomGradientPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel1;
        private Guna.UI2.WinForms.Guna2Button btnremoveitem;
        private Guna.UI2.WinForms.Guna2Button btnupdateitem;
        private Guna.UI2.WinForms.Guna2Button btnadditem;
        private Guna.UI2.WinForms.Guna2Button btnorder;
        private System.Windows.Forms.PictureBox pictureBox4;
        private Guna.UI2.WinForms.Guna2Button guna2Button5;
        private System.Windows.Forms.LinkLabel lblcreate;
        private alluser.Userorder userorder1;
        private alluser.Userdashboard userdashboard1;
        private alluser.Useradd useradd1;
        private alluser.Userupdate userupdate1;
        private alluser.Userremove userremove1;
        private alluser.UserCreateac userCreateac1;
    }
}