using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RMS.DomainEntities;
using Shared.Infra.Persistence;
using Shared.Infra.Persistence.DbContext;
using Shared.Infra;

namespace Rms.Infra.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options, ITenantContext tenantContext, ILogger<AppDbContext> logger) : CoreDbContext(options, tenantContext, logger), IAppDbContext
{
    private const string DefaultSchema = "rms";

    public override string Schema => DefaultSchema;

    public DbSet<Customer> Customers { get; set; } = null!;
    public DbSet<Employee> Employees { get; set; } = null!;
    public DbSet<Project> Projects { get; set; } = null!;
    public DbSet<ProjectModule> ProjectModules { get; set; } = null!;
    public DbSet<ProjectResource> ProjectResources { get; set; } = null!;
    public DbSet<ProjectProcess> ProjectProcesses { get; set; } = null!;
    public DbSet<ProjectTask> ProjectTasks { get; set; } = null!;
    public DbSet<ProjectPhaseTracker> ProjectPhaseTrackers { get; set; } = null!;
    public DbSet<OrgWorkflow> OrgWorkflows { get; set; } = null!;
    public DbSet<OrgWorkflowPhase> OrgWorkflowPhases { get; set; } = null!;
    public DbSet<ProjectType> ProjectTypes { get; set; } = null!;
    public DbSet<ProjectCategory> ProjectCategories { get; set; } = null!;
    public DbSet<ProjectDivision> ProjectDivisions { get; set; } = null!;
    public DbSet<ProjectBillingType> ProjectBillingTypes { get; set; } = null!;
    public DbSet<ProjectResourceType> ProjectResourceTypes { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema(DefaultSchema);

        builder.Entity<Employee>()
            .HasMany(e => e.ManagedProjects)
            .WithOne(p => p.Manager)
            .HasForeignKey(p => p.ManagerId);

        builder.Entity<Employee>()
            .HasMany(e => e.ExecutiveModules)
            .WithOne(m => m.EmpExecutive)
            .HasForeignKey(m => m.EmpExecutiveId);

        builder.Entity<Employee>()
            .HasMany(e => e.ExecutiveResources)
            .WithOne(r => r.EmpExecutive)
            .HasForeignKey(r => r.EmpExecutiveId);

        base.OnModelCreating(builder);
    }
}
