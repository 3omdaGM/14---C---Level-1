namespace PictureBox_Exercise
{
    partial class frmCars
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
            this.rdbBmw = new System.Windows.Forms.RadioButton();
            this.rdbTesla = new System.Windows.Forms.RadioButton();
            this.rdbAudi = new System.Windows.Forms.RadioButton();
            this.rdbMercedes = new System.Windows.Forms.RadioButton();
            this.rdbBugatti = new System.Windows.Forms.RadioButton();
            this.rdbFerrari = new System.Windows.Forms.RadioButton();
            this.rdbLamborghini = new System.Windows.Forms.RadioButton();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // rdbBmw
            // 
            this.rdbBmw.AutoSize = true;
            this.rdbBmw.Location = new System.Drawing.Point(146, 422);
            this.rdbBmw.Name = "rdbBmw";
            this.rdbBmw.Size = new System.Drawing.Size(61, 20);
            this.rdbBmw.TabIndex = 0;
            this.rdbBmw.TabStop = true;
            this.rdbBmw.Tag = "BMW";
            this.rdbBmw.Text = "BMW";
            this.rdbBmw.UseVisualStyleBackColor = true;
            this.rdbBmw.CheckedChanged += new System.EventHandler(this.rdbBmw_CheckedChanged);
            // 
            // rdbTesla
            // 
            this.rdbTesla.AutoSize = true;
            this.rdbTesla.Location = new System.Drawing.Point(246, 422);
            this.rdbTesla.Name = "rdbTesla";
            this.rdbTesla.Size = new System.Drawing.Size(71, 20);
            this.rdbTesla.TabIndex = 2;
            this.rdbTesla.TabStop = true;
            this.rdbTesla.Tag = "TESLA";
            this.rdbTesla.Text = "TESLA";
            this.rdbTesla.UseVisualStyleBackColor = true;
            this.rdbTesla.CheckedChanged += new System.EventHandler(this.rdbTesla_CheckedChanged);
            // 
            // rdbAudi
            // 
            this.rdbAudi.AutoSize = true;
            this.rdbAudi.Location = new System.Drawing.Point(361, 422);
            this.rdbAudi.Name = "rdbAudi";
            this.rdbAudi.Size = new System.Drawing.Size(60, 20);
            this.rdbAudi.TabIndex = 3;
            this.rdbAudi.TabStop = true;
            this.rdbAudi.Tag = "AUDI";
            this.rdbAudi.Text = "AUDI";
            this.rdbAudi.UseVisualStyleBackColor = true;
            this.rdbAudi.CheckedChanged += new System.EventHandler(this.rdbAudi_CheckedChanged);
            // 
            // rdbMercedes
            // 
            this.rdbMercedes.AutoSize = true;
            this.rdbMercedes.Location = new System.Drawing.Point(472, 422);
            this.rdbMercedes.Name = "rdbMercedes";
            this.rdbMercedes.Size = new System.Drawing.Size(104, 20);
            this.rdbMercedes.TabIndex = 4;
            this.rdbMercedes.TabStop = true;
            this.rdbMercedes.Tag = "MERCEDES";
            this.rdbMercedes.Text = "MERCEDES";
            this.rdbMercedes.UseVisualStyleBackColor = true;
            this.rdbMercedes.CheckedChanged += new System.EventHandler(this.rdbMercedes_CheckedChanged);
            // 
            // rdbBugatti
            // 
            this.rdbBugatti.AutoSize = true;
            this.rdbBugatti.Location = new System.Drawing.Point(616, 422);
            this.rdbBugatti.Name = "rdbBugatti";
            this.rdbBugatti.Size = new System.Drawing.Size(87, 20);
            this.rdbBugatti.TabIndex = 5;
            this.rdbBugatti.TabStop = true;
            this.rdbBugatti.Tag = "BUGATTI";
            this.rdbBugatti.Text = "BUGATTI";
            this.rdbBugatti.UseVisualStyleBackColor = true;
            this.rdbBugatti.CheckedChanged += new System.EventHandler(this.rdbBugatti_CheckedChanged);
            // 
            // rdbFerrari
            // 
            this.rdbFerrari.AutoSize = true;
            this.rdbFerrari.Location = new System.Drawing.Point(733, 422);
            this.rdbFerrari.Name = "rdbFerrari";
            this.rdbFerrari.Size = new System.Drawing.Size(87, 20);
            this.rdbFerrari.TabIndex = 6;
            this.rdbFerrari.TabStop = true;
            this.rdbFerrari.Tag = "FERRARI";
            this.rdbFerrari.Text = "FERRARI";
            this.rdbFerrari.UseVisualStyleBackColor = true;
            this.rdbFerrari.CheckedChanged += new System.EventHandler(this.rdbFerrari_CheckedChanged);
            // 
            // rdbLamborghini
            // 
            this.rdbLamborghini.AutoSize = true;
            this.rdbLamborghini.Location = new System.Drawing.Point(852, 422);
            this.rdbLamborghini.Name = "rdbLamborghini";
            this.rdbLamborghini.Size = new System.Drawing.Size(120, 20);
            this.rdbLamborghini.TabIndex = 7;
            this.rdbLamborghini.TabStop = true;
            this.rdbLamborghini.Tag = "LAMBORGHINI";
            this.rdbLamborghini.Text = "LAMBORGHINI";
            this.rdbLamborghini.UseVisualStyleBackColor = true;
            this.rdbLamborghini.CheckedChanged += new System.EventHandler(this.rdbLamborghini_CheckedChanged);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::PictureBox_Exercise.Properties.Resources.lamborghini;
            this.pictureBox1.Location = new System.Drawing.Point(273, 73);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(559, 300);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Arial Black", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(518, 38);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(77, 32);
            this.lblTitle.TabIndex = 8;
            this.lblTitle.Text = "BMW";
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);
            // 
            // frmCars
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ClientSize = new System.Drawing.Size(1087, 491);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.rdbLamborghini);
            this.Controls.Add(this.rdbFerrari);
            this.Controls.Add(this.rdbBugatti);
            this.Controls.Add(this.rdbMercedes);
            this.Controls.Add(this.rdbAudi);
            this.Controls.Add(this.rdbTesla);
            this.Controls.Add(this.rdbBmw);
            this.Controls.Add(this.pictureBox1);
            this.ForeColor = System.Drawing.Color.Black;
            this.Name = "frmCars";
            this.Text = "Cars";
            this.Load += new System.EventHandler(this.frmCars_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.RadioButton rdbBmw;
        private System.Windows.Forms.RadioButton rdbTesla;
        private System.Windows.Forms.RadioButton rdbAudi;
        private System.Windows.Forms.RadioButton rdbMercedes;
        private System.Windows.Forms.RadioButton rdbBugatti;
        private System.Windows.Forms.RadioButton rdbFerrari;
        private System.Windows.Forms.RadioButton rdbLamborghini;
        private System.Windows.Forms.Label lblTitle;
    }
}

