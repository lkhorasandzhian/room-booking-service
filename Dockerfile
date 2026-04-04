FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY RoomBookingService.slnx ./
COPY src/RoomBookingService.Api/RoomBookingService.Api.csproj src/RoomBookingService.Api/
COPY tests/RoomBookingService.UnitTests/RoomBookingService.UnitTests.csproj tests/RoomBookingService.UnitTests/
COPY tests/RoomBookingService.IntegrationTests/RoomBookingService.IntegrationTests.csproj tests/RoomBookingService.IntegrationTests/

RUN dotnet restore src/RoomBookingService.Api/RoomBookingService.Api.csproj

COPY . .
WORKDIR /src/src/RoomBookingService.Api
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "RoomBookingService.Api.dll"]
