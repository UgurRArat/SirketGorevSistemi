      
 
# -------------------------
# Build stage
# -------------------------
FROM mcr.microsoft.comdotnetsdk8.0 AS build
WORKDIR src
 
COPY . .
RUN dotnet restore
RUN dotnet publish -c Release -o apppublish
 
# -------------------------
# Runtime stage
# -------------------------
FROM mcr.microsoft.comdotnetaspnet8.0
WORKDIR app
 
COPY --from=build apppublish .
 
ENV ASPNETCORE_URLS=http+8080
EXPOSE 8080
 
ENTRYPOINT [dotnet, TaskYönetimSistemi.dll]