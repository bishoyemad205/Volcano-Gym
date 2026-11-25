FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY PowerFitnes.sln .
COPY PowerFitnes/PowerFitnes.csproj PowerFitnes/
COPY PowerFitess.BLL/PowerFitess.BLL.csproj PowerFitess.BLL/
COPY PowerFitness.DAL/PowerFitness.DAL.csproj PowerFitness.DAL/

RUN dotnet restore PowerFitnes.sln

COPY . .

RUN dotnet publish PowerFitnes/PowerFitnes.csproj 
    -c Release 
    -o /app/publish 
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["sh", "-c", "dotnet PowerFitnes.dll --urls http://0.0.0.0:${PORT:-10000}"]