Add-Migration initialMigration -Context UserManagement.Persistence.UserManagementDbContext -OutputDir Data/Migrations/Application
Update-database -Context UserManagementDbContext


Add-Migration initialIntegrationMigration -Context IntegrationEventLogContext -OutputDir "D:/Promentum-ServicesAndWebApps/src/Services/UserManagement/UserManagement.Persistence/Data/IntegrationMigrations" -Project UserManagement.Persistence -StartupProject UserManagement.API
Update-database -Context IntegrationEventLogContext

dotnet ef migrations add initialIntegrationMigration \
    --context IntegrationEventLogContext \
    --output-dir "/Users/macbook/Repository/Promentum-ServicesAndWebApps/src/Services/UserManagement/UserManagement.Persistence/Data/IntegrationMigrations" \
    --project /Users/macbook/Repository/Promentum-ServicesAndWebApps/src/Services/UserManagement/UserManagement.Persistence/UserManagement.Persistence.csproj \
    --startup-project /Users/macbook/Repository/Promentum-ServicesAndWebApps/src/Services/UserManagement/UserManagement.API/UserManagement.API.csproj


dotnet ef database update --context IntegrationEventLogContext