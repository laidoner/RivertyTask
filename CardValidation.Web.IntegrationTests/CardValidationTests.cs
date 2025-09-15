using Allure.Xunit.Attributes;
using CardValidation.ViewModels;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;

namespace CardValidation.Web.IntegrationTests;
[AllureSuite("CardValidation")]
[AllureSubSuite("IntegrationTests")]
public class CardValidationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public CardValidationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Theory]
    [InlineData("4955548401318659", "ALEKSANDR", "12/2026", "123", HttpStatusCode.OK, "10")]                        // Correct Visa
    [InlineData("5120801079535212", "ALEKSANDR", "12/2026", "122", HttpStatusCode.OK, "20")]                        // Correct MasterCard
    [InlineData("348533480697029", "ALEKSANDR", "12/2026", "123", HttpStatusCode.OK, "30")]                         // Correct Express, 3 digit cvv
    [InlineData("348533480697029", "ALEKSANDR", "12/2026", "1234", HttpStatusCode.OK, "30")]                        // CorrectAmerican Express, 4 digit cvv
    //[InlineData("4955548401318659", "ALEKSANDR", "12/2026", "1234", HttpStatusCode.BadRequest, "Wrong cvv")]      // TODO BUG: VISA cant be with 4 digit cvv
    [InlineData("948533480697029", "Mr Jr F ALEKSANDR", "15/2023", "12334", HttpStatusCode.BadRequest, "{\"Cvv\":[\"Wrong cvv\"],\"Date\":[\"Wrong date\"],\"Owner\":[\"Wrong owner\"],\"Number\":[\"Wrong number\"]}")]    // Wrong number, owner, date, cvv
    [InlineData("", "", "", "", HttpStatusCode.BadRequest, "{\"Cvv\":[\"Cvv is required\"],\"Date\":[\"Date is required\"],\"Owner\":[\"Owner is required\"],\"Number\":[\"Number is required\"]}")]                        // All parameters are empty
    public async Task validateCreditCard(String cardNumber, String owner, String date, String cvv, HttpStatusCode statusCode, String expectedPaymentSystemType)
    {
        var creditCard = new CreditCard
        {
            Number = cardNumber,
            Owner = owner,
            Date = date,
            Cvv = cvv
        };

        var response = await _client.PostAsJsonAsync("/CardValidation/card/credit/validate", creditCard);
        response.StatusCode.Should().Be(statusCode);

        var responseBody = await response.Content.ReadAsStringAsync();
        responseBody.Should().Contain(expectedPaymentSystemType);
    }

}
