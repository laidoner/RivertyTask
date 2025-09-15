FROM mcr.microsoft.com/dotnet/sdk:8.0 AS testrunner
WORKDIR /src

COPY CardValidation.sln ./
COPY CardValidation.Core/CardValidation.Core.csproj CardValidation.Core/
COPY CardValidation.Web/CardValidation.Web.csproj CardValidation.Web/
COPY CardValidation.Core.Tests/CardValidation.Core.Tests.csproj CardValidation.Core.Tests/
COPY CardValidation.Web.IntegrationTests/CardValidation.Web.IntegrationTests.csproj CardValidation.Web.IntegrationTests/
COPY CreditCardLastNumberGenerator/CreditCardLastNumberGenerator.csproj CreditCardLastNumberGenerator/

RUN dotnet restore CardValidation.sln

COPY . .
RUN dotnet build CardValidation.sln -c Release --no-restore

ENTRYPOINT ["dotnet","test","CardValidation.sln", "-c","Release","--no-build","--no-restore", "--collect:XPlat Code Coverage", "--logger","trx;LogFileName=test_results.trx", "--results-directory","/testresults"]