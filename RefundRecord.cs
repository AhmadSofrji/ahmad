using System;

namespace PaymentSystem
{
    public enum RefundType
    {
        AUTOMATIC_TECHNICAL,
        MANUAL_OFFICER
    }

    public class FinancialEmployee
    {
        public Guid AdminId { get; set; }
        public string Name { get; set; }
        public string Role { get; set; } = "Financial_Officer";
    }

    public class RefundRecord
    {
        public Guid RefundId { get; private set; }

        public RefundType RefundType { get; set; }

        public string Reason { get; set; }

        public decimal Amount { get; set; }

        public DateTime RefundTimestamp { get; private set; }

        public FinancialEmployee ApprovedBy { get; private set; }

        public RefundRecord(
            RefundType refundType,
            string reason,
            decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be greater than zero");

            RefundId = Guid.NewGuid();
            RefundType = refundType;
            Reason = reason;
            Amount = amount;
            RefundTimestamp = DateTime.Now;
        }

        public void ApproveManualRefund(FinancialEmployee employee)
        {
            if (RefundType != RefundType.MANUAL_OFFICER)
            {
                Console.WriteLine("Manual approval not required.");
                return;
            }

            ApprovedBy = employee;

            Console.WriteLine($"Refund approved by {employee.Name}");
        }
    }
}
