namespace PizzaProject
{
    partial class frmOrder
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmOrder));
            this.label1 = new System.Windows.Forms.Label();
            this.pnlSize = new System.Windows.Forms.Panel();
            this.rdbSizeLarge = new System.Windows.Forms.RadioButton();
            this.rdbSizeMeduim = new System.Windows.Forms.RadioButton();
            this.rdbSizeSmall = new System.Windows.Forms.RadioButton();
            this.pnlToppings = new System.Windows.Forms.Panel();
            this.chkGreenPeppers = new System.Windows.Forms.CheckBox();
            this.chkOlives = new System.Windows.Forms.CheckBox();
            this.chkOnion = new System.Windows.Forms.CheckBox();
            this.chkTomatos = new System.Windows.Forms.CheckBox();
            this.chkMushrooms = new System.Windows.Forms.CheckBox();
            this.chkExtraCheese = new System.Windows.Forms.CheckBox();
            this.pnlOrderSummary = new System.Windows.Forms.Panel();
            this.lblTotalPrice = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.lblWhereToEatChoise = new System.Windows.Forms.Label();
            this.lblCrustTypeChoise = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lblToppingsChoise = new System.Windows.Forms.Label();
            this.lblSizeChoise = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.pnlCrustType = new System.Windows.Forms.Panel();
            this.rdbCrustThink = new System.Windows.Forms.RadioButton();
            this.rdbCrustThin = new System.Windows.Forms.RadioButton();
            this.pnlWhereToEat = new System.Windows.Forms.Panel();
            this.rdbTakeAway = new System.Windows.Forms.RadioButton();
            this.rdbEatHere = new System.Windows.Forms.RadioButton();
            this.btnOrder = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.pnlSize.SuspendLayout();
            this.pnlToppings.SuspendLayout();
            this.pnlOrderSummary.SuspendLayout();
            this.pnlCrustType.SuspendLayout();
            this.pnlWhereToEat.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Nirmala UI", 36F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(287, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(513, 81);
            this.label1.TabIndex = 0;
            this.label1.Text = "Make Your Order";
            // 
            // pnlSize
            // 
            this.pnlSize.BackColor = System.Drawing.Color.Transparent;
            this.pnlSize.Controls.Add(this.rdbSizeLarge);
            this.pnlSize.Controls.Add(this.rdbSizeMeduim);
            this.pnlSize.Controls.Add(this.rdbSizeSmall);
            this.pnlSize.Location = new System.Drawing.Point(225, 128);
            this.pnlSize.Name = "pnlSize";
            this.pnlSize.Size = new System.Drawing.Size(143, 129);
            this.pnlSize.TabIndex = 1;
            // 
            // rdbSizeLarge
            // 
            this.rdbSizeLarge.AutoSize = true;
            this.rdbSizeLarge.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbSizeLarge.ForeColor = System.Drawing.Color.White;
            this.rdbSizeLarge.Location = new System.Drawing.Point(13, 102);
            this.rdbSizeLarge.Name = "rdbSizeLarge";
            this.rdbSizeLarge.Size = new System.Drawing.Size(78, 24);
            this.rdbSizeLarge.TabIndex = 2;
            this.rdbSizeLarge.TabStop = true;
            this.rdbSizeLarge.Tag = "40";
            this.rdbSizeLarge.Text = "Large";
            this.rdbSizeLarge.UseVisualStyleBackColor = true;
            this.rdbSizeLarge.CheckedChanged += new System.EventHandler(this.rdbSizeLarge_CheckedChanged);
            // 
            // rdbSizeMeduim
            // 
            this.rdbSizeMeduim.AutoSize = true;
            this.rdbSizeMeduim.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbSizeMeduim.ForeColor = System.Drawing.Color.White;
            this.rdbSizeMeduim.Location = new System.Drawing.Point(13, 64);
            this.rdbSizeMeduim.Name = "rdbSizeMeduim";
            this.rdbSizeMeduim.Size = new System.Drawing.Size(95, 24);
            this.rdbSizeMeduim.TabIndex = 1;
            this.rdbSizeMeduim.TabStop = true;
            this.rdbSizeMeduim.Tag = "30";
            this.rdbSizeMeduim.Text = "Meduim";
            this.rdbSizeMeduim.UseVisualStyleBackColor = true;
            this.rdbSizeMeduim.CheckedChanged += new System.EventHandler(this.rdbSizeMeduim_CheckedChanged);
            // 
            // rdbSizeSmall
            // 
            this.rdbSizeSmall.AutoSize = true;
            this.rdbSizeSmall.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbSizeSmall.ForeColor = System.Drawing.Color.White;
            this.rdbSizeSmall.Location = new System.Drawing.Point(13, 26);
            this.rdbSizeSmall.Name = "rdbSizeSmall";
            this.rdbSizeSmall.Size = new System.Drawing.Size(77, 24);
            this.rdbSizeSmall.TabIndex = 0;
            this.rdbSizeSmall.TabStop = true;
            this.rdbSizeSmall.Tag = "20";
            this.rdbSizeSmall.Text = "Small";
            this.rdbSizeSmall.UseVisualStyleBackColor = true;
            this.rdbSizeSmall.CheckedChanged += new System.EventHandler(this.rdbSizeSmall_CheckedChanged);
            // 
            // pnlToppings
            // 
            this.pnlToppings.BackColor = System.Drawing.Color.Transparent;
            this.pnlToppings.Controls.Add(this.chkGreenPeppers);
            this.pnlToppings.Controls.Add(this.chkOlives);
            this.pnlToppings.Controls.Add(this.chkOnion);
            this.pnlToppings.Controls.Add(this.chkTomatos);
            this.pnlToppings.Controls.Add(this.chkMushrooms);
            this.pnlToppings.Controls.Add(this.chkExtraCheese);
            this.pnlToppings.Location = new System.Drawing.Point(384, 128);
            this.pnlToppings.Name = "pnlToppings";
            this.pnlToppings.Size = new System.Drawing.Size(404, 126);
            this.pnlToppings.TabIndex = 2;
            // 
            // chkGreenPeppers
            // 
            this.chkGreenPeppers.AutoSize = true;
            this.chkGreenPeppers.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkGreenPeppers.ForeColor = System.Drawing.Color.White;
            this.chkGreenPeppers.Location = new System.Drawing.Point(210, 103);
            this.chkGreenPeppers.Name = "chkGreenPeppers";
            this.chkGreenPeppers.Size = new System.Drawing.Size(157, 24);
            this.chkGreenPeppers.TabIndex = 5;
            this.chkGreenPeppers.Tag = "5";
            this.chkGreenPeppers.Text = "Green Peppers";
            this.chkGreenPeppers.UseVisualStyleBackColor = true;
            this.chkGreenPeppers.CheckedChanged += new System.EventHandler(this.chkGreenPeppers_CheckedChanged);
            // 
            // chkOlives
            // 
            this.chkOlives.AutoSize = true;
            this.chkOlives.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkOlives.ForeColor = System.Drawing.Color.White;
            this.chkOlives.Location = new System.Drawing.Point(210, 65);
            this.chkOlives.Name = "chkOlives";
            this.chkOlives.Size = new System.Drawing.Size(73, 20);
            this.chkOlives.TabIndex = 4;
            this.chkOlives.Tag = "5";
            this.chkOlives.Text = "Olives";
            this.chkOlives.UseVisualStyleBackColor = true;
            this.chkOlives.CheckedChanged += new System.EventHandler(this.chkOlives_CheckedChanged);
            // 
            // chkOnion
            // 
            this.chkOnion.AutoSize = true;
            this.chkOnion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkOnion.ForeColor = System.Drawing.Color.White;
            this.chkOnion.Location = new System.Drawing.Point(210, 27);
            this.chkOnion.Name = "chkOnion";
            this.chkOnion.Size = new System.Drawing.Size(80, 24);
            this.chkOnion.TabIndex = 3;
            this.chkOnion.Tag = "5";
            this.chkOnion.Text = "Onion";
            this.chkOnion.UseVisualStyleBackColor = true;
            this.chkOnion.CheckedChanged += new System.EventHandler(this.chkOnion_CheckedChanged);
            // 
            // chkTomatos
            // 
            this.chkTomatos.AutoSize = true;
            this.chkTomatos.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkTomatos.ForeColor = System.Drawing.Color.White;
            this.chkTomatos.Location = new System.Drawing.Point(26, 102);
            this.chkTomatos.Name = "chkTomatos";
            this.chkTomatos.Size = new System.Drawing.Size(103, 24);
            this.chkTomatos.TabIndex = 2;
            this.chkTomatos.Tag = "5";
            this.chkTomatos.Text = "Tomatos";
            this.chkTomatos.UseVisualStyleBackColor = true;
            this.chkTomatos.CheckedChanged += new System.EventHandler(this.chkTomatos_CheckedChanged);
            // 
            // chkMushrooms
            // 
            this.chkMushrooms.AutoSize = true;
            this.chkMushrooms.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkMushrooms.ForeColor = System.Drawing.Color.White;
            this.chkMushrooms.Location = new System.Drawing.Point(26, 64);
            this.chkMushrooms.Name = "chkMushrooms";
            this.chkMushrooms.Size = new System.Drawing.Size(128, 24);
            this.chkMushrooms.TabIndex = 1;
            this.chkMushrooms.Tag = "5";
            this.chkMushrooms.Text = "Mushrooms";
            this.chkMushrooms.UseVisualStyleBackColor = true;
            this.chkMushrooms.CheckedChanged += new System.EventHandler(this.chkMushrooms_CheckedChanged);
            // 
            // chkExtraCheese
            // 
            this.chkExtraCheese.AutoSize = true;
            this.chkExtraCheese.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkExtraCheese.ForeColor = System.Drawing.Color.White;
            this.chkExtraCheese.Location = new System.Drawing.Point(26, 26);
            this.chkExtraCheese.Name = "chkExtraCheese";
            this.chkExtraCheese.Size = new System.Drawing.Size(144, 24);
            this.chkExtraCheese.TabIndex = 0;
            this.chkExtraCheese.Tag = "5";
            this.chkExtraCheese.Text = "Extra Cheese";
            this.chkExtraCheese.UseVisualStyleBackColor = true;
            this.chkExtraCheese.CheckedChanged += new System.EventHandler(this.chkExtraCheese_CheckedChanged);
            // 
            // pnlOrderSummary
            // 
            this.pnlOrderSummary.BackColor = System.Drawing.Color.Transparent;
            this.pnlOrderSummary.Controls.Add(this.lblTotalPrice);
            this.pnlOrderSummary.Controls.Add(this.label15);
            this.pnlOrderSummary.Controls.Add(this.lblWhereToEatChoise);
            this.pnlOrderSummary.Controls.Add(this.lblCrustTypeChoise);
            this.pnlOrderSummary.Controls.Add(this.label12);
            this.pnlOrderSummary.Controls.Add(this.label11);
            this.pnlOrderSummary.Controls.Add(this.lblToppingsChoise);
            this.pnlOrderSummary.Controls.Add(this.lblSizeChoise);
            this.pnlOrderSummary.Controls.Add(this.label8);
            this.pnlOrderSummary.Controls.Add(this.label7);
            this.pnlOrderSummary.Location = new System.Drawing.Point(804, 151);
            this.pnlOrderSummary.Name = "pnlOrderSummary";
            this.pnlOrderSummary.Size = new System.Drawing.Size(307, 408);
            this.pnlOrderSummary.TabIndex = 3;
            // 
            // lblTotalPrice
            // 
            this.lblTotalPrice.AutoSize = true;
            this.lblTotalPrice.Font = new System.Drawing.Font("Segoe Print", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPrice.ForeColor = System.Drawing.Color.Lime;
            this.lblTotalPrice.Location = new System.Drawing.Point(122, 303);
            this.lblTotalPrice.Name = "lblTotalPrice";
            this.lblTotalPrice.Size = new System.Drawing.Size(43, 65);
            this.lblTotalPrice.TabIndex = 21;
            this.lblTotalPrice.Tag = "0";
            this.lblTotalPrice.Text = " ";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("MV Boli", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.White;
            this.label15.Location = new System.Drawing.Point(3, 278);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(114, 22);
            this.label15.TabIndex = 20;
            this.label15.Text = "Total Price:";
            // 
            // lblWhereToEatChoise
            // 
            this.lblWhereToEatChoise.AutoSize = true;
            this.lblWhereToEatChoise.Font = new System.Drawing.Font("MV Boli", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWhereToEatChoise.ForeColor = System.Drawing.Color.White;
            this.lblWhereToEatChoise.Location = new System.Drawing.Point(154, 249);
            this.lblWhereToEatChoise.Name = "lblWhereToEatChoise";
            this.lblWhereToEatChoise.Size = new System.Drawing.Size(49, 22);
            this.lblWhereToEatChoise.TabIndex = 19;
            this.lblWhereToEatChoise.Text = "none";
            this.lblWhereToEatChoise.Click += new System.EventHandler(this.lblWhereToEatChoise_Click);
            // 
            // lblCrustTypeChoise
            // 
            this.lblCrustTypeChoise.AutoSize = true;
            this.lblCrustTypeChoise.Font = new System.Drawing.Font("MV Boli", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCrustTypeChoise.ForeColor = System.Drawing.Color.White;
            this.lblCrustTypeChoise.Location = new System.Drawing.Point(129, 214);
            this.lblCrustTypeChoise.Name = "lblCrustTypeChoise";
            this.lblCrustTypeChoise.Size = new System.Drawing.Size(49, 22);
            this.lblCrustTypeChoise.TabIndex = 18;
            this.lblCrustTypeChoise.Text = "none";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("MV Boli", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.White;
            this.label12.Location = new System.Drawing.Point(3, 246);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(140, 22);
            this.label12.TabIndex = 17;
            this.label12.Text = "Where To Eat:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("MV Boli", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.White;
            this.label11.Location = new System.Drawing.Point(3, 214);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(115, 22);
            this.label11.TabIndex = 16;
            this.label11.Text = "Crust Type:";
            // 
            // lblToppingsChoise
            // 
            this.lblToppingsChoise.Font = new System.Drawing.Font("MV Boli", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblToppingsChoise.ForeColor = System.Drawing.Color.White;
            this.lblToppingsChoise.Location = new System.Drawing.Point(22, 102);
            this.lblToppingsChoise.Name = "lblToppingsChoise";
            this.lblToppingsChoise.Size = new System.Drawing.Size(271, 112);
            this.lblToppingsChoise.TabIndex = 15;
            this.lblToppingsChoise.Text = "none";
            this.lblToppingsChoise.Click += new System.EventHandler(this.lblToppingsChoise_Click);
            // 
            // lblSizeChoise
            // 
            this.lblSizeChoise.AutoSize = true;
            this.lblSizeChoise.Font = new System.Drawing.Font("MV Boli", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSizeChoise.ForeColor = System.Drawing.Color.White;
            this.lblSizeChoise.Location = new System.Drawing.Point(61, 37);
            this.lblSizeChoise.Name = "lblSizeChoise";
            this.lblSizeChoise.Size = new System.Drawing.Size(10, 22);
            this.lblSizeChoise.TabIndex = 14;
            this.lblSizeChoise.Text = "\r\n";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("MV Boli", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(3, 75);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(93, 22);
            this.label8.TabIndex = 13;
            this.label8.Text = "Toppings:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("MV Boli", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(3, 37);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(52, 22);
            this.label7.TabIndex = 12;
            this.label7.Text = "Size:";
            // 
            // pnlCrustType
            // 
            this.pnlCrustType.BackColor = System.Drawing.Color.Transparent;
            this.pnlCrustType.Controls.Add(this.rdbCrustThink);
            this.pnlCrustType.Controls.Add(this.rdbCrustThin);
            this.pnlCrustType.Location = new System.Drawing.Point(225, 323);
            this.pnlCrustType.Name = "pnlCrustType";
            this.pnlCrustType.Size = new System.Drawing.Size(162, 110);
            this.pnlCrustType.TabIndex = 4;
            // 
            // rdbCrustThink
            // 
            this.rdbCrustThink.AutoSize = true;
            this.rdbCrustThink.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbCrustThink.ForeColor = System.Drawing.Color.White;
            this.rdbCrustThink.Location = new System.Drawing.Point(13, 65);
            this.rdbCrustThink.Name = "rdbCrustThink";
            this.rdbCrustThink.Size = new System.Drawing.Size(127, 24);
            this.rdbCrustThink.TabIndex = 2;
            this.rdbCrustThink.TabStop = true;
            this.rdbCrustThink.Tag = "10";
            this.rdbCrustThink.Text = "Think Crust";
            this.rdbCrustThink.UseVisualStyleBackColor = true;
            this.rdbCrustThink.CheckedChanged += new System.EventHandler(this.rdbCrustThink_CheckedChanged);
            // 
            // rdbCrustThin
            // 
            this.rdbCrustThin.AutoSize = true;
            this.rdbCrustThin.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbCrustThin.ForeColor = System.Drawing.Color.White;
            this.rdbCrustThin.Location = new System.Drawing.Point(13, 27);
            this.rdbCrustThin.Name = "rdbCrustThin";
            this.rdbCrustThin.Size = new System.Drawing.Size(118, 24);
            this.rdbCrustThin.TabIndex = 1;
            this.rdbCrustThin.TabStop = true;
            this.rdbCrustThin.Tag = "0";
            this.rdbCrustThin.Text = "Thin Crust";
            this.rdbCrustThin.UseVisualStyleBackColor = true;
            this.rdbCrustThin.CheckedChanged += new System.EventHandler(this.rdbCrustThin_CheckedChanged);
            // 
            // pnlWhereToEat
            // 
            this.pnlWhereToEat.BackColor = System.Drawing.Color.Transparent;
            this.pnlWhereToEat.Controls.Add(this.rdbTakeAway);
            this.pnlWhereToEat.Controls.Add(this.rdbEatHere);
            this.pnlWhereToEat.Location = new System.Drawing.Point(410, 322);
            this.pnlWhereToEat.Name = "pnlWhereToEat";
            this.pnlWhereToEat.Size = new System.Drawing.Size(316, 114);
            this.pnlWhereToEat.TabIndex = 5;
            // 
            // rdbTakeAway
            // 
            this.rdbTakeAway.AutoSize = true;
            this.rdbTakeAway.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbTakeAway.ForeColor = System.Drawing.Color.White;
            this.rdbTakeAway.Location = new System.Drawing.Point(180, 50);
            this.rdbTakeAway.Name = "rdbTakeAway";
            this.rdbTakeAway.Size = new System.Drawing.Size(120, 24);
            this.rdbTakeAway.TabIndex = 4;
            this.rdbTakeAway.TabStop = true;
            this.rdbTakeAway.Text = "Take Away";
            this.rdbTakeAway.UseVisualStyleBackColor = true;
            this.rdbTakeAway.CheckedChanged += new System.EventHandler(this.rdbTakeAway_CheckedChanged);
            // 
            // rdbEatHere
            // 
            this.rdbEatHere.AutoSize = true;
            this.rdbEatHere.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbEatHere.ForeColor = System.Drawing.Color.White;
            this.rdbEatHere.Location = new System.Drawing.Point(22, 50);
            this.rdbEatHere.Name = "rdbEatHere";
            this.rdbEatHere.Size = new System.Drawing.Size(71, 24);
            this.rdbEatHere.TabIndex = 3;
            this.rdbEatHere.TabStop = true;
            this.rdbEatHere.Text = "Here";
            this.rdbEatHere.UseVisualStyleBackColor = true;
            this.rdbEatHere.CheckedChanged += new System.EventHandler(this.rdbEatHere_CheckedChanged);
            // 
            // btnOrder
            // 
            this.btnOrder.BackColor = System.Drawing.Color.DarkGray;
            this.btnOrder.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOrder.ForeColor = System.Drawing.Color.Snow;
            this.btnOrder.Location = new System.Drawing.Point(420, 457);
            this.btnOrder.Name = "btnOrder";
            this.btnOrder.Size = new System.Drawing.Size(122, 50);
            this.btnOrder.TabIndex = 6;
            this.btnOrder.Text = "Order Pizza";
            this.btnOrder.UseVisualStyleBackColor = false;
            this.btnOrder.Click += new System.EventHandler(this.btnOrder_Click);
            this.btnOrder.MouseEnter += new System.EventHandler(this.btnOrder_MouseEnter);
            this.btnOrder.MouseMove += new System.Windows.Forms.MouseEventHandler(this.btnOrder_MouseMove);
            this.btnOrder.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnOrder_MouseUp);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.DarkGray;
            this.btnReset.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.ForeColor = System.Drawing.Color.Snow;
            this.btnReset.Location = new System.Drawing.Point(570, 457);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(122, 50);
            this.btnReset.TabIndex = 0;
            this.btnReset.Text = "Reset Form";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            this.btnReset.MouseEnter += new System.EventHandler(this.btnReset_MouseEnter);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("MV Boli", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(252, 116);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 26);
            this.label2.TabIndex = 8;
            this.label2.Text = "Size";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("MV Boli", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Red;
            this.label3.Location = new System.Drawing.Point(234, 306);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(128, 26);
            this.label3.TabIndex = 9;
            this.label3.Text = "Crust Type";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("MV Boli", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Location = new System.Drawing.Point(439, 113);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(99, 26);
            this.label4.TabIndex = 10;
            this.label4.Text = "Toppings";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("MV Boli", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Red;
            this.label5.Location = new System.Drawing.Point(454, 307);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(160, 26);
            this.label5.TabIndex = 11;
            this.label5.Text = "Where To Eat";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("MV Boli", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Red;
            this.label6.Location = new System.Drawing.Point(882, 135);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(175, 26);
            this.label6.TabIndex = 9;
            this.label6.Text = "Order Summary";
            // 
            // frmOrder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1121, 529);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnOrder);
            this.Controls.Add(this.pnlWhereToEat);
            this.Controls.Add(this.pnlCrustType);
            this.Controls.Add(this.pnlOrderSummary);
            this.Controls.Add(this.pnlToppings);
            this.Controls.Add(this.pnlSize);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmOrder";
            this.Text = "Pizza Order";
            this.Load += new System.EventHandler(this.frmOrder_Load);
            this.pnlSize.ResumeLayout(false);
            this.pnlSize.PerformLayout();
            this.pnlToppings.ResumeLayout(false);
            this.pnlToppings.PerformLayout();
            this.pnlOrderSummary.ResumeLayout(false);
            this.pnlOrderSummary.PerformLayout();
            this.pnlCrustType.ResumeLayout(false);
            this.pnlCrustType.PerformLayout();
            this.pnlWhereToEat.ResumeLayout(false);
            this.pnlWhereToEat.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnlSize;
        private System.Windows.Forms.Panel pnlToppings;
        private System.Windows.Forms.Panel pnlOrderSummary;
        private System.Windows.Forms.Panel pnlCrustType;
        private System.Windows.Forms.Panel pnlWhereToEat;
        private System.Windows.Forms.Button btnOrder;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton rdbSizeLarge;
        private System.Windows.Forms.RadioButton rdbSizeMeduim;
        private System.Windows.Forms.RadioButton rdbSizeSmall;
        private System.Windows.Forms.RadioButton rdbCrustThink;
        private System.Windows.Forms.RadioButton rdbCrustThin;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.CheckBox chkGreenPeppers;
        private System.Windows.Forms.CheckBox chkOlives;
        private System.Windows.Forms.CheckBox chkOnion;
        private System.Windows.Forms.CheckBox chkTomatos;
        private System.Windows.Forms.CheckBox chkMushrooms;
        private System.Windows.Forms.CheckBox chkExtraCheese;
        private System.Windows.Forms.RadioButton rdbTakeAway;
        private System.Windows.Forms.RadioButton rdbEatHere;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lblToppingsChoise;
        private System.Windows.Forms.Label lblSizeChoise;
        private System.Windows.Forms.Label lblTotalPrice;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label lblWhereToEatChoise;
        private System.Windows.Forms.Label lblCrustTypeChoise;
    }
}

