namespace Account_Registration
{
    partial class FrmRegistration
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            textBoxStudentNum = new RichTextBox();
            comboBoxProgram = new ComboBox();
            textBoxLastName = new RichTextBox();
            textBoxFirstName = new RichTextBox();
            textBoxMiddleName = new RichTextBox();
            label6 = new Label();
            buttonNext = new Button();
            label7 = new Label();
            textBoxContactNum = new RichTextBox();
            label8 = new Label();
            textBoxAddress = new RichTextBox();
            textBoxAge = new RichTextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 20);
            label1.Name = "label1";
            label1.Size = new Size(107, 17);
            label1.TabIndex = 0;
            label1.Text = "Student No:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(261, 20);
            label2.Name = "label2";
            label2.Size = new Size(80, 17);
            label2.TabIndex = 1;
            label2.Text = "Program:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(27, 99);
            label3.Name = "label3";
            label3.Size = new Size(98, 17);
            label3.TabIndex = 2;
            label3.Text = "Last Name:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(26, 155);
            label4.Name = "label4";
            label4.Size = new Size(107, 17);
            label4.TabIndex = 3;
            label4.Text = "First Name:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(25, 210);
            label5.Name = "label5";
            label5.Size = new Size(116, 17);
            label5.TabIndex = 4;
            label5.Text = "Middle Name:";
            // 
            // textBoxStudentNum
            // 
            textBoxStudentNum.Location = new Point(25, 49);
            textBoxStudentNum.MaxLength = 11;
            textBoxStudentNum.Multiline = false;
            textBoxStudentNum.Name = "textBoxStudentNum";
            textBoxStudentNum.Size = new Size(212, 26);
            textBoxStudentNum.TabIndex = 5;
            textBoxStudentNum.Text = "";
            // 
            // comboBoxProgram
            // 
            comboBoxProgram.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxProgram.FormattingEnabled = true;
            comboBoxProgram.Location = new Point(261, 49);
            comboBoxProgram.Name = "comboBoxProgram";
            comboBoxProgram.Size = new Size(273, 25);
            comboBoxProgram.TabIndex = 6;
            // 
            // textBoxLastName
            // 
            textBoxLastName.Location = new Point(144, 95);
            textBoxLastName.MaxLength = 50;
            textBoxLastName.Multiline = false;
            textBoxLastName.Name = "textBoxLastName";
            textBoxLastName.Size = new Size(390, 26);
            textBoxLastName.TabIndex = 7;
            textBoxLastName.Text = "";
            // 
            // textBoxFirstName
            // 
            textBoxFirstName.Location = new Point(144, 152);
            textBoxFirstName.MaxLength = 50;
            textBoxFirstName.Multiline = false;
            textBoxFirstName.Name = "textBoxFirstName";
            textBoxFirstName.Size = new Size(390, 26);
            textBoxFirstName.TabIndex = 8;
            textBoxFirstName.Text = "";
            // 
            // textBoxMiddleName
            // 
            textBoxMiddleName.Location = new Point(144, 206);
            textBoxMiddleName.MaxLength = 50;
            textBoxMiddleName.Multiline = false;
            textBoxMiddleName.Name = "textBoxMiddleName";
            textBoxMiddleName.Size = new Size(390, 26);
            textBoxMiddleName.TabIndex = 9;
            textBoxMiddleName.Text = "";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(27, 255);
            label6.Name = "label6";
            label6.Size = new Size(44, 17);
            label6.TabIndex = 10;
            label6.Text = "Age:";
            // 
            // buttonNext
            // 
            buttonNext.BackColor = Color.White;
            buttonNext.BackgroundImageLayout = ImageLayout.Zoom;
            buttonNext.Location = new Point(115, 340);
            buttonNext.Name = "buttonNext";
            buttonNext.Size = new Size(298, 43);
            buttonNext.TabIndex = 12;
            buttonNext.Text = "NEXT";
            buttonNext.UseVisualStyleBackColor = false;
            buttonNext.Click += button1_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(144, 255);
            label7.Name = "label7";
            label7.Size = new Size(116, 17);
            label7.TabIndex = 13;
            label7.Text = "Contact No.:";
            // 
            // textBoxContactNum
            // 
            textBoxContactNum.Location = new Point(257, 252);
            textBoxContactNum.MaxLength = 11;
            textBoxContactNum.Multiline = false;
            textBoxContactNum.Name = "textBoxContactNum";
            textBoxContactNum.Size = new Size(277, 26);
            textBoxContactNum.TabIndex = 14;
            textBoxContactNum.Text = "";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(25, 305);
            label8.Name = "label8";
            label8.Size = new Size(80, 17);
            label8.TabIndex = 15;
            label8.Text = "Address:";
            // 
            // textBoxAddress
            // 
            textBoxAddress.Location = new Point(99, 301);
            textBoxAddress.MaxLength = 50;
            textBoxAddress.Name = "textBoxAddress";
            textBoxAddress.Size = new Size(435, 26);
            textBoxAddress.TabIndex = 16;
            textBoxAddress.Text = "";
            // 
            // textBoxAge
            // 
            textBoxAge.Location = new Point(73, 252);
            textBoxAge.MaxLength = 3;
            textBoxAge.Multiline = false;
            textBoxAge.Name = "textBoxAge";
            textBoxAge.Size = new Size(60, 26);
            textBoxAge.TabIndex = 11;
            textBoxAge.Text = "";
            // 
            // FrmRegistration
            // 
            AutoScaleDimensions = new SizeF(9F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(568, 403);
            Controls.Add(textBoxAddress);
            Controls.Add(label8);
            Controls.Add(textBoxContactNum);
            Controls.Add(label7);
            Controls.Add(buttonNext);
            Controls.Add(textBoxAge);
            Controls.Add(label6);
            Controls.Add(textBoxMiddleName);
            Controls.Add(textBoxFirstName);
            Controls.Add(textBoxLastName);
            Controls.Add(comboBoxProgram);
            Controls.Add(textBoxStudentNum);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Comic Mono", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "FrmRegistration";
            Text = "FrmRegistration";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private RichTextBox textBoxStudentNum;
        private ComboBox comboBoxProgram;
        private RichTextBox textBoxLastName;
        private RichTextBox textBoxFirstName;
        private RichTextBox textBoxMiddleName;
        private Label label6;
        private Button buttonNext;
        private Label label7;
        private RichTextBox textBoxContactNum;
        private Label label8;
        private RichTextBox textBoxAddress;
        private RichTextBox textBoxAge;
    }
}
