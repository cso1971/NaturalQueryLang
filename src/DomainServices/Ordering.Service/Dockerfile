FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copia i file di progetto e ripristina le dipendenze
COPY ["src/DomainServices/Ordering.Service/Ordering.Service.csproj", "src/DomainServices/Ordering.Service/"]
COPY ["src/Ordering/Ordering.Domain/Ordering.Domain.csproj", "src/Ordering/Ordering.Domain/"]

RUN dotnet restore "src/DomainServices/Ordering.Service/Ordering.Service.csproj"

# Copia tutto il codice sorgente e compila
COPY . .
WORKDIR "/src/src/DomainServices/Ordering.Service"
RUN dotnet build "Ordering.Service.csproj" -c Release -o /app/build

FROM build AS publish
WORKDIR "/src/src/DomainServices/Ordering.Service"
RUN dotnet publish "Ordering.Service.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Ordering.Service.dll"]

