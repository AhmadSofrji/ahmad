using System;
using Xunit;
using PaymentSystem;

namespace PaymentSystemTests
{
    public class RefundRecordTests
    {
        [Fact]
        public void ApproveManualRefund_ShouldAssignEmployee_WhenRefundTypeIsManual()
        {
            // Arrange
            FinancialEmployee employee = new FinancialEmployee
            {
                AdminId = Guid.NewGuid(),
                Name = "Ahmad"
            };

            RefundRecord refund = new RefundRecord(
                RefundType.MANUAL_OFFICER,
                "Duplicate Payment",
                100m
            );

            // Act
            refund.ApproveManualRefund(employee);

            // Assert
            Assert.NotNull(refund.ApprovedBy);
            Assert.Equal(employee, refund.ApprovedBy);
        }

        [Fact]
        public void ApproveManualRefund_ShouldNotAssignEmployee_WhenRefundTypeIsAutomatic()
        {
            // Arrange
            FinancialEmployee employee = new FinancialEmployee
            {
                AdminId = Guid.NewGuid(),
                Name = "Ahmad"
            };

            RefundRecord refund = new RefundRecord(
                RefundType.AUTOMATIC_TECHNICAL,
                "System Failure",
                200m
            );

            // Act
            refund.ApproveManualRefund(employee);

            // Assert
            Assert.Null(refund.ApprovedBy);
        }
    }
}
