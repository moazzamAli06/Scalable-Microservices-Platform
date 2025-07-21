Add-Migration initialMigration -Context UserManagement.Persistence.UserManagementDbContext -OutputDir Data/Migrations/Application
Update-database -Context UserManagementDbContext


dotnet ef migrations add CompanyFavouriteEntityIntroductionMigration --context UserManagementDbContext --output-dir "D:/Promentum-ServicesAndWebApps/src/Services/UserManagement/UserManagement.Persistence/Data/Migrations/Application" --project D:/Promentum-ServicesAndWebApps/src/Services/UserManagement/UserManagement.Persistence/UserManagement.Persistence.csproj --startup-project D:/Promentum-ServicesAndWebApps/src/Services/UserManagement/UserManagement.API/UserManagement.API.csproj                                                                                                                                     

dotnet ef database update --context UserManagementDbContext
==================================================================================================================================================================

Add-Migration initialIntegrationMigration -Context IntegrationEventLogContext -OutputDir "D:/Promentum-ServicesAndWebApps/src/Services/UserManagement/UserManagement.Persistence/Data/IntegrationMigrations" -Project UserManagement.Persistence -StartupProject UserManagement.API
Update-database -Context IntegrationEventLogContext

Add-Migration UserProfileVisibilityIntroductionMigration -Context UserManagement.Persistence.UserManagementDbContext -OutputDir Data/Migrations/Application -verbose

dotnet ef migrations add initialIntegrationMigration \
    --context IntegrationEventLogContext \
    --output-dir "/Users/macbook/Repository/Promentum-ServicesAndWebApps/src/Services/UserManagement/UserManagement.Persistence/Data/IntegrationMigrations" \
    --project /Users/macbook/Repository/Promentum-ServicesAndWebApps/src/Services/UserManagement/UserManagement.Persistence/UserManagement.Persistence.csproj \
    --startup-project /Users/macbook/Repository/Promentum-ServicesAndWebApps/src/Services/UserManagement/UserManagement.API/UserManagement.API.csproj


dotnet ef database update --context IntegrationEventLogContext