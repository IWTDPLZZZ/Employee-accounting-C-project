FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY EmployeeAccounting.Domain/EmployeeAccounting.Domain.csproj EmployeeAccounting.Domain/
COPY EmployeeAccounting.Application/EmployeeAccounting.Application.csproj EmployeeAccounting.Application/
COPY EmployeeAccounting.Infrastructure/EmployeeAccounting.Infrastructure.csproj EmployeeAccounting.Infrastructure/
COPY EmployeeAccounting.Api/EmployeeAccounting.Api.csproj EmployeeAccounting.Api/

RUN dotnet restore EmployeeAccounting.Api/EmployeeAccounting.Api.csproj

COPY EmployeeAccounting.Domain/ EmployeeAccounting.Domain/
COPY EmployeeAccounting.Application/ EmployeeAccounting.Application/
COPY EmployeeAccounting.Infrastructure/ EmployeeAccounting.Infrastructure/
COPY EmployeeAccounting.Api/ EmployeeAccounting.Api/

RUN dotnet publish EmployeeAccounting.Api/EmployeeAccounting.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
RUN apt-get update && apt-get install -y --no-install-recommends libfontconfig1 fonts-dejavu-core && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 5000 5001
ENTRYPOINT ["dotnet", "EmployeeAccounting.Api.dll"]
