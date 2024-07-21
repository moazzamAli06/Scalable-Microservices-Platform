Add-Migration initialMigration -Context Subscription.Persistence.SubscriptionDbContext -OutputDir Data/Migrations/Application
Update-database -Context SubscriptionDbContext
