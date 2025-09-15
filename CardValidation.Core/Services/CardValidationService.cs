using CardValidation.Core.Enums;
using CardValidation.Core.Services.Interfaces;
using System.Text.RegularExpressions;

namespace CardValidation.Core.Services
{
    public class CardValidationService : ICardValidationService
    {
        private static bool IsVisa(string cardNumber) => Regex.Match(cardNumber, @"^4[0-9]{12}(?:[0-9]{3}|[0-9]{6})?$").Success && CardValidationService.IsLuhnValid(cardNumber);

        private static bool IsMasterCard(string cardNumber) =>
            Regex.Match(cardNumber, @"^(?:5[1-5][0-9]{2}|222[1-9]|22[3-9][0-9]|2[3-6][0-9]{2}|27[01][0-9]|2720)[0-9]{12}$").Success && CardValidationService.IsLuhnValid(cardNumber);

        private static bool IsAmericanExpress(string cardNumber) => Regex.Match(cardNumber, @"^3[47][0-9]{13}$").Success && CardValidationService.IsLuhnValid(cardNumber);


        public bool ValidateOwner(string owner) => Regex.Match(owner, @"^(?=.{1,21}$)(?:[A-Z]+ ?){1,3}$").Success;

        public bool ValidateExpirationDate(string expDate)
        {
            var pattern = @"^(0[1-9]|1[0-2])\/?([0-9]{4}|[0-9]{2})$";

            if (Regex.Match(expDate, pattern).Success)
            {
                var dateValues = Regex.Split(expDate, pattern).Where(t => t != string.Empty).ToList();

                var month = int.Parse(dateValues[0]);
                var year = int.Parse(dateValues[1]);
                DateTime expDateTime;

                if (year < 100)
                {
                    expDateTime = new DateTime(2000 + year, month, 1);
                }
                else
                {
                    expDateTime = new DateTime(year, month, 1);
                }

                return DateTime.UtcNow < expDateTime;
            }

            return false;
        }

        public bool ValidateCvc(string cvc) => Regex.Match(cvc, @"^[0-9]{3,4}$").Success;

        public bool ValidateNumber(string cardNumber)
        {
            if (cardNumber == null) { return false; }

            if (IsVisa(cardNumber)) { return true; }

            if (IsMasterCard(cardNumber)) { return true; }

            if (IsAmericanExpress(cardNumber)) { return true; }

            return false;
        }

        public PaymentSystemType GetPaymentSystemType(string cardNumber)
        {
            if (IsVisa(cardNumber))
            { return PaymentSystemType.Visa; }

            if (IsMasterCard(cardNumber))
            { return PaymentSystemType.MasterCard; }

            if (IsAmericanExpress(cardNumber))
            { return PaymentSystemType.AmericanExpress; }

            throw new NotImplementedException();
        }

        private static bool IsLuhnValid(string cardNumber)
        {
            var cardNumberWithoutSpacesAndLastDigit = cardNumber.Remove(cardNumber.Length - 1).Replace(" ", "");
            var sum1 = 0;
            var sum2 = 0;


            for (int i = cardNumberWithoutSpacesAndLastDigit.Length - 1; i >= 0; i -= 2)
            {
                var doubledValue = int.Parse(cardNumberWithoutSpacesAndLastDigit[i].ToString()) * 2;
                if (doubledValue > 9)
                {
                    doubledValue -= 9;
                }

                sum1 += doubledValue;

            }

            for (int i = cardNumberWithoutSpacesAndLastDigit.Length - 2; i >= 0; i -= 2)
            {
                sum2 += int.Parse(cardNumberWithoutSpacesAndLastDigit[i].ToString());
            }

            var total = sum1 + sum2;

            var lastDigit = 10 - (total % 10);

            if (lastDigit == 10)
            {
                lastDigit = 0;
            }
            return lastDigit == int.Parse(cardNumber.Last().ToString());
        }

    }
}