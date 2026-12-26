
using NUnit.Framework;
using System.Collections.Generic;

public static class PaymentDataSource
{
    public static IEnumerable<TestCaseData> ValidPayments()
    {
        var payments = TestDataReader.GetPaymentData(
            "ValidPayments");

        foreach (var payment in payments)
        {
            yield return new TestCaseData(payment);
        }
    }

    public static IEnumerable<TestCaseData> InvalidPayments()
    {
        var payments = TestDataReader.GetPaymentData(
            "InvalidPayments");

        foreach (var payment in payments)
        {
            yield return new TestCaseData(payment);
        }
    }
}
