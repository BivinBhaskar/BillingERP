FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["BillingERP/BillingERP.Presentation.Web.csproj", "BillingERP/"]
COPY ["Application/BillingERP.Application.csproj", "Application/"]
COPY ["Domain/BillingERP.Domain.csproj", "Domain/"]
COPY ["Infrastructure/BillingERP.Infrastructure.csproj", "Infrastructure/"]

RUN dotnet restore "BillingERP/BillingERP.Presentation.Web.csproj"

COPY . .
WORKDIR "/src/BillingERP"
RUN dotnet publish "BillingERP.Presentation.Web.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "BillingERP.Presentation.Web.dll"]