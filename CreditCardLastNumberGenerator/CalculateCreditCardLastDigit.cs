var cardNumberWithoutLastDigit = "37497889172700";

var cardNumberWithoutSpaces = cardNumberWithoutLastDigit.Replace(" ", "");
var sum1 = 0;
var sum2 = 0;


for (int i = cardNumberWithoutSpaces.Length - 1; i >= 0; i -= 2)
{
    var doubledValue = int.Parse(cardNumberWithoutSpaces[i].ToString()) * 2;
    if (doubledValue > 9)
    {
        doubledValue -= 9;
    }

    sum1 += doubledValue;

}

for (int i = cardNumberWithoutSpaces.Length - 2; i >= 0; i -= 2)
{
    sum2 += int.Parse(cardNumberWithoutSpaces[i].ToString());
}

var total = sum1 + sum2;

var lastDigit = 10 - (total % 10);

if (lastDigit == 10)
{
    lastDigit = 0;
}

Console.WriteLine($"The last digit is: {lastDigit}");

