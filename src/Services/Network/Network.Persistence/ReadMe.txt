Add-Migration entityIdRemovedIntegrationMigration -Context Network.Persistence.NetworkDbContext -OutputDir Data/Migrations/Application
Update-database -Context NetworkDbContext

dotnet ef migrations add connectEntityNavigationIssueFixedMigration --context NetworkDbContext --output-dir "D:/Promentum-ServicesAndWebApps/src/Services/Network/Network.Persistence/Data/Migrations/Application" --project D:/Promentum-ServicesAndWebApps/src/Services/Network/Network.Persistence/Network.Persistence.csproj --startup-project D:/Promentum-ServicesAndWebApps/src/Services/Network/Network.API/Network.API.csproj                                                                                                                                     

dotnet ef database update --context NetworkDbContext
==================================================================================================================================================================

Add-Migration initialIntegrationMigration -Context IntegrationEventLogContext -OutputDir "D:/Promentum-ServicesAndWebApps/src/Services/Network/Network.Persistence/Data/IntegrationMigrations" -Project Network.Persistence -StartupProject Network.API


dotnet ef migrations add connectEntityNavigationIssueFixedMigration --context NetworkDbContext --output-dir "D:/Promentum-ServicesAndWebApps/src/Services/Network/Network.Persistence/Data/Migrations/Application" --project D:/Promentum-ServicesAndWebApps/src/Services/Network/Network.Persistence/Network.Persistence.csproj --startup-project D:/Promentum-ServicesAndWebApps/src/Services/Network/Network.API/Network.API.csproj


dotnet ef database update --context IntegrationEventLogContext