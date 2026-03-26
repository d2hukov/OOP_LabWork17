namespace Lab17_Variant5
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblType = new System.Windows.Forms.Label();
            this.comboTriangleType = new System.Windows.Forms.ComboBox();
            this.lblA = new System.Windows.Forms.Label();
            this.txtA = new System.Windows.Forms.TextBox();
            this.lblB = new System.Windows.Forms.Label();
            this.txtB = new System.Windows.Forms.TextBox();
            this.lblAngle = new System.Windows.Forms.Label();
            this.txtAngle = new System.Windows.Forms.TextBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Location = new System.Drawing.Point(24, 23);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(107, 16);
            this.lblType.TabIndex = 0;
            this.lblType.Text = "Тип трикутника:";
            // 
            // comboTriangleType
            // 
            this.comboTriangleType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboTriangleType.FormattingEnabled = true;
            this.comboTriangleType.Items.AddRange(new object[] {
            "Прямокутний",
            "Рівнобедрений",
            "Рівносторонній"});
            this.comboTriangleType.Location = new System.Drawing.Point(153, 20);
            this.comboTriangleType.Name = "comboTriangleType";
            this.comboTriangleType.Size = new System.Drawing.Size(179, 24);
            this.comboTriangleType.TabIndex = 1;
            this.comboTriangleType.SelectedIndexChanged += new System.EventHandler(this.comboTriangleType_SelectedIndexChanged);
            // 
            // lblA
            // 
            this.lblA.AutoSize = true;
            this.lblA.Location = new System.Drawing.Point(24, 65);
            this.lblA.Name = "lblA";
            this.lblA.Size = new System.Drawing.Size(68, 16);
            this.lblA.TabIndex = 2;
            this.lblA.Text = "Сторона1:";
            // 
            // txtA
            // 
            this.txtA.Location = new System.Drawing.Point(153, 62);
            this.txtA.Name = "txtA";
            this.txtA.Size = new System.Drawing.Size(179, 22);
            this.txtA.TabIndex = 3;
            // 
            // lblB
            // 
            this.lblB.AutoSize = true;
            this.lblB.Location = new System.Drawing.Point(24, 104);
            this.lblB.Name = "lblB";
            this.lblB.Size = new System.Drawing.Size(68, 16);
            this.lblB.TabIndex = 4;
            this.lblB.Text = "Сторона2:";
            // 
            // txtB
            // 
            this.txtB.Location = new System.Drawing.Point(153, 101);
            this.txtB.Name = "txtB";
            this.txtB.Size = new System.Drawing.Size(179, 22);
            this.txtB.TabIndex = 5;
            // 
            // lblAngle
            // 
            this.lblAngle.AutoSize = true;
            this.lblAngle.Location = new System.Drawing.Point(24, 143);
            this.lblAngle.Name = "lblAngle";
            this.lblAngle.Size = new System.Drawing.Size(37, 16);
            this.lblAngle.TabIndex = 6;
            this.lblAngle.Text = "Кут:";
            // 
            // txtAngle
            // 
            this.txtAngle.Location = new System.Drawing.Point(153, 140);
            this.txtAngle.Name = "txtAngle";
            this.txtAngle.Size = new System.Drawing.Size(179, 22);
            this.txtAngle.TabIndex = 7;
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(27, 184);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(305, 35);
            this.btnCalculate.TabIndex = 8;
            this.btnCalculate.Text = "Обчислити";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(27, 237);
            this.txtResult.Multiline = true;
            this.txtResult.Name = "txtResult";
            this.txtResult.ReadOnly = true;
            this.txtResult.Size = new System.Drawing.Size(305, 109);
            this.txtResult.TabIndex = 9;
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(363, 366);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.txtAngle);
            this.Controls.Add(this.lblAngle);
            this.Controls.Add(this.txtB);
            this.Controls.Add(this.lblB);
            this.Controls.Add(this.txtA);
            this.Controls.Add(this.lblA);
            this.Controls.Add(this.comboTriangleType);
            this.Controls.Add(this.lblType);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lab17 - Variant 5";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox comboTriangleType;
        private System.Windows.Forms.Label lblA;
        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.Label lblB;
        private System.Windows.Forms.TextBox txtB;
        private System.Windows.Forms.Label lblAngle;
        private System.Windows.Forms.TextBox txtAngle;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.TextBox txtResult;
    }
}