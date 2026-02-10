FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Santander.HackerNewsApi/Santander.HackerNewsApi.csproj", "Santander.HackerNewsApi/"]
COPY ["Santander.HackerNewsApi.Tests/Santander.HackerNewsApi.Tests.csproj", "Santander.HackerNewsApi.Tests/"]
COPY ["Santander.HackerNewsApi.sln", "."]
RUN dotnet restore "Santander.HackerNewsApi/Santander.HackerNewsApi.csproj"
COPY . .
RUN dotnet build "Santander.HackerNewsApi/Santander.HackerNewsApi.csproj" -c Release -o /app/build

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS run
WORKDIR /app
COPY --from=build /app/build .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Santander.HackerNewsApi.dll"]
