FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
# Copy all csproj files to restore dependencies
COPY ["LibraryManagement/LibraryManagement.Api.csproj", "LibraryManagement/"]
COPY ["LibraryManagement.Domain/LibraryManagement.Domain.csproj", "LibraryManagement.Domain/"]
COPY ["LibraryManagement.Persistence/LibraryManagement.Persistence.csproj", "LibraryManagement.Persistence/"]
COPY ["LibraryManagement.PersistenceContract/LibraryManagement.PersistenceContract.csproj", "LibraryManagement.PersistenceContract/"]
COPY ["LibraryManagement.CommandHandler/LibraryManagement.CommandHandler.csproj", "LibraryManagement.CommandHandler/"]
COPY ["LibraryManagement.QueryHandler/LibraryManagement.QueryHandler.csproj", "LibraryManagement.QueryHandler/"]
COPY ["LibraryManagement.DataTransferObject/LibraryManagement.DataTransferObject.csproj", "LibraryManagement.DataTransferObject/"]
COPY ["LibraryManagement.SharedData/LibraryManagement.SharedData.csproj", "LibraryManagement.SharedData/"]

RUN dotnet restore "LibraryManagement/LibraryManagement.Api.csproj"

COPY . .
WORKDIR "/src/LibraryManagement"
RUN dotnet build "LibraryManagement.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "LibraryManagement.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "LibraryManagement.Api.dll"]