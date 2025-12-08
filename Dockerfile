# ---------- Build stage ----------
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src

# copy everything
COPY . .

# restore and publish using your solution & project paths
RUN dotnet restore WebAPI.sln
RUN dotnet publish WebAPI/WebAPI.csproj -c Release -o /app

# ---------- Runtime stage ----------
FROM mcr.microsoft.com/dotnet/aspnet:6.0
WORKDIR /app

# copy published output
COPY --from=build /app .

# tell ASP.NET to listen on 8080 (Render expects this)
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# start your API (dll name must match your project output)
ENTRYPOINT ["dotnet", "WebAPI.dll"]
