Add-Migration initialMigration -Context Notification.Persistence.NotificationDbContext -OutputDir Data/Migrations/Application
Update-database -Context NotificationDbContext


Add-Migration initialIntegrationMigration -Context IntegrationEventLogContext -OutputDir "D:/Promentum-ServicesAndWebApps/src/Services/Notification/Notification.Persistence/Data/IntegrationMigrations" -Project Notification.Persistence -StartupProject Notification.API


dotnet ef migrations add initialIntegrationMigration \
    --context IntegrationEventLogContext \
    --output-dir "/Users/macbook/Repository/Promentum-ServicesAndWebApps/src/Services/Notification/Notification.Persistence/Data/IntegrationMigrations" \
    --project /Users/macbook/Repository/Promentum-ServicesAndWebApps/src/Services/Notification/Notification.Persistence/Notification.Persistence.csproj \
    --startup-project /Users/macbook/Repository/Promentum-ServicesAndWebApps/src/Services/Notification/Notification.API/Notification.API.csproj


dotnet ef database update --context IntegrationEventLogContext