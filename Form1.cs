#nullable disable
namespace DiscountCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();


            // ตั้งให้กด Enter ที่ TextBox แล้วคำนวณอัติโนมัติ
            txtAmount.KeyPress += txtAmount_KeyPress;
            txtAmount.Leave += txtAmount_Leave;
            txtAmount.Enter += txtAmount_Enter;

        }

        // Event: เมื่อกดปุ่มคำนวณส่วนลด
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. ตรวจสอบว่ากรอกข้อมูลหรือยัง
                if (string.IsNullOrWhiteSpace(txtAmount.Text))
                {
                    MessageBox.Show("กรุณากรอกยอดซื้อสินค้า",
                                    "แจ้งเตือน",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    txtAmount.Focus();
                    return;
                }

                // 2. แปลงข้อมูลจาก TextBox เป็นตัวเลข
                decimal amount = decimal.Parse(txtAmount.Text);
                bool isMember = chkMember.Checked;

                // 3. สร้าง object จาก Class DiscountCalculator
                DiscountCalculator calculator = new DiscountCalculator(amount, isMember);

                // 4. ตรวจสอบความถูกต้องของยอดซื้อ
                if (!calculator.ValidateAmount())
                {
                    MessageBox.Show("ยอดซื้อต้องไม่เป็นค่าลบ",
                                    "ข้อมูลไม่ถูกต้อง",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                    txtAmount.Focus();
                    return;
                }

                // 5. คำนวณส่วนลด
                calculator.CalculateDiscount();

                // 6. แสดงผลลัพธ์
                lblAmount.Text = $"ยอดซื้อ: {calculator.Amount:N2} บาท";
                lblDiscountLevel.Text = $"ระดับส่วนลด: {calculator.DiscountLevel}";
                lblDiscountPercent.Text = $"เปอร์เซ็นต์ส่วนลด: {calculator.DiscountPercent}%";
                lblDiscountAmount.Text = $"จำนวนเงินส่วนลด: {calculator.DiscountAmount:N2} บาท";
                lblNetPrice.Text = $"ราคาสุทธิที่ต้องจ่าย: {calculator.NetPrice:N2} บาท";

                // 7. แสดงคำแนะนำ
                string suggestion = calculator.GetNextTierSuggestion();
                lblSuggestion.Text = $"คำแนะนำ: {suggestion}";

                // 8. เปลี่ยนสีราคาสุทธิให้เด่น
                lblNetPrice.ForeColor = System.Drawing.Color.Green;
            }
            catch (FormatException)
            {
                MessageBox.Show("กรุณากรอกตัวเลขที่ถูกต้อง",
                                "ข้อมูลไม่ถูกต้อง",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                txtAmount.SelectAll();
                txtAmount.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"เกิดข้อผิดพลาด: {ex.Message}",
                                "ข้อผิดพลาด",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        // Event: เมื่อกดปุ่มเคลียร์
        private void btnClear_Click(object sender, EventArgs e)
        {
            // ล้างข้อมูล Input
            txtAmount.Clear();
            chkMember.Checked = false;

            // รีเซ็ตผลลัพธ์
            lblAmount.Text = "ยอดซื้อ: 0.00 บาท";
            lblDiscountLevel.Text = "ระดับส่วนลด: -";
            lblDiscountPercent.Text = "เปอร์เซ็นต์ส่วนลด: 0%";
            lblDiscountAmount.Text = "จำนวนเงินส่วนลด: 0.00 บาท";
            lblNetPrice.Text = "ราคาสุทธิที่ต้องจ่าย: 0.00 บาท";
            lblSuggestion.Text = "คำแนะนำ: -";

            // คืนค่าสีเดิม
            lblNetPrice.ForeColor = System.Drawing.Color.Black;

            // โฟกัสที่ TextBox
            txtAmount.Focus();
        }

        private void txtAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            // ถ้ากด Enter ให้เรียก btnCalculate_Click
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnCalculate_Click(sender, e);
                e.Handled = true; // ป้องกันเสียง beep
            }

            // อนุญาตเฉพาะตัวเลข, จุดทศนิยม, และ Backspace
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // อนุญาตจุดทศนิยมเพียงจุดเดียว
            if (e.KeyChar == '.' && ((TextBox)sender).Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void txtAmount_Leave(object sender, EventArgs e)
        {
            // จัดรูปแบบตัวเลขเมื่อออกจาก TextBox
            if (decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                txtAmount.Text = amount.ToString("N2");
            }
        }

        private void txtAmount_Enter(object sender, EventArgs e)
        {
            // ลบเครื่องหมายคอมม่าเมื่อเข้ามาแก้ไข
            if (decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                txtAmount.Text = amount.ToString();
            }
        }
    }
}
