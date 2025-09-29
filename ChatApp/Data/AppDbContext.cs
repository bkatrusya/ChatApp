using Microsoft.EntityFrameworkCore;
using ChatApp.Models;

namespace ChatApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<User> Users { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<GroupRelation> GroupRelations { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<GMessage> GMessages { get; set; }
        public DbSet<UMessage> UMessages { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ChangeTracker.DetectChanges();

            var auditEntries = new List<AuditLog>();

            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.Entity is AuditLog || entry.State == EntityState.Detached || entry.State == EntityState.Unchanged)
                    continue;

                var audit = new AuditLog
                {
                    TableName = entry.Entity.GetType().Name,
                    Action = entry.State.ToString(),
                    Timestamp = DateTime.UtcNow,
                    Key = entry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey())?.CurrentValue?.ToString() ?? "N/A",
                    Changes = "{}" 
                };
                
                var changes = new Dictionary<string, object>();

                foreach (var prop in entry.Properties)
                {
                    switch (entry.State)
                    {
                        case EntityState.Added:
                            changes[prop.Metadata.Name] = prop.CurrentValue;
                            break;
                        case EntityState.Deleted:
                            changes[prop.Metadata.Name] = prop.OriginalValue;
                            break;
                        case EntityState.Modified:
                            if (prop.IsModified)
                                changes[prop.Metadata.Name] = new { Original = prop.OriginalValue, Current = prop.CurrentValue };
                            break;
                    }
                }

                audit.Changes = System.Text.Json.JsonSerializer.Serialize(changes);
                audit.UserId = "System"; 

                auditEntries.Add(audit);
            }
            
            var result = await base.SaveChangesAsync(cancellationToken);
            
            if (auditEntries.Any())
            {
                AuditLogs.AddRange(auditEntries);
                await base.SaveChangesAsync(cancellationToken);
            }

            return result;
        }


    }
}