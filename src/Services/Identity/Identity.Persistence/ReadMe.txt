Add-Migration initialMigration -Context Identity.Persistence.ApplicationDbContext -OutputDir Data/Migrations/Application
Update-database -Context ApplicationDbContext


Add-Migration initialIntegrationMigration -Context IntegrationEventLogContext -OutputDir "D:/Promentum-ServicesAndWebApps/src/Services/Identity/Identity.Persistence/Data/IntegrationMigrations" -Project Identity.Persistence -StartupProject Identity.API

update-database -Context IntegrationEventLogContext