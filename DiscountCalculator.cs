using System;
using System.Collections.Generic;
using System.Text;

namespace DiscountCalculator
{
    internal class DiscountCalculator
    {
        // Properties (คุณสมบัติ)
        public decimal Amount { get; set; }              // ยอดซื้อ
        public bool IsMember { get; set; }               // สถานะสมาชิก
        public string DiscountLevel { get; private set; } // ระดับส่วนลด
        public decimal DiscountPercent { get; private set; } // เปอร์เซ็นต์ส่วนลด
        public decimal DiscountAmount { get; private set; }  // จำนวนเงินส่วนลด
        public decimal NetPrice { get; private set; }        // ราคาสุทธิ

        // Constructor (ตัวสร้าง) - รับค่ายอดซื้อและสถานะสมาชิก
        public DiscountCalculator(decimal amount, bool isMember)
        {
            Amount = amount;
            IsMember = isMember;
            DiscountLevel = "";
            DiscountPercent = 0;
            DiscountAmount = 0;
            NetPrice = amount;
        }

        // Method: ตรวจสอบความถูกต้องของยอดซื้อ
        public bool ValidateAmount()
        {
            return Amount >= 0; // ยอดซื้อต้องไม่ติดลบ
        }

        // Method: คำนวณส่วนลด
        public void CalculateDiscount()
        {
            if (!ValidateAmount())
            {
                throw new Exception("ยอดซื้อต้องไม่เป็นค่าลบ");
            }

            // กำหนดระดับส่วนลดตามยอดซื้อ
            if (Amount >= 5000)
            {
                DiscountLevel = "Platinum";
                DiscountPercent = 20;
            }
            else if (Amount >= 3000)
            {
                DiscountLevel = "Gold";
                DiscountPercent = 15;
            }
            else if (Amount >= 1000)
            {
                DiscountLevel = "Silver";
                DiscountPercent = 10;
            }
            else if (Amount >= 500)
            {
                DiscountLevel = "Bronze";
                DiscountPercent = 5;
            }
            else
            {
                DiscountLevel = "ไม่มีส่วนลด";
                DiscountPercent = 0;
            }

            // ส่วนลดพิเศษสำหรับสมาชิก (ยอดซื้อ >= 500 บาท)
            if (IsMember && Amount >= 500)
            {
                DiscountPercent += 5; // เพิ่มส่วนลด 5%
            }

            // คำนวณจำนวนเงินส่วนลดและราคาสุทธิ
            DiscountAmount = Amount * DiscountPercent / 100;
            NetPrice = Amount - DiscountAmount;
        }

        // Method: แนะนำการซื้อเพิ่มเพื่อได้ส่วนลดระดับถัดไป
        public string GetNextTierSuggestion()
        {
            decimal amountNeeded = 0;
            decimal nextDiscount = 0;
            string suggestion = "";

            if (Amount < 500)
            {
                amountNeeded = 500 - Amount;
                nextDiscount = 5;
                suggestion = $"ซื้อเพิ่มอีก {amountNeeded:N2} บาท รับส่วนลด {nextDiscount}%";
            }
            else if (Amount < 1000)
            {
                amountNeeded = 1000 - Amount;
                nextDiscount = 10;
                suggestion = $"ซื้อเพิ่มอีก {amountNeeded:N2} บาท รับส่วนลด {nextDiscount}%";
            }
            else if (Amount < 3000)
            {
                amountNeeded = 3000 - Amount;
                nextDiscount = 15;
                suggestion = $"ซื้อเพิ่มอีก {amountNeeded:N2} บาท รับส่วนลด {nextDiscount}%";
            }
            else if (Amount < 5000)
            {
                amountNeeded = 5000 - Amount;
                nextDiscount = 20;
                suggestion = $"ซื้อเพิ่มอีก {amountNeeded:N2} บาท รับส่วนลด {nextDiscount}%";
            }
            else
            {
                suggestion = "คุณได้รับส่วนลดสูงสุดแล้ว!";
            }

            return suggestion;
        }
    }
}
