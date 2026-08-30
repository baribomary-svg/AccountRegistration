namespace AccountRegistration
{
    partial class frmRegistration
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
            cbProgram = new ComboBox();
            txtStudentNo = new TextBox();
            btnNext = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtAddress = new TextBox();
            label8 = new Label();
            txtMiddleName = new TextBox();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtAge = new TextBox();
            txtContactNo = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Lucida Bright", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(27, 22);
            label1.Name = "label1";
            label1.Size = new Size(99, 20);
            label1.TabIndex = 0;
            label1.Text = "Student No:";
            // 
            // cbProgram
            // 
            cbProgram.Font = new Font("Lucida Bright", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbProgram.FormattingEnabled = true;
            cbProgram.Items.AddRange(new object[] { "BS INFORMATION TECHNOLOGY", "BS COMPUTER SCIENCE", "BS TOURISM MANAGEMENT " });
            cbProgram.Location = new Point(214, 48);
            cbProgram.Name = "cbProgram";
            cbProgram.Size = new Size(278, 23);
            cbProgram.TabIndex = 1;
            // 
            // txtStudentNo
            // 
            txtStudentNo.Font = new Font("Lucida Bright", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtStudentNo.Location = new Point(27, 48);
            txtStudentNo.Name = "txtStudentNo";
            txtStudentNo.Size = new Size(170, 22);
            txtStudentNo.TabIndex = 2;
            // 
            // btnNext
            // 
            btnNext.Font = new Font("Lucida Bright", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNext.Location = new Point(253, 440);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(85, 31);
            btnNext.TabIndex = 3;
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Lucida Bright", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(214, 22);
            label2.Name = "label2";
            label2.Size = new Size(74, 20);
            label2.TabIndex = 4;
            label2.Text = "Program:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Lucida Bright", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(27, 115);
            label3.Name = "label3";
            label3.Size = new Size(92, 20);
            label3.TabIndex = 5;
            label3.Text = "Last Name:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Lucida Bright", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(214, 115);
            label4.Name = "label4";
            label4.Size = new Size(94, 20);
            label4.TabIndex = 6;
            label4.Text = "First Name:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Lucida Bright", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(403, 115);
            label5.Name = "label5";
            label5.Size = new Size(115, 20);
            label5.TabIndex = 7;
            label5.Text = "Middle Name:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Lucida Bright", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(27, 214);
            label6.Name = "label6";
            label6.Size = new Size(42, 20);
            label6.TabIndex = 8;
            label6.Text = "Age:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Lucida Bright", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(214, 214);
            label7.Name = "label7";
            label7.Size = new Size(99, 20);
            label7.TabIndex = 9;
            label7.Text = "Contact No:";
            // 
            // txtAddress
            // 
            txtAddress.Font = new Font("Lucida Bright", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAddress.Location = new Point(27, 325);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(505, 77);
            txtAddress.TabIndex = 11;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Lucida Bright", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(27, 302);
            label8.Name = "label8";
            label8.Size = new Size(77, 20);
            label8.TabIndex = 16;
            label8.Text = "Address:";
            // 
            // txtMiddleName
            // 
            txtMiddleName.Font = new Font("Lucida Bright", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMiddleName.Location = new Point(403, 145);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(170, 22);
            txtMiddleName.TabIndex = 17;
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Lucida Bright", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFirstName.Location = new Point(214, 145);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(170, 22);
            txtFirstName.TabIndex = 18;
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Lucida Bright", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLastName.Location = new Point(27, 145);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(170, 22);
            txtLastName.TabIndex = 19;
            // 
            // txtAge
            // 
            txtAge.Font = new Font("Lucida Bright", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAge.Location = new Point(27, 246);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(170, 22);
            txtAge.TabIndex = 20;
            // 
            // txtContactNo
            // 
            txtContactNo.Font = new Font("Lucida Bright", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtContactNo.Location = new Point(214, 246);
            txtContactNo.Name = "txtContactNo";
            txtContactNo.Size = new Size(170, 22);
            txtContactNo.TabIndex = 21;
            // 
            // frmRegistration
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(589, 509);
            Controls.Add(txtContactNo);
            Controls.Add(txtAge);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(txtMiddleName);
            Controls.Add(label8);
            Controls.Add(txtAddress);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnNext);
            Controls.Add(txtStudentNo);
            Controls.Add(cbProgram);
            Controls.Add(label1);
            ForeColor = SystemColors.ActiveCaptionText;
            Name = "frmRegistration";
            Text = "frmRegistration";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cbProgram;
        private TextBox txtStudentNo;
        private Button btnNext;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtAddress;
        private Label label8;
        private TextBox txtMiddleName;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtAge;
        private TextBox txtContactNo;
    }
}
