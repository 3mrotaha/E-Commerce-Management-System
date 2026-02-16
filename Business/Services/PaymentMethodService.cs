using Data.Context;
using Data.Entities;
using Data.Repositories;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Services
{
    public enum PaymentMethodAddStatus
    {
        Success, Failure
    }

    public enum PaymentMethodValidation
    {
        Success,
        Failure
    }

    public class PaymentMethodService
    {
        private readonly CreditCardMethodRepository _creditCardMethodRepository;
        private readonly PayPalMethodRepository _payPalMethodRepository;
        private readonly ILogger? _logger = null;

        public PaymentMethodService(AppDbContext context, bool enableLogging = false)
        {
            _creditCardMethodRepository = new CreditCardMethodRepository(
                context,
                enableLogging ? AppDbContext.AppContextLoggerFactory.CreateLogger<CreditCardMethodRepository>() : null
            );

            _payPalMethodRepository = new PayPalMethodRepository(
                context,
                enableLogging ? AppDbContext.AppContextLoggerFactory.CreateLogger<PayPalMethodRepository>() : null
            );

            if (enableLogging)
                _logger = AppDbContext.AppContextLoggerFactory.CreateLogger<PaymentMethodService>();
        }

        public PaymentMethodAddStatus AddPaymentMethod(CreditCardPayment creditCard)
        {   
            if(creditCard == null || ValidatePaymentMethod(creditCard) != PaymentMethodValidation.Success)
            {
                return PaymentMethodAddStatus.Failure;
            }

            _creditCardMethodRepository.Add(creditCard);

            return PaymentMethodAddStatus.Success;
        }

        public PaymentMethodAddStatus AddPaymentMethod(PayPalPayment paypalAccount)
        {
            if (paypalAccount == null || ValidatePaymentMethod(paypalAccount) != PaymentMethodValidation.Success)
            {
                return PaymentMethodAddStatus.Failure;
            }

            _payPalMethodRepository.Add(paypalAccount);

            return PaymentMethodAddStatus.Success;
        }

        public void GetCustomerPaymentMethods(int customerId, out List<PayPalPayment> payPalMethods, out List<CreditCardPayment> creditCardMethods)
        {
            payPalMethods = _payPalMethodRepository.GetByCustomerId(customerId) ?? new List<PayPalPayment>();
            creditCardMethods = _creditCardMethodRepository.GetByCustomerId(customerId) ?? new List<CreditCardPayment>();
        }

        public int ListCustomerPaymentMethod(int customerId)
        {
            List<PayPalPayment> ppm = _payPalMethodRepository.GetByCustomerId(customerId) ?? new List<PayPalPayment>();
            List<CreditCardPayment> ccm = _creditCardMethodRepository.GetByCustomerId(customerId) ?? new List<CreditCardPayment>();

            int pmCount = ppm.Count + ccm.Count;

            const int width = 50;
            string border = new string('=', width);
            var sb = new StringBuilder();

            sb.AppendLine(border);
            sb.AppendLine("--- Customer Payment Methods ---");
            sb.AppendLine(border);

            // PayPal section
            sb.AppendLine("== PayPal Accounts ==");
            if (ppm.Count == 0)
            {
                sb.AppendLine("- None found");
            }
            else
            {
                for (int i = 0; i < ppm.Count; i++)
                {
                    var p = ppm[i];
                    sb.AppendLine($"- Email : {p.Email}");
                    sb.AppendLine($"  Id    : {p.PaymentMethodId}");
                    if (i < ppm.Count - 1)
                        sb.AppendLine("---");
                }
            }

            sb.AppendLine();

            // Credit card section
            sb.AppendLine("== Credit Cards ==");
            if (ccm.Count == 0)
            {
                sb.AppendLine("- None found");
            }
            else
            {
                for (int i = 0; i < ccm.Count; i++)
                {
                    var c = ccm[i];
                    string masked = MaskCardNumber(c.CardNumber);
                    string expires = c.ExpirationDate.ToString("MM/yyyy");
                    sb.AppendLine($"- Card       : {masked}");
                    sb.AppendLine($"  Expires    : {expires}");
                    sb.AppendLine($"  Id         : {c.PaymentMethodId}");
                    if (i < ccm.Count - 1)
                        sb.AppendLine("---");
                }
            }

            sb.AppendLine();
            sb.AppendLine(border);

            Console.WriteLine(sb.ToString());

            return pmCount;
        }



        private static string MaskCardNumber(string? cardNumber)
        {
            if (string.IsNullOrWhiteSpace(cardNumber))
                return "N/A";

            string trimmed = cardNumber.Trim();
            int len = trimmed.Length;

            // Preferred behavior: if 16+ digits, mask first 12 and show last 4.
            if (len >= 16)
            {
                return new string('*', 12) + trimmed.Substring(len - 4);
            }

            // If fewer than 16 digits, mask all but last 4 (if any).
            if (len > 4)
            {
                return new string('*', len - 4) + trimmed.Substring(len - 4);
            }

            // If 4 or fewer characters, show as-is (no sensitive data to mask).
            return trimmed;
        }

        private static PaymentMethodValidation ValidatePaymentMethod(CreditCardPayment ccp)
        {
            return PaymentMethodValidation.Success;
        }

        private static PaymentMethodValidation ValidatePaymentMethod(PayPalPayment ppp)
        {
            return PaymentMethodValidation.Success;
        }

    }
}
