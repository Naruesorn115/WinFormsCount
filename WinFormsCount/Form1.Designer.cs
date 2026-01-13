namespace WinFormsCount
{
    partial class Form1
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
            lblTitle = new Label();
            lblAmountPrompt = new Label();
            txtAmount = new TextBox();
            chkMember = new CheckBox();
            btnCalculate = new Button();
            groupResult = new GroupBox();
            lblResult = new Label();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            groupResult.SuspendLayout();
            SuspendLayout();
            
            
            
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.RoyalBlue;
            lblTitle.Location = new Point(43, 26);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(290, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "คำนวณส่วนลดสินค้า";
            
          
            
            lblAmountPrompt.AutoSize = true;
            lblAmountPrompt.Font = new Font("Segoe UI", 11F);
            lblAmountPrompt.Location = new Point(40, 107);
            lblAmountPrompt.Name = "lblAmountPrompt";
            lblAmountPrompt.Size = new Size(158, 25);
            lblAmountPrompt.TabIndex = 1;
            lblAmountPrompt.Text = "ยอดซื้อสินค้า (บาท):";
            
            
            
            txtAmount.Font = new Font("Segoe UI", 11F);
            txtAmount.Location = new Point(194, 103);
            txtAmount.Margin = new Padding(3, 4, 3, 4);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(182, 32);
            txtAmount.TabIndex = 2;
            txtAmount.TextAlign = HorizontalAlignment.Right;
            
           
            
            chkMember.AutoSize = true;
            chkMember.Font = new Font("Segoe UI", 11F);
            chkMember.Location = new Point(194, 153);
            chkMember.Margin = new Padding(3, 4, 3, 4);
            chkMember.Name = "chkMember";
            chkMember.Size = new Size(198, 29);
            chkMember.TabIndex = 3;
            chkMember.Text = "ลูกค้าเป็นสมาชิก +5%";
            chkMember.UseVisualStyleBackColor = true;
            
            
            
            btnCalculate.BackColor = Color.DodgerBlue;
            btnCalculate.FlatStyle = FlatStyle.Flat;
            btnCalculate.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCalculate.ForeColor = Color.White;
            btnCalculate.Location = new Point(40, 207);
            btnCalculate.Margin = new Padding(3, 4, 3, 4);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(337, 60);
            btnCalculate.TabIndex = 4;
            btnCalculate.Text = "คำนวณยอดสุทธิ";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            
            
            
            groupResult.Controls.Add(lblResult);
            groupResult.Font = new Font("Segoe UI", 10F);
            groupResult.Location = new Point(40, 287);
            groupResult.Margin = new Padding(3, 4, 3, 4);
            groupResult.Name = "groupResult";
            groupResult.Padding = new Padding(3, 4, 3, 4);
            groupResult.Size = new Size(337, 267);
            groupResult.TabIndex = 5;
            groupResult.TabStop = false;
            groupResult.Text = "รายละเอียดการชำระเงิน";
            
            
            
            lblResult.Dock = DockStyle.Fill;
            lblResult.Font = new Font("Leelawadee UI", 10F);
            lblResult.Location = new Point(3, 27);
            lblResult.Name = "lblResult";
            lblResult.Padding = new Padding(11, 13, 11, 13);
            lblResult.Size = new Size(331, 236);
            lblResult.TabIndex = 0;
            lblResult.Text = "\"กรุณากรอกข้อมูลและกดคำนวณ\"";
            
            
            
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(423, 587);
            Controls.Add(groupResult);
            Controls.Add(btnCalculate);
            Controls.Add(chkMember);
            Controls.Add(txtAmount);
            Controls.Add(lblAmountPrompt);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Discount Calculator v1.0";
            groupResult.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAmountPrompt;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.CheckBox chkMember;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.GroupBox groupResult;
        private System.Windows.Forms.Label lblResult;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
    }
}
    
