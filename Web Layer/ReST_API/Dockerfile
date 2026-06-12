#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["Web Layer/ReST_API/NCSF.Portal.WebLayer.ReST_API.csproj", "Web Layer/ReST_API/"]
COPY ["Business Layer/Analytics/NCSF.Portal.BusinessLayer.Analytics.csproj", "Business Layer/Analytics/"]
COPY ["Common Layer/Core/NCSF.Portal.CommonLayer.Core.csproj", "Common Layer/Core/"]
COPY ["Common Layer/Data/NCSF.Portal.CommonLayer.Data.csproj", "Common Layer/Data/"]
COPY ["Service Layer/Analytics/NCSF.Portal.ServiceLayer.Analytics.csproj", "Service Layer/Analytics/"]
COPY ["Data Access Layer/Analytics/NCSF.Portal.DataAccessLayer.Analytics.csproj", "Data Access Layer/Analytics/"]
COPY ["Data Layer/MongoDB/NCSF.Portal.DataLayer.MongoDB.csproj", "Data Layer/MongoDB/"]
COPY ["Data Access Layer/Admin/NCSF.Portal.DataAccessLayer.Admin.csproj", "Data Access Layer/Admin/"]
COPY ["Data Access Layer/Membership/NCSF.Portal.DataAccessLayer.Membership.csproj", "Data Access Layer/Membership/"]
COPY ["Data Access Layer/Nomination/NCSF.Portal.DataAccessLayer.Nomination.csproj", "Data Access Layer/Nomination/"]
COPY ["Data Access Layer/Banquets/NCSF.Portal.DataAccessLayer.Banquets.csproj", "Data Access Layer/Banquets/"]
COPY ["Data Access Layer/Communication/NCSF.Portal.DataAccessLayer.Communication.csproj", "Data Access Layer/Communication/"]
COPY ["Service Layer/Admin/NCSF.Portal.ServiceLayer.Admin.csproj", "Service Layer/Admin/"]
COPY ["Service Layer/Membership/NCSF.Portal.ServiceLayer.Membership.csproj", "Service Layer/Membership/"]
COPY ["Service Layer/Nomination/NCSF.Portal.ServiceLayer.Nomination.csproj", "Service Layer/Nomination/"]
COPY ["Service Layer/Banquets/NCSF.Portal.ServiceLayer.Banquets.csproj", "Service Layer/Banquets/"]
COPY ["Service Layer/Communication/NCSF.Portal.ServiceLayer.Communication.csproj", "Service Layer/Communication/"]
COPY ["Service Layer/Exporters/NCSF.Portal.ServiceLayer.Exporters.csproj", "Service Layer/Exporters/"]
COPY ["Service Layer/Importers/NCSF.Portal.ServiceLayer.Importers.csproj", "Service Layer/Importers/"]
COPY ["Service Layer/MailClient/NCSF.Portal.ServiceLayer.MailClient.csproj", "Service Layer/MailClient/"]
COPY ["Service Layer/Serialization/NCSF.Portal.ServiceLayer.Serialization.csproj", "Service Layer/Serialization/"]
COPY ["Business Layer/Admin/NCSF.Portal.BusinessLayer.Admin.csproj", "Business Layer/Admin/"]
COPY ["Business Layer/Membership/NCSF.Portal.BusinessLayer.Membership.csproj", "Business Layer/Membership/"]
COPY ["Business Layer/Nomination/NCSF.Portal.BusinessLayer.Nomination.csproj", "Business Layer/Nomination/"]
COPY ["Business Layer/Banquets/NCSF.Portal.BusinessLayer.Banquets.csproj", "Business Layer/Banquets/"]
COPY ["Business Layer/Communication/NCSF.Portal.BusinessLayer.Communication.csproj", "Business Layer/Communication/"]
RUN dotnet restore "Web Layer/ReST_API/NCSF.Portal.WebLayer.ReST_API.csproj"
COPY . .
WORKDIR "/src/Web Layer/ReST_API"
RUN dotnet build "NCSF.Portal.WebLayer.ReST_API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "NCSF.Portal.WebLayer.ReST_API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
RUN apt-get update \
    && apt-get install -y \
        libc6-dev \
        libgdiplus \
        libx11-dev \
     && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "NCSF.Portal.WebLayer.ReST_API.dll"]