Add-Migration initialMigration -Context Subscription.Persistence.SubscriptionDbContext -OutputDir Data/Migrations/Application
Update-database -Context SubscriptionDbContext


Add-Migration initialIntegrationMigration -Context IntegrationEventLogContext -OutputDir "D:/Promentum-ServicesAndWebApps/src/Services/Subscription/Subscription.Persistence/Data/IntegrationMigrations" -Project Subscription.Persistence -StartupProject Subscription.API