namespace DiscountCalculator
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
            label1 = new Label();
            txtAmount = new TextBox();
            chkMember = new CheckBox();
            btnCalculate = new Button();
            btnClear = new Button();
            lblAmount = new Label();
            lblDiscountLevel = new Label();
            lblDiscountPercent = new Label();
            lblDiscountAmount = new Label();
            lblNetPrice = new Label();
            lblSuggestion = new Label();
            groupBox1 = new GroupBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 36);
            label1.Name = "label1";
            label1.Size = new Size(126, 20);
            label1.TabIndex = 0;
            label1.Text = "ยอดซื้อสินค้า (บาท):";
            // 
            // txtAmount
            // 
            txtAmount.BackColor = Color.White;
            txtAmount.Location = new Point(183, 32);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(168, 27);
            txtAmount.TabIndex = 1;
            txtAmount.Enter += txtAmount_Enter;
            txtAmount.KeyPress += txtAmount_KeyPress;
            txtAmount.Leave += txtAmount_Leave;
            // 
            // chkMember
            // 
            chkMember.AutoSize = true;
            chkMember.Location = new Point(377, 36);
            chkMember.Name = "chkMember";
            chkMember.Size = new Size(94, 24);
            chkMember.TabIndex = 2;
            chkMember.Text = "เป็นสมาชิก";
            chkMember.UseVisualStyleBackColor = true;
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.FromArgb(52, 152, 219);
            btnCalculate.Location = new Point(529, 22);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(154, 48);
            btnCalculate.TabIndex = 3;
            btnCalculate.Text = "คำนวณส่วนลด";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(149, 165, 166);
            btnClear.Location = new Point(529, 88);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(154, 48);
            btnClear.TabIndex = 4;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Location = new Point(30, 23);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(114, 20);
            lblAmount.TabIndex = 5;
            lblAmount.Text = "ยอดซื้อ: 0.00 บาท";
            // 
            // lblDiscountLevel
            // 
            lblDiscountLevel.AutoSize = true;
            lblDiscountLevel.Location = new Point(30, 57);
            lblDiscountLevel.Name = "lblDiscountLevel";
            lblDiscountLevel.Size = new Size(92, 20);
            lblDiscountLevel.TabIndex = 6;
            lblDiscountLevel.Text = "ระดับส่วนลด: -";
            // 
            // lblDiscountPercent
            // 
            lblDiscountPercent.AutoSize = true;
            lblDiscountPercent.Location = new Point(30, 94);
            lblDiscountPercent.Name = "lblDiscountPercent";
            lblDiscountPercent.Size = new Size(135, 20);
            lblDiscountPercent.TabIndex = 7;
            lblDiscountPercent.Text = "เปอร์เซ็นต์ส่วนลด: 0%";
            // 
            // lblDiscountAmount
            // 
            lblDiscountAmount.AutoSize = true;
            lblDiscountAmount.Location = new Point(30, 130);
            lblDiscountAmount.Name = "lblDiscountAmount";
            lblDiscountAmount.Size = new Size(172, 20);
            lblDiscountAmount.TabIndex = 8;
            lblDiscountAmount.Text = "จำนวนเงินส่วนลด: 0.00 บาท";
            // 
            // lblNetPrice
            // 
            lblNetPrice.AutoSize = true;
            lblNetPrice.Location = new Point(30, 165);
            lblNetPrice.Name = "lblNetPrice";
            lblNetPrice.Size = new Size(181, 20);
            lblNetPrice.TabIndex = 9;
            lblNetPrice.Text = "ราคาสุทธิที่ต้องจ่าย: 0.00 บาท";
            // 
            // lblSuggestion
            // 
            lblSuggestion.AutoSize = true;
            lblSuggestion.Location = new Point(30, 201);
            lblSuggestion.Name = "lblSuggestion";
            lblSuggestion.Size = new Size(75, 20);
            lblSuggestion.TabIndex = 10;
            lblSuggestion.Text = "คำแนะนำ: -";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(245, 240, 255);
            groupBox1.Controls.Add(lblSuggestion);
            groupBox1.Controls.Add(lblNetPrice);
            groupBox1.Controls.Add(lblDiscountAmount);
            groupBox1.Controls.Add(lblDiscountPercent);
            groupBox1.Controls.Add(lblDiscountLevel);
            groupBox1.Controls.Add(lblAmount);
            groupBox1.Location = new Point(30, 162);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(370, 257);
            groupBox1.TabIndex = 11;
            groupBox1.TabStop = false;
            groupBox1.Text = "ผลการคำนวณ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(128, 255, 128);
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Controls.Add(btnClear);
            Controls.Add(btnCalculate);
            Controls.Add(chkMember);
            Controls.Add(txtAmount);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtAmount;
        private CheckBox chkMember;
        private Button btnCalculate;
        private Button btnClear;
        private Label lblAmount;
        private Label lblDiscountLevel;
        private Label lblDiscountPercent;
        private Label lblDiscountAmount;
        private Label lblNetPrice;
        private Label lblSuggestion;
        private GroupBox groupBox1;
    }
}
