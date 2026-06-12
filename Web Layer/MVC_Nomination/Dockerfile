#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["Web Layer/MVC_Nomination/NCSF.Portal.WebLayer.MVC_Nomination.csproj", "Web Layer/MVC_Nomination/"]
COPY ["Common Layer/Core/NCSF.Portal.CommonLayer.Core.csproj", "Common Layer/Core/"]
COPY ["Common Layer/Data/NCSF.Portal.CommonLayer.Data.csproj", "Common Layer/Data/"]
RUN dotnet restore "Web Layer/MVC_Nomination/NCSF.Portal.WebLayer.MVC_Nomination.csproj"
COPY . .
WORKDIR "/src/Web Layer/MVC_Nomination"
RUN dotnet build "NCSF.Portal.WebLayer.MVC_Nomination.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "NCSF.Portal.WebLayer.MVC_Nomination.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "NCSF.Portal.WebLayer.MVC_Nomination.dll"]