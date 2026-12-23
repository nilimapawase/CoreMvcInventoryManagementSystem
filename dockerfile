ARG REGISTRY=mcr.microsoft.com
FROM ${REGISTRY}/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish CoreMvcInventoryManagementSystem.csproj -c Release -o /app/publish

FROM ${REGISTRY}/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "CoreMvcInventoryManagementSystem.dll"]
