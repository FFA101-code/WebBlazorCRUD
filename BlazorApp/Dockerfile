FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY BlazorApp/BlazorApp.csproj BlazorApp/
RUN dotnet restore BlazorApp/BlazorApp.csproj

COPY BlazorApp/ BlazorApp/
WORKDIR /src/BlazorApp
RUN dotnet publish -c Release -o /app/publish

FROM nginx:alpine AS final
COPY --from=build /app/publish/wwwroot /usr/share/nginx/html
COPY BlazorApp/nginx.conf /etc/nginx/conf.d/default.conf

EXPOSE 80
