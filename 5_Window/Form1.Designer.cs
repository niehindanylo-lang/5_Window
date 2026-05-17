namespace _5_Window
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

        private void InitializeComponent()
        {
            this.lblWidth = new System.Windows.Forms.Label();
            this.lblHeight = new System.Windows.Forms.Label();
            this.lblCm1 = new System.Windows.Forms.Label();
            this.lblCm2 = new System.Windows.Forms.Label();
            this.txtWidth = new System.Windows.Forms.TextBox();
            this.txtHeight = new System.Windows.Forms.TextBox();
            this.grpGlass = new System.Windows.Forms.GroupBox();
            this.lblPriceDouble = new System.Windows.Forms.Label();
            this.lblPriceSingle = new System.Windows.Forms.Label();
            this.rbtDouble = new System.Windows.Forms.RadioButton();
            this.rbtSingle = new System.Windows.Forms.RadioButton();
            this.grpOptions = new System.Windows.Forms.GroupBox();
            this.lblPriceDelivery = new System.Windows.Forms.Label();
            this.lblPriceEbb = new System.Windows.Forms.Label();
            this.lblPriceSill = new System.Windows.Forms.Label();
            this.chkDelivery = new System.Windows.Forms.CheckBox();
            this.chkEbb = new System.Windows.Forms.CheckBox();
            this.chkSill = new System.Windows.Forms.CheckBox();
            this.lblCostText = new System.Windows.Forms.Label();
            this.lblTotalCost = new System.Windows.Forms.Label();
            this.btnCalc = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.grpGlass.SuspendLayout();
            this.grpOptions.SuspendLayout();
            this.SuspendLayout();

            this.lblWidth.AutoSize = true;
            this.lblWidth.Location = new System.Drawing.Point(30, 30);
            this.lblWidth.Name = "lblWidth";
            this.lblWidth.Size = new System.Drawing.Size(73, 20);
            this.lblWidth.TabIndex = 0;
            this.lblWidth.Text = "Ширина:";

            this.txtWidth.Location = new System.Drawing.Point(120, 27);
            this.txtWidth.Name = "txtWidth";
            this.txtWidth.Size = new System.Drawing.Size(100, 26);
            this.txtWidth.TabIndex = 1;

            this.lblCm1.AutoSize = true;
            this.lblCm1.Location = new System.Drawing.Point(230, 30);
            this.lblCm1.Name = "lblCm1";
            this.lblCm1.Size = new System.Drawing.Size(29, 20);
            this.lblCm1.TabIndex = 2;
            this.lblCm1.Text = "см";

            this.lblHeight.AutoSize = true;
            this.lblHeight.Location = new System.Drawing.Point(30, 75);
            this.lblHeight.Name = "lblHeight";
            this.lblHeight.Size = new System.Drawing.Size(69, 20);
            this.lblHeight.TabIndex = 3;
            this.lblHeight.Text = "Висота:";

            this.txtHeight.Location = new System.Drawing.Point(120, 72);
            this.txtHeight.Name = "txtHeight";
            this.txtHeight.Size = new System.Drawing.Size(100, 26);
            this.txtHeight.TabIndex = 4;

            this.lblCm2.AutoSize = true;
            this.lblCm2.Location = new System.Drawing.Point(230, 75);
            this.lblCm2.Name = "lblCm2";
            this.lblCm2.Size = new System.Drawing.Size(29, 20);
            this.lblCm2.TabIndex = 5;
            this.lblCm2.Text = "см";

            this.grpGlass.Controls.Add(this.lblPriceDouble);
            this.grpGlass.Controls.Add(this.lblPriceSingle);
            this.grpGlass.Controls.Add(this.rbtDouble);
            this.grpGlass.Controls.Add(this.rbtSingle);
            this.grpGlass.Location = new System.Drawing.Point(30, 120);
            this.grpGlass.Name = "grpGlass";
            this.grpGlass.Size = new System.Drawing.Size(260, 140);
            this.grpGlass.TabIndex = 6;
            this.grpGlass.TabStop = false;
            this.grpGlass.Text = "Склопакет";

            this.rbtSingle.AutoSize = true;
            this.rbtSingle.Checked = true;
            this.rbtSingle.Location = new System.Drawing.Point(15, 35);
            this.rbtSingle.Name = "rbtSingle";
            this.rbtSingle.Size = new System.Drawing.Size(140, 24);
            this.rbtSingle.TabIndex = 0;
            this.rbtSingle.TabStop = true;
            this.rbtSingle.Text = "однокамерний";
            this.rbtSingle.UseVisualStyleBackColor = true;

            this.lblPriceSingle.AutoSize = true;
            this.lblPriceSingle.ForeColor = System.Drawing.Color.Gray;
            this.lblPriceSingle.Location = new System.Drawing.Point(165, 37);
            this.lblPriceSingle.Name = "lblPriceSingle";
            this.lblPriceSingle.Size = new System.Drawing.Size(84, 20);
            this.lblPriceSingle.TabIndex = 2;
            this.lblPriceSingle.Text = "250 грн/м²";

            this.rbtDouble.AutoSize = true;
            this.rbtDouble.Location = new System.Drawing.Point(15, 85);
            this.rbtDouble.Name = "rbtDouble";
            this.rbtDouble.Size = new System.Drawing.Size(131, 24);
            this.rbtDouble.TabIndex = 1;
            this.rbtDouble.Text = "двокамерний";
            this.rbtDouble.UseVisualStyleBackColor = true;

            this.lblPriceDouble.AutoSize = true;
            this.lblPriceDouble.ForeColor = System.Drawing.Color.Gray;
            this.lblPriceDouble.Location = new System.Drawing.Point(165, 87);
            this.lblPriceDouble.Name = "lblPriceDouble";
            this.lblPriceDouble.Size = new System.Drawing.Size(84, 20);
            this.lblPriceDouble.TabIndex = 3;
            this.lblPriceDouble.Text = "300 грн/м²";

            this.grpOptions.Controls.Add(this.lblPriceDelivery);
            this.grpOptions.Controls.Add(this.lblPriceEbb);
            this.grpOptions.Controls.Add(this.lblPriceSill);
            this.grpOptions.Controls.Add(this.chkDelivery);
            this.grpOptions.Controls.Add(this.chkEbb);
            this.grpOptions.Controls.Add(this.chkSill);
            this.grpOptions.Location = new System.Drawing.Point(310, 120);
            this.grpOptions.Name = "grpOptions";
            this.grpOptions.Size = new System.Drawing.Size(260, 140);
            this.grpOptions.TabIndex = 7;
            this.grpOptions.TabStop = false;
            this.grpOptions.Text = "Додатково";

            this.chkSill.AutoSize = true;
            this.chkSill.Location = new System.Drawing.Point(15, 35);
            this.chkSill.Name = "chkSill";
            this.chkSill.Size = new System.Drawing.Size(111, 24);
            this.chkSill.TabIndex = 0;
            this.chkSill.Text = "підвіконня";
            this.chkSill.UseVisualStyleBackColor = true;

            this.lblPriceSill.AutoSize = true;
            this.lblPriceSill.ForeColor = System.Drawing.Color.Gray;
            this.lblPriceSill.Location = new System.Drawing.Point(155, 36);
            this.lblPriceSill.Name = "lblPriceSill";
            this.lblPriceSill.Size = new System.Drawing.Size(72, 20);
            this.lblPriceSill.TabIndex = 3;
            this.lblPriceSill.Text = "+100 грн";

            this.chkEbb.AutoSize = true;
            this.chkEbb.Location = new System.Drawing.Point(15, 70);
            this.chkEbb.Name = "chkEbb";
            this.chkEbb.Size = new System.Drawing.Size(68, 24);
            this.chkEbb.TabIndex = 1;
            this.chkEbb.Text = "відлив";
            this.chkEbb.UseVisualStyleBackColor = true;

            this.lblPriceEbb.AutoSize = true;
            this.lblPriceEbb.ForeColor = System.Drawing.Color.Gray;
            this.lblPriceEbb.Location = new System.Drawing.Point(155, 71);
            this.lblPriceEbb.Name = "lblPriceEbb";
            this.lblPriceEbb.Size = new System.Drawing.Size(63, 20);
            this.lblPriceEbb.TabIndex = 4;
            this.lblPriceEbb.Text = "+70 грн";

            this.chkDelivery.AutoSize = true;
            this.chkDelivery.Location = new System.Drawing.Point(15, 105);
            this.chkDelivery.Name = "chkDelivery";
            this.chkDelivery.Size = new System.Drawing.Size(101, 24);
            this.chkDelivery.TabIndex = 2;
            this.chkDelivery.Text = "доставка";
            this.chkDelivery.UseVisualStyleBackColor = true;

            this.lblPriceDelivery.AutoSize = true;
            this.lblPriceDelivery.ForeColor = System.Drawing.Color.Gray;
            this.lblPriceDelivery.Location = new System.Drawing.Point(155, 106);
            this.lblPriceDelivery.Name = "lblPriceDelivery";
            this.lblPriceDelivery.Size = new System.Drawing.Size(63, 20);
            this.lblPriceDelivery.TabIndex = 5;
            this.lblPriceDelivery.Text = "+50 грн";

            this.lblCostText.AutoSize = true;
            this.lblCostText.Location = new System.Drawing.Point(30, 285);
            this.lblCostText.Name = "lblCostText";
            this.lblCostText.Size = new System.Drawing.Size(81, 20);
            this.lblCostText.TabIndex = 8;
            this.lblCostText.Text = "Вартість:";

            this.lblTotalCost.AutoSize = true;
            this.lblTotalCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTotalCost.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTotalCost.Location = new System.Drawing.Point(120, 285);
            this.lblTotalCost.Name = "lblTotalCost";
            this.lblTotalCost.Size = new System.Drawing.Size(0, 20);
            this.lblTotalCost.TabIndex = 9;

            this.btnCalc.Location = new System.Drawing.Point(30, 325);
            this.btnCalc.Name = "btnCalc";
            this.btnCalc.Size = new System.Drawing.Size(240, 40);
            this.btnCalc.TabIndex = 10;
            this.btnCalc.Text = "Розрахунок";
            this.btnCalc.UseVisualStyleBackColor = true;
            this.btnCalc.Click += new System.EventHandler(this.btnCalc_Click);

            this.btnExit.Location = new System.Drawing.Point(310, 325);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(260, 40);
            this.btnExit.TabIndex = 11;
            this.btnExit.Text = "Вихід";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(604, 395);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnCalc);
            this.Controls.Add(this.lblTotalCost);
            this.Controls.Add(this.lblCostText);
            this.Controls.Add(this.grpOptions);
            this.Controls.Add(this.grpGlass);
            this.Controls.Add(this.txtHeight);
            this.Controls.Add(this.txtWidth);
            this.Controls.Add(this.lblCm2);
            this.Controls.Add(this.lblHeight);
            this.Controls.Add(this.lblCm1);
            this.Controls.Add(this.lblWidth);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Склопакет";
            this.grpGlass.ResumeLayout(false);
            this.grpGlass.PerformLayout();
            this.grpOptions.ResumeLayout(false);
            this.grpOptions.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblWidth;
        private System.Windows.Forms.Label lblHeight;
        private System.Windows.Forms.Label lblCm1;
        private System.Windows.Forms.Label lblCm2;
        private System.Windows.Forms.TextBox txtWidth;
        private System.Windows.Forms.TextBox txtHeight;
        private System.Windows.Forms.GroupBox grpGlass;
        private System.Windows.Forms.RadioButton rbtDouble;
        private System.Windows.Forms.RadioButton rbtSingle;
        private System.Windows.Forms.Label lblPriceDouble;
        private System.Windows.Forms.Label lblPriceSingle;
        private System.Windows.Forms.GroupBox grpOptions;
        private System.Windows.Forms.CheckBox chkDelivery;
        private System.Windows.Forms.CheckBox chkEbb;
        private System.Windows.Forms.CheckBox chkSill;
        private System.Windows.Forms.Label lblPriceDelivery;
        private System.Windows.Forms.Label lblPriceEbb;
        private System.Windows.Forms.Label lblPriceSill;
        private System.Windows.Forms.Label lblCostText;
        private System.Windows.Forms.Label lblTotalCost;
        private System.Windows.Forms.Button btnCalc;
        private System.Windows.Forms.Button btnExit;
    }
}