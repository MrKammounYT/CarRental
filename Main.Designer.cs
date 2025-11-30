namespace Projet2
{
    partial class Main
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.RentCar = new System.Windows.Forms.PictureBox();
            this.ContractList = new System.Windows.Forms.PictureBox();
            this.CarList = new System.Windows.Forms.PictureBox();
            this.directoryEntry1 = new System.DirectoryServices.DirectoryEntry();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RentCar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ContractList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CarList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Minecraft", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label1.Location = new System.Drawing.Point(158, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(484, 43);
            this.label1.TabIndex = 5;
            this.label1.Text = "Car Rental Dashboard";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pictureBox2.Image = global::Projet2.Properties.Resources.logo2;
            this.pictureBox2.Location = new System.Drawing.Point(200, 100);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(400, 250);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 4;
            this.pictureBox2.TabStop = false;
            // 
            // RentCar
            // 
            this.RentCar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.RentCar.Image = global::Projet2.Properties.Resources.rent;
            this.RentCar.Location = new System.Drawing.Point(60, 420);
            this.RentCar.Name = "RentCar";
            this.RentCar.Size = new System.Drawing.Size(140, 100);
            this.RentCar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.RentCar.TabIndex = 3;
            this.RentCar.TabStop = false;
            this.RentCar.Click += new System.EventHandler(this.RentCar_Click_1);
            // 
            // ContractList
            // 
            this.ContractList.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ContractList.Image = ((System.Drawing.Image)(resources.GetObject("ContractList.Image")));
            this.ContractList.Location = new System.Drawing.Point(444, 420);
            this.ContractList.Name = "ContractList";
            this.ContractList.Size = new System.Drawing.Size(140, 100);
            this.ContractList.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.ContractList.TabIndex = 2;
            this.ContractList.TabStop = false;
            this.ContractList.Click += new System.EventHandler(this.ContractList_Click_1);
            // 
            // CarList
            // 
            this.CarList.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CarList.Image = global::Projet2.Properties.Resources.car_rent;
            this.CarList.Location = new System.Drawing.Point(624, 420);
            this.CarList.Name = "CarList";
            this.CarList.Size = new System.Drawing.Size(140, 100);
            this.CarList.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.CarList.TabIndex = 0;
            this.CarList.TabStop = false;
            this.CarList.Click += new System.EventHandler(this.CarList_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(258, 420);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(140, 100);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 6;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.RentCar);
            this.Controls.Add(this.ContractList);
            this.Controls.Add(this.CarList);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Car Rental DashBoard";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RentCar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ContractList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CarList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox CarList;
        private System.Windows.Forms.PictureBox ContractList;
        private System.Windows.Forms.PictureBox RentCar;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label1;
        private System.DirectoryServices.DirectoryEntry directoryEntry1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}