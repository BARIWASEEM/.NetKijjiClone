# 1. Build Angular frontend
FROM node:22-alpine AS angular-build
WORKDIR /app/client
COPY ["TodoCrudApi/TodoCrudApi/client/package*.json", "./"]
RUN npm ci
COPY ["TodoCrudApi/TodoCrudApi/client/", "./"]
RUN npm run build -- --configuration production

# 2. Build .NET API
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY ["TodoCrudApi/TodoCrudApi/TodoCrudApi.csproj", "TodoCrudApi/TodoCrudApi/"]
RUN dotnet restore "TodoCrudApi/TodoCrudApi/TodoCrudApi.csproj"
COPY . .
WORKDIR /src/TodoCrudApi/TodoCrudApi
RUN dotnet publish "TodoCrudApi.csproj" --configuration Release --output /app/publish /p:UseAppHost=false

# 3. Runtime image (API + SignalR + Angular static files)
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
COPY --from=angular-build /app/client/dist/*/browser ./wwwroot

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "TodoCrudApi.dll"]