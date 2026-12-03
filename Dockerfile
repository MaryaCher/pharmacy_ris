# --- Этап 1: Сборка ---
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Копируем только .csproj для восстановления зависимостей (кэшируется)
COPY ["Pharmacy_Api/Pharmacy.Api.csproj", "Pharmacy_Api/"]
RUN dotnet restore "Pharmacy_Api/Pharmacy.Api.csproj"

# Копируем всё остальное и собираем
COPY . .
WORKDIR "/src/Pharmacy_Api"
RUN dotnet publish "Pharmacy.Api.csproj" -c Release -o /app/publish

# --- Этап 2: Runtime ---
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 5000
ENV ASPNETCORE_URLS=http://+:5000
ENV ASPNETCORE_ENVIRONMENT=Production
ENTRYPOINT ["dotnet", "Pharmacy.Api.dll"]