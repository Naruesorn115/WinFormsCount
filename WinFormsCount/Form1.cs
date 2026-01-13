using System;
using System.Windows.Forms;

namespace WinFormsCount
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // เมื่อกดปุ่มคำนวณ
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                //  รับค่าจาก TextBox และตรวจสอบว่าเป็นตัวเลขหรือไม่
                if (!double.TryParse(txtAmount.Text, out double amount))
                {
                    MessageBox.Show("กรุณากรอกยอดซื้อเป็นตัวเลขให้ถูกต้อง", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //  สร้าง Object จาก Class DiscountCalculator
                DiscountCalculator calc = new DiscountCalculator(amount, chkMember.Checked);

                //  แสดงผลลัพธ์
                string result = "";
                result += $"ยอดซื้อ: {calc.PurchaseAmount:N2} บาท\n";
                result += $"ระดับ: {calc.DiscountLevel}\n";

                if (calc.MemberDiscountRate > 0)
                    result += $"ส่วนลดสมาชิก: +5%\n";

                result += $"ส่วนลดที่ได้รับ: {calc.GetTotalDiscount():N2} บาท\n";
                result += $"ราคาสุทธิ: {calc.GetNetPrice():N2} บาท\n";
                result += $"----------------------------------\n";
                result += $"คำแนะนำ: {calc.GetSuggestion()}";

                lblResult.Text = result;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "ข้อมูลไม่ถูกต้อง", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // --- ส่วนของ Class ---
    public class DiscountCalculator
    {
        // Property
        public double PurchaseAmount { get; set; }
        public bool IsMember { get; set; }
        public string DiscountLevel { get; private set; }
        public double DiscountRate { get; private set; }
        public double MemberDiscountRate { get; private set; }

        // Constructor
        public DiscountCalculator(double amount, bool isMember)
        {
            if (amount < 0) throw new ArgumentException("ยอดซื้อต้องไม่ติดลบ");
            this.PurchaseAmount = amount;
            this.IsMember = isMember;
            CalculateDiscount();
        }

        // Method คำนวณระดับส่วนลด
        private void CalculateDiscount()
        {
            if (PurchaseAmount >= 5000) { DiscountLevel = "Platinum"; DiscountRate = 0.20; }
            else if (PurchaseAmount >= 3000) { DiscountLevel = "Gold"; DiscountRate = 0.15; }
            else if (PurchaseAmount >= 1000) { DiscountLevel = "Silver"; DiscountRate = 0.10; }
            else if (PurchaseAmount >= 500) { DiscountLevel = "Bronze"; DiscountRate = 0.05; }
            else { DiscountLevel = "ทั่วไป (ไม่มีส่วนลด)"; DiscountRate = 0.00; }

            // ส่วนลดสมาชิก 5% เมื่อซื้อ 500 ขึ้นไป
            MemberDiscountRate = (IsMember && PurchaseAmount >= 500) ? 0.05 : 0.00;
        }

        // Method คำนวณยอดเงินส่วนลด
        public double GetTotalDiscount()
        {
            return PurchaseAmount * (DiscountRate + MemberDiscountRate);
        }

        // Method คำนวณราคาสุทธิ
        public double GetNetPrice()
        {
            return PurchaseAmount - GetTotalDiscount();
        }

        // คำแนะนำ
        public string GetSuggestion()
        {
            if (PurchaseAmount >= 5000) return "คุณได้รับส่วนลดสูงสุดแล้ว นะจ๊ะ";

            double nextGoal;
            string nextLv;
            double nextPct;

            if (PurchaseAmount < 500) { nextGoal = 500; nextLv = "Bronze"; nextPct = 5; }
            else if (PurchaseAmount < 1000) { nextGoal = 1000; nextLv = "Silver"; nextPct = 10; }
            else if (PurchaseAmount < 3000) { nextGoal = 3000; nextLv = "Gold"; nextPct = 15; }
            else { nextGoal = 5000; nextLv = "Platinum"; nextPct = 20; }

            return $"ซื้อเพิ่มอีก {nextGoal - PurchaseAmount:N2} บาท เพื่อรับส่วนลด {nextLv} {nextPct}%";
        }
    }
}
