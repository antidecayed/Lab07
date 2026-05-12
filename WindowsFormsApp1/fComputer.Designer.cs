namespace WindowsFormsApp1
{
    partial class fComputer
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
            this.chbIsLaptop = new System.Windows.Forms.CheckBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.chbHasGPU = new System.Windows.Forms.CheckBox();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.tbBrand = new System.Windows.Forms.Label();
            this.tbCPU = new System.Windows.Forms.Label();
            this.tbRAM = new System.Windows.Forms.Label();
            this.tbStorage = new System.Windows.Forms.Label();
            this.tbPrice = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // chbIsLaptop
            // 
            this.chbIsLaptop.AutoSize = true;
            this.chbIsLaptop.Location = new System.Drawing.Point(9, 28);
            this.chbIsLaptop.Name = "chbIsLaptop";
            this.chbIsLaptop.Size = new System.Drawing.Size(67, 17);
            this.chbIsLaptop.TabIndex = 1;
            this.chbIsLaptop.Text = "Ноутбук";
            this.chbIsLaptop.UseVisualStyleBackColor = true;
            this.chbIsLaptop.CheckedChanged += new System.EventHandler(this.chbIsLaptop_CheckedChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.chbHasGPU);
            this.groupBox2.Controls.Add(this.chbIsLaptop);
            this.groupBox2.Location = new System.Drawing.Point(12, 253);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(349, 60);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Додаткове";
            // 
            // chbHasGPU
            // 
            this.chbHasGPU.AutoSize = true;
            this.chbHasGPU.Location = new System.Drawing.Point(143, 28);
            this.chbHasGPU.Name = "chbHasGPU";
            this.chbHasGPU.Size = new System.Drawing.Size(140, 17);
            this.chbHasGPU.TabIndex = 2;
            this.chbHasGPU.Text = "Дискретна відеокарта";
            this.chbHasGPU.UseVisualStyleBackColor = true;
            this.chbHasGPU.CheckedChanged += new System.EventHandler(this.chbHasGPU_CheckedChanged);
            // 
            // btnOk
            // 
            this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOk.Location = new System.Drawing.Point(386, 38);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(87, 60);
            this.btnOk.TabIndex = 4;
            this.btnOk.Text = "ОК";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(386, 120);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(87, 60);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Скасувати";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // tbBrand
            // 
            this.tbBrand.AutoSize = true;
            this.tbBrand.Location = new System.Drawing.Point(6, 29);
            this.tbBrand.Name = "tbBrand";
            this.tbBrand.Size = new System.Drawing.Size(40, 13);
            this.tbBrand.TabIndex = 1;
            this.tbBrand.Text = "Марки";
            this.tbBrand.Click += new System.EventHandler(this.tbBrand_Click);
            // 
            // tbCPU
            // 
            this.tbCPU.AutoSize = true;
            this.tbCPU.Location = new System.Drawing.Point(6, 69);
            this.tbCPU.Name = "tbCPU";
            this.tbCPU.Size = new System.Drawing.Size(63, 13);
            this.tbCPU.TabIndex = 2;
            this.tbCPU.Text = "Процесора";
            this.tbCPU.Click += new System.EventHandler(this.tbCPU_Click);
            // 
            // tbRAM
            // 
            this.tbRAM.AutoSize = true;
            this.tbRAM.Location = new System.Drawing.Point(6, 111);
            this.tbRAM.Name = "tbRAM";
            this.tbRAM.Size = new System.Drawing.Size(30, 13);
            this.tbRAM.TabIndex = 3;
            this.tbRAM.Text = "ОЗП";
            this.tbRAM.Click += new System.EventHandler(this.tbRAM_Click);
            // 
            // tbStorage
            // 
            this.tbStorage.AutoSize = true;
            this.tbStorage.Location = new System.Drawing.Point(6, 151);
            this.tbStorage.Name = "tbStorage";
            this.tbStorage.Size = new System.Drawing.Size(78, 13);
            this.tbStorage.TabIndex = 4;
            this.tbStorage.Text = "Накопичувача";
            this.tbStorage.Click += new System.EventHandler(this.tbStorage_Click);
            // 
            // tbPrice
            // 
            this.tbPrice.AutoSize = true;
            this.tbPrice.Location = new System.Drawing.Point(6, 190);
            this.tbPrice.Name = "tbPrice";
            this.tbPrice.Size = new System.Drawing.Size(29, 13);
            this.tbPrice.TabIndex = 5;
            this.tbPrice.Text = "Ціни";
            this.tbPrice.Click += new System.EventHandler(this.tbPrice_Click);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(143, 66);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(176, 20);
            this.textBox2.TabIndex = 6;
            this.textBox2.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(143, 108);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(176, 20);
            this.textBox3.TabIndex = 7;
            this.textBox3.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(143, 148);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(176, 20);
            this.textBox4.TabIndex = 8;
            this.textBox4.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(143, 187);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(176, 20);
            this.textBox5.TabIndex = 9;
            this.textBox5.TextChanged += new System.EventHandler(this.textBox5_TextChanged);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(143, 25);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(176, 20);
            this.textBox1.TabIndex = 10;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.textBox5);
            this.groupBox1.Controls.Add(this.textBox4);
            this.groupBox1.Controls.Add(this.textBox3);
            this.groupBox1.Controls.Add(this.textBox2);
            this.groupBox1.Controls.Add(this.tbPrice);
            this.groupBox1.Controls.Add(this.tbStorage);
            this.groupBox1.Controls.Add(this.tbRAM);
            this.groupBox1.Controls.Add(this.tbCPU);
            this.groupBox1.Controls.Add(this.tbBrand);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(349, 235);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Загальні дані";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // fComputer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(494, 336);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "fComputer";
            this.Text = "Дані про PC";
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.CheckBox chbIsLaptop;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox chbHasGPU;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label tbBrand;
        private System.Windows.Forms.Label tbCPU;
        private System.Windows.Forms.Label tbRAM;
        private System.Windows.Forms.Label tbStorage;
        private System.Windows.Forms.Label tbPrice;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}