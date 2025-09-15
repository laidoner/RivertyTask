using Allure.Xunit.Attributes;
using CardValidation.Core.Enums;
using CardValidation.Core.Services;
using System;

namespace CardValidation.Core.Tests
{
    [AllureSuite("CardValidation")]
    [AllureSubSuite("ServiceTests")]
    public class CardValidationServiceTests
    {
        private readonly CardValidationService _cardValidationService;

        public CardValidationServiceTests()
        {
            _cardValidationService = new CardValidationService();
        }


        [Theory]
        [InlineData("4955548401318659", true)]             // Valid Visa with 16 digits
        [InlineData("4955548418657", true)]                // Valid Visa with 13 digits  
        [InlineData("4955548401318659489", true)]          // Valid Visa with 19 digits
        [InlineData("4955548401318650", false)]            // Invalid Visa with 16 digits(last check digit is wrong. Luhn algorithm)
        [InlineData("4955548418650", false)]               // Invalid Visa with 13 digits(last check digit is wrong. Luhn algorithm)
        [InlineData("4955548401318659480", false)]         // Invalid Visa with 19 digits(last check digit is wrong. Luhn algorithm)
        [InlineData("7955548401318659", false)]            // Invalid Visa with wrong first digit
        [InlineData("495554840131865", false)]             // Invalid Visa with wrong number of digits (15 digits)

        [InlineData("5120801079535212", true)]             // Valid MasterCard with 16 digits (51-55 range)
        [InlineData("5311847893917093", true)]             // Valid MasterCard with 16 digits (51-55 range)
        [InlineData("5529611329308923", true)]             // Valid MasterCard with 16 digits (51-55 range)
        [InlineData("5120801079535210", false)]            // Invalid MasterCard with 16 digits (51-55 range)(last check digit is wrong. Luhn algorithm)
        [InlineData("5311847893917099", false)]            // Invalid MasterCard with 16 digits (51-55 range)(last check digit is wrong. Luhn algorithm)
        [InlineData("5529611329308926", false)]            // Invalid MasterCard with 16 digits (51-55 range)(last check digit is wrong. Luhn algorithm)
        [InlineData("5020801079535213", false)]            // Invalid MasterCard with 16 digits (51-55 range) with out of range first digit
        [InlineData("5611847893917090", false)]            // Invalid MasterCard with 16 digits (51-55 range) with out of range second digit
        [InlineData("512080107953526", false)]             // Invalid MasterCard with 15 digits (51-55 range)
        [InlineData("53118478939170938", false)]           // Invalid MasterCard with 17 digits (51-55 range)
        [InlineData("2221801079535217", true)]             // Valid MasterCard with 16 digits (2221-2720 range)
        [InlineData("2720847893917095", true)]             // Valid MasterCard with 16 digits (2221-2720 range)
        [InlineData("2458611329308925", true)]             // Valid MasterCard with 16 digits (2221-2720 range)
        [InlineData("2221801079535210", false)]            // Invalid MasterCard with 16 digits (2221-2720 range)(last check digit is wrong. Luhn algorithm)
        [InlineData("2720847893917091", false)]            // Invalid MasterCard with 16 digits (2221-2720 range)(last check digit is wrong. Luhn algorithm)
        [InlineData("2458611329308922", false)]            // Invalid MasterCard with 16 digits (2221-2720 range)(last check digit is wrong. Luhn algorithm)
        [InlineData("1221801079535219", false)]            // Invalid MasterCard with 16 digits (2221-2720 range) with out of range first digit
        [InlineData("2721801079535212", false)]            // Invalid MasterCard with 16 digits (2221-2720 range) with out of range fourth digit
        [InlineData("222180107953525", false)]             // Invalid MasterCard with 15 digits (2221-2720 range)
        [InlineData("22218010795352179", false)]           // Invalid MasterCard with 17 digits (2221-2720 range)

        [InlineData("348533480697029", true)]              // Valid AmericanExpress with 15 digits(starts with 34)
        [InlineData("374978891727005", true)]              // Valid AmericanExpress with 15 digits(starts with 37)  
        [InlineData("34853348069701", false)]              // Invalid AmericanExpress with 14 digits
        [InlineData("3485334806970290", false)]            // Invalid AmericanExpress with 16 digits

        [InlineData("CREDITCARDNUMBER", false)]            // Invalid Card with not digits format
        [InlineData("495554840131865R", false)]            // Invalid Card with not digits format
        [InlineData("374978891727001R", false)]            // Invalid Card with not digits format
        [InlineData("5120801079F53521", false)]            // Invalid Card with not digits format
        [InlineData("*4955548401318659*", false)]          // Invalid Card with not digits format
        public void validateCardNumbers(String cardNumber, bool expectedResult)
        {
            Assert.Equal(_cardValidationService.ValidateNumber(cardNumber), expectedResult);
        }


        [Theory]
        [InlineData("RIVERTY", true)]                                               // Valid name with 1 word
        [InlineData("ALEKSANDR LAIDONER", true)]                                    // Valid name with 2 words 
        [InlineData("MR ALEKSANDR LAIDONER", true)]                                 // Valid name with 3 words
        [InlineData("MR ALEKSANDR LAIDONER JR", false)]                             // Invalid name with 4 words
        [InlineData("MR Aleksandr Laidoner", false)]                                // Invalid name with  lowercase letters
        [InlineData("HUBERT BLAINE WOLFESCHLEGELSTEINHAUSENBERGERDORFF", false)]    // Invalid too long name
        [InlineData("ALEKSANDR   LAIDONER", false)]                                 // Invalid name with 3 spaces between words 
        [InlineData("ALEKSANDR-LAIDONER", false)]                                   // Invalid name with delimiter '-' 
        [InlineData(" ", false)]                                                    // Invalid empty name
        [InlineData("АЛЕКСАНДР ЛАЙДОНЕР", false)]                                   // Invalid not latin letters
        public void validateCreditCardName(String cardNumber, bool expectedResult)
        {
            Assert.Equal(_cardValidationService.ValidateOwner(cardNumber), expectedResult);
        }


        [Theory]
        [InlineData("07/30", true)]          // Valid date short format in a future
        [InlineData("07/2030", true)]        // Valid date full format in a future
        [InlineData("09/30", true)]          // Valid date short format this month
        [InlineData("09/2030", true)]        // Valid date full format this month
        [InlineData("0730", true)]           // Valid date short format in a future without delimiter
        [InlineData("072030", true)]         // Valid date full format in a future without delimiter
        [InlineData("0930", true)]           // Valid date short format this month without delimiter
        [InlineData("092030", true)]         // Valid date full format this month without delimiter
        [InlineData("01/99", true)]          // Valid date short format. Assume 2099
        [InlineData("0199", true)]           // Valid date short format without delimiter. Assume 2099

        [InlineData("01/1999", false)]       // Invalid date full format in a past  
        [InlineData("05/25", false)]         // Invalid date short format this year, but in a past
        [InlineData("05/2025", false)]       // Invalid date full format this year, but in a past        
        [InlineData("011999", false)]        // Invalid date full format in a past without delimiter
        [InlineData("0525", false)]          // Invalid date short format this year without delimiter, but in a past
        [InlineData("052025", false)]        // Invalid date full format this year without delimiter, but in a past        
        [InlineData("00/25", false)]         // Invalid date month cant be 00
        [InlineData("13/2025", false)]       // Invalid date month cant be more than 12
        [InlineData("5/25", false)]          // Invalid date month must be 2 digits short format
        [InlineData("5/2025", false)]        // Invalid date month must be 2 digits full format
        [InlineData("07/303", false)]        // Invalid date year must be 2 or 4 digits
        [InlineData("07/02030", false)]      // Invalid date year must be 2 or 4 digits
        [InlineData("0025", false)]          // Invalid date month cant be 00 without delimiter
        [InlineData("132025", false)]        // Invalid date month cant be more than 12 without delimiter
        [InlineData("525", false)]           // Invalid date month must be 2 digits short format without delimiter
        [InlineData("52025", false)]         // Invalid date month must be 2 digits full format without delimiter   
        [InlineData("07303", false)]         // Invalid date year must be 2 or 4 digits without delimiter
        [InlineData("0702030", false)]       // Invalid date year must be 2 or 4 digits without delimiter
        [InlineData("DEC/2025", false)]      // Invalid date with digits only
        [InlineData("", false)]              // Invalid date empty
        [InlineData(" ", false)]             // Invalid date empty with space
        [InlineData("*/*", false)]           // Invalid date with not digits format
        public void validateCreditCardIssueDate(String date, bool expectedResult)
        {
            Assert.Equal(_cardValidationService.ValidateExpirationDate(date), expectedResult);
        }

        [Theory]
        [InlineData("123", true)]        // Valid CVC with 3 digits
        [InlineData("1234", true)]       // Valid CVC with 4 digits(AmericanExpress)
        [InlineData("12", false)]        // Invalid CVC with 2 digits
        [InlineData("12345", false)]     // Invalid CVC with 5 digits
        [InlineData("12X", false)]       // Invalid CVC with not digits format
        [InlineData("123X", false)]      // Invalid CVC with space(AmericanExpress)
        [InlineData("", false)]          // Invalid CVC empty
        [InlineData(" ", false)]         // Invalid CVC empty with space
        [InlineData("*23", false)]       // Invalid CVC with not digits format
        [InlineData("12*", false)]       // Invalid CVC with not digits format
        [InlineData("3,14", false)]      // Invalid CVC with not digits format
        public void validateCreditCardCvc(String cvc, bool expectedResult)
        {
            Assert.Equal(_cardValidationService.ValidateCvc(cvc), expectedResult);
        }

        [Theory]
        [InlineData("4955548401318659", PaymentSystemType.Visa)]                      // Valid Visa with 16 digits
        [InlineData("4955548418657", PaymentSystemType.Visa)]                         // Valid Visa with 13 digits  
        [InlineData("4955548401318659489", PaymentSystemType.Visa)]                   // Valid Visa with 19 digits
        [InlineData("5120801079535212", PaymentSystemType.MasterCard)]                // Valid MasterCard with 16 digits (51-55 range)
        [InlineData("2221801079535217", PaymentSystemType.MasterCard)]                // Valid MasterCard with 16 digits (2221-2720 range)
        [InlineData("348533480697029", PaymentSystemType.AmericanExpress)]            // Valid AmericanExpress

        public void validatePaymentType(String cardNumber, PaymentSystemType type)
        {
            Assert.Equal(_cardValidationService.GetPaymentSystemType(cardNumber), type);
        }


        [Theory]
        [InlineData("9955548401318659")]                 // Invalid Card with 16 digits
        [InlineData("9955548418657")]                    // Invalid Card with 13 digits  
        [InlineData("9955548401318659489")]              // Invalid Card with 19 digits    
        [InlineData("995554840131865")]                  // Invalid Card with 15 digits    
        public void validatePaymentType_Exception(String cardNumber)
        {
            Assert.Throws<NotImplementedException>(() => _cardValidationService.GetPaymentSystemType(cardNumber));
        }
    }
}