Add-Migration RequestedSubscriptionFieldAdded -Context Subscription.Persistence.SubscriptionDbContext -OutputDir Data/Migrations/Application
Update-database -Context SubscriptionDbContext


Add-Migration initialIntegrationMigration -Context IntegrationEventLogContext -OutputDir "D:/Repository/Promentum-ServicesAndWebApps/src/Services/Subscription/Subscription.Persistence/Data/IntegrationMigrations" -Project Subscription.Persistence -StartupProject Subscription.API

dotnet ef migrations add RequestedSubscriptionFieldAdded --context SubscriptionDbContext --output-dir "D:/Repository/Promentum-ServicesAndWebApps/src/Services/Subscription/Subscription.Persistence/Data/Migrations/Application" --project D:/Repository/Promentum-ServicesAndWebApps/src/Services/Subscription/Subscription.Persistence/Subscription.Persistence.csproj --startup-project D:/Repository/Promentum-ServicesAndWebApps/src/Services/Subscription/Subscription.API/Subscription.API.csproj                                                                                                                                     
dotnet ef database update --context SubscriptionDbContext

dotnet ef migrations add initialIntegrationMigration \
    --context IntegrationEventLogContext \
    --output-dir "/Users/macbook/Repository/Promentum-ServicesAndWebApps/src/Services/Subscription/Subscription.Persistence/Data/IntegrationMigrations" \
    --project /Users/macbook/Repository/Promentum-ServicesAndWebApps/src/Services/Subscription/Subscription.Persistence/Subscription.Persistence.csproj \
    --startup-project /Users/macbook/Repository/Promentum-ServicesAndWebApps/src/Services/Subscription/Subscription.API/Subscription.API.csproj


dotnet ef database update --context IntegrationEventLogContext