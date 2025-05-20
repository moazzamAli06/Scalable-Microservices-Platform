Add-Migration initialMigration -Context Identity.Persistence.ApplicationDbContext -OutputDir Data/Migrations/Application
Update-database -Context ApplicationDbContext


Add-Migration initialIntegrationMigration -Context IntegrationEventLogContext -OutputDir "D:/Promentum-ServicesAndWebApps/src/Services/Identity/Identity.Persistence/Data/IntegrationMigrations" -Project Identity.Persistence -StartupProject Identity.API

update-database -Context IntegrationEventLogContext


dotnet tool install --global dotnet-ef

dotnet ef migrations add sessionIdFieldIntroducedInRefreshTokenTable --context ApplicationDbContext --output-dir "D:/Promentum-ServicesAndWebApps/src/Services/Identity/Identity.Persistence/Data/Migrations/Application" --project D:/Promentum-ServicesAndWebApps/src/Services/Identity/Identity.Persistence/Identity.Persistence.csproj --startup-project D:/Promentum-ServicesAndWebApps/src/Services/Identity/Identity.API/Identity.API.csproj
dotnet ef database update --context ApplicationDbContext

dotnet ef migrations add initialIntegrationMigration \
    --context IntegrationEventLogContext \
    --output-dir "D:/Promentum-ServicesAndWebApps/src/Services/Identity/Identity.Persistence/Data/IntegrationMigrations" \
    --project Identity.Persistence \
    --startup-project Identity.API


dotnet ef migrations add initialIntegrationMigration \
    --context IntegrationEventLogContext \
    --output-dir "D:/Promentum-ServicesAndWebApps/src/Services/Identity/Identity.Persistence/Data/IntegrationMigrations" \
    --project /Users/macbook/Repository/Promentum-ServicesAndWebApps/src/Services/Identity/Identity.Persistence/Identity.Persistence.csproj \
    --startup-project /Users/macbook/Repository/Promentum-ServicesAndWebApps/src/Services/Identity/Identity.API/Identity.API.csproj


dotnet ef database update --context IntegrationEventLogContext
