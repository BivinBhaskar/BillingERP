FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["BillingERP.API/BillingERP.Presentation.API.csproj", "BillingERP.API/"]
COPY ["Application/BillingERP.Application.csproj", "Application/"]
COPY ["Domain/BillingERP.Domain.csproj", "Domain/"]
COPY ["Infrastructure/BillingERP.Infrastructure.csproj", "Infrastructure/"]

RUN dotnet restore "BillingERP.API/BillingERP.Presentation.API.csproj"

COPY . .
WORKDIR "/src/BillingERP.API"
RUN dotnet publish "BillingERP.Presentation.API.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "BillingERP.Presentation.API.dll"]