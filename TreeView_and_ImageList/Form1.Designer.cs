namespace TreeView_and_ImageList
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            System.Windows.Forms.TreeNode treeNode13 = new System.Windows.Forms.TreeNode("Ahmed");
            System.Windows.Forms.TreeNode treeNode14 = new System.Windows.Forms.TreeNode("Mohamed");
            System.Windows.Forms.TreeNode treeNode15 = new System.Windows.Forms.TreeNode("Eman");
            System.Windows.Forms.TreeNode treeNode16 = new System.Windows.Forms.TreeNode("Fayroz");
            System.Windows.Forms.TreeNode treeNode17 = new System.Windows.Forms.TreeNode("Rashida");
            System.Windows.Forms.TreeNode treeNode18 = new System.Windows.Forms.TreeNode("Amal");
            System.Windows.Forms.TreeNode treeNode19 = new System.Windows.Forms.TreeNode("Emad", new System.Windows.Forms.TreeNode[] {
            treeNode13,
            treeNode14,
            treeNode15,
            treeNode16,
            treeNode17,
            treeNode18});
            System.Windows.Forms.TreeNode treeNode20 = new System.Windows.Forms.TreeNode("Mohamed");
            System.Windows.Forms.TreeNode treeNode21 = new System.Windows.Forms.TreeNode("Mona");
            System.Windows.Forms.TreeNode treeNode22 = new System.Windows.Forms.TreeNode("Asmaa");
            System.Windows.Forms.TreeNode treeNode23 = new System.Windows.Forms.TreeNode("Wafaa");
            System.Windows.Forms.TreeNode treeNode24 = new System.Windows.Forms.TreeNode("Hanan", new System.Windows.Forms.TreeNode[] {
            treeNode20,
            treeNode21,
            treeNode22,
            treeNode23});
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "female.png");
            this.imageList1.Images.SetKeyName(1, "male.png");
            // 
            // treeView1
            // 
            this.treeView1.CheckBoxes = true;
            this.treeView1.ImageIndex = 0;
            this.treeView1.ImageList = this.imageList1;
            this.treeView1.Location = new System.Drawing.Point(87, 11);
            this.treeView1.Name = "treeView1";
            treeNode13.ImageIndex = 1;
            treeNode13.Name = "Node2";
            treeNode13.Text = "Ahmed";
            treeNode14.ImageIndex = 1;
            treeNode14.Name = "Node3";
            treeNode14.Text = "Mohamed";
            treeNode15.Name = "Node4";
            treeNode15.Text = "Eman";
            treeNode16.Name = "Node5";
            treeNode16.Text = "Fayroz";
            treeNode17.Name = "Node7";
            treeNode17.Text = "Rashida";
            treeNode18.Name = "Node8";
            treeNode18.Text = "Amal";
            treeNode19.ImageIndex = 1;
            treeNode19.Name = "Node0";
            treeNode19.Text = "Emad";
            treeNode20.ImageIndex = 1;
            treeNode20.Name = "Node9";
            treeNode20.Text = "Mohamed";
            treeNode21.Name = "Node10";
            treeNode21.Text = "Mona";
            treeNode22.Name = "Node11";
            treeNode22.Text = "Asmaa";
            treeNode23.Name = "Node12";
            treeNode23.Text = "Wafaa";
            treeNode24.Name = "Node1";
            treeNode24.Text = "Hanan";
            this.treeView1.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode19,
            treeNode24});
            this.treeView1.SelectedImageIndex = 0;
            this.treeView1.Size = new System.Drawing.Size(615, 415);
            this.treeView1.TabIndex = 0;
            this.treeView1.AfterCheck += new System.Windows.Forms.TreeViewEventHandler(this.treeView1_AfterCheck);
            this.treeView1.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeView1_AfterSelect);
            this.treeView1.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.treeView1_MouseDoubleClick);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(14, 87);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(44, 43);
            this.button1.TabIndex = 0;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.treeView1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.TreeView treeView1;
        private System.Windows.Forms.Button button1;
    }
}

