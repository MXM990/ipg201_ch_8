namespace ipg201_ch_8
{

    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.drawPanel = new System.Windows.Forms.Panel();
            this.lblShape = new System.Windows.Forms.Label();
            this.cmbShape = new System.Windows.Forms.ComboBox();
            this.lblColor = new System.Windows.Forms.Label();
            this.cmbColor = new System.Windows.Forms.ComboBox();
            this.lblLocation = new System.Windows.Forms.Label();
            this.cmbLocation = new System.Windows.Forms.ComboBox();
            this.lblFill = new System.Windows.Forms.Label();
            this.cmbFill = new System.Windows.Forms.ComboBox();
            this.lblThickness = new System.Windows.Forms.Label();
            this.cmbThickness = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // drawPanel
            // 
            this.drawPanel.BackColor = System.Drawing.Color.White;
            this.drawPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.drawPanel.Location = new System.Drawing.Point(12, 12);
            this.drawPanel.Name = "drawPanel";
            this.drawPanel.Size = new System.Drawing.Size(420, 300);
            this.drawPanel.TabIndex = 0;
            this.drawPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.drawPanel_Paint);
            // 
            // lblShape
            // 
            this.lblShape.AutoSize = true;
            this.lblShape.Location = new System.Drawing.Point(450, 15);
            this.lblShape.Name = "lblShape";
            this.lblShape.Size = new System.Drawing.Size(37, 13);
            this.lblShape.Text = "الشكل:";
            // 
            // cmbShape
            // 
            this.cmbShape.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbShape.Items.AddRange(new object[] {
            "Line",
            "Rectangle",
            "Ellipse",
            "Circle"});
            this.cmbShape.Location = new System.Drawing.Point(450, 35);
            this.cmbShape.Name = "cmbShape";
            this.cmbShape.Size = new System.Drawing.Size(130, 21);
            this.cmbShape.TabIndex = 1;
            this.cmbShape.SelectedIndexChanged += new System.EventHandler(this.Combo_Changed);
            // 
            // lblColor
            // 
            this.lblColor.AutoSize = true;
            this.lblColor.Location = new System.Drawing.Point(450, 70);
            this.lblColor.Name = "lblColor";
            this.lblColor.Size = new System.Drawing.Size(33, 13);
            this.lblColor.Text = "اللون:";
            // 
            // cmbColor
            // 
            this.cmbColor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbColor.Items.AddRange(new object[] {
            "Red",
            "Blue",
            "Green",
            "Orange",
            "Purple"});
            this.cmbColor.Location = new System.Drawing.Point(450, 90);
            this.cmbColor.Name = "cmbColor";
            this.cmbColor.Size = new System.Drawing.Size(130, 21);
            this.cmbColor.TabIndex = 2;
            this.cmbColor.SelectedIndexChanged += new System.EventHandler(this.Combo_Changed);
            // 
            // lblLocation
            // 
            this.lblLocation.AutoSize = true;
            this.lblLocation.Location = new System.Drawing.Point(450, 125);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Size = new System.Drawing.Size(41, 13);
            this.lblLocation.Text = "المكان:";
            // 
            // cmbLocation
            // 
            this.cmbLocation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLocation.Items.AddRange(new object[] {
            "Top-Left",
            "Top-Right",
            "Center",
            "Bottom"});
            this.cmbLocation.Location = new System.Drawing.Point(450, 145);
            this.cmbLocation.Name = "cmbLocation";
            this.cmbLocation.Size = new System.Drawing.Size(130, 21);
            this.cmbLocation.TabIndex = 3;
            this.cmbLocation.SelectedIndexChanged += new System.EventHandler(this.Combo_Changed);
            // 
            // lblFill
            // 
            this.lblFill.AutoSize = true;
            this.lblFill.Location = new System.Drawing.Point(450, 180);
            this.lblFill.Name = "lblFill";
            this.lblFill.Size = new System.Drawing.Size(33, 13);
            this.lblFill.Text = "النوع:";
            // 
            // cmbFill
            // 
            this.cmbFill.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFill.Items.AddRange(new object[] {
            "عادي (مفرغ)",
            "مصمت (مملوء)"});
            this.cmbFill.Location = new System.Drawing.Point(450, 200);
            this.cmbFill.Name = "cmbFill";
            this.cmbFill.Size = new System.Drawing.Size(130, 21);
            this.cmbFill.TabIndex = 4;
            this.cmbFill.SelectedIndexChanged += new System.EventHandler(this.Combo_Changed);
            // 
            // lblThickness
            // 
            this.lblThickness.AutoSize = true;
            this.lblThickness.Location = new System.Drawing.Point(450, 235);
            this.lblThickness.Name = "lblThickness";
            this.lblThickness.Size = new System.Drawing.Size(64, 13);
            this.lblThickness.Text = "سماكة الخط:";
            // 
            // cmbThickness
            // 
            this.cmbThickness.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbThickness.Items.AddRange(new object[] {
            "1",
            "3",
            "5",
            "8"});
            this.cmbThickness.Location = new System.Drawing.Point(450, 255);
            this.cmbThickness.Name = "cmbThickness";
            this.cmbThickness.Size = new System.Drawing.Size(130, 21);
            this.cmbThickness.TabIndex = 5;
            this.cmbThickness.SelectedIndexChanged += new System.EventHandler(this.Combo_Changed);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 325);
            this.Controls.Add(this.cmbThickness);
            this.Controls.Add(this.lblThickness);
            this.Controls.Add(this.cmbFill);
            this.Controls.Add(this.lblFill);
            this.Controls.Add(this.cmbLocation);
            this.Controls.Add(this.lblLocation);
            this.Controls.Add(this.cmbColor);
            this.Controls.Add(this.lblColor);
            this.Controls.Add(this.cmbShape);
            this.Controls.Add(this.lblShape);
            this.Controls.Add(this.drawPanel);
            this.Name = "Form1";
            this.Text = "Simple Drawing App";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel drawPanel;
        private System.Windows.Forms.Label lblShape;
        private System.Windows.Forms.ComboBox cmbShape;
        private System.Windows.Forms.Label lblColor;
        private System.Windows.Forms.ComboBox cmbColor;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.ComboBox cmbLocation;
        private System.Windows.Forms.Label lblFill;
        private System.Windows.Forms.ComboBox cmbFill;
        private System.Windows.Forms.Label lblThickness;
        private System.Windows.Forms.ComboBox cmbThickness;
    }
}


