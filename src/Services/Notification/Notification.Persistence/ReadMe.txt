Add-Migration initialMigration -Context Notification.Persistence.NotificationDbContext -OutputDir Data/Migrations/Application
Update-database -Context NotificationDbContext

dotnet ef migrations add UserNameColumnAddedMigration --context NotificationDbContext --output-dir "D:/Promentum-ServicesAndWebApps/src/Services/Notification/Notification.Persistence/Data/Migrations/Application" --project D:/Promentum-ServicesAndWebApps/src/Services/Notification/Notification.Persistence/Notification.Persistence.csproj --startup-project D:/Promentum-ServicesAndWebApps/src/Services/Notification/Notification.API/Notification.API.csproj                                                                                                     

dotnet ef database update --context NotificationDbContext

Add-Migration initialIntegrationMigration -Context IntegrationEventLogContext -OutputDir "D:/Promentum-ServicesAndWebApps/src/Services/Notification/Notification.Persistence/Data/IntegrationMigrations" -Project Notification.Persistence -StartupProject Notification.API


dotnet ef migrations add initialIntegrationMigration --context IntegrationEventLogContext --output-dir "D:/Promentum-ServicesAndWebApps/src/Services/Notification/Notification.Persistence/Data/IntegrationMigrations" --project D:/Promentum-ServicesAndWebApps/src/Services/Notification/Notification.Persistence/Notification.Persistence.csproj --startup-project D:/Promentum-ServicesAndWebApps/src/Services/Notification/Notification.API/Notification.API.csproj



dotnet ef database update --context IntegrationEventLogContext