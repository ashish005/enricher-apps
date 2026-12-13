using IMS.CoreEntities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Infra.Persistence;
using Shared.Infra.Persistence.DbContext.Helper;
using Shared.Infra;

namespace Edu.Infra.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options, ITenantContext tenantContext, ILogger<AppDbContext> logger)
    : CoreDbContext(options, tenantContext, logger)
{
    private const string DefaultSchema = "edu";

    public string Schema => DefaultSchema;

    // Study / course masters
    public DbSet<StudyBoardType> StudyBoardTypes => Set<StudyBoardType>();
    public DbSet<StudyDegreeType> StudyDegreeTypes => Set<StudyDegreeType>();
    public DbSet<StudyLevelType> StudyLevelTypes => Set<StudyLevelType>();
    public DbSet<StudyModeType> StudyModeTypes => Set<StudyModeType>();
    public DbSet<StudyProgramType> StudyProgramTypes => Set<StudyProgramType>();
    public DbSet<StudyStreamType> StudyStreamTypes => Set<StudyStreamType>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<CourseSection> CourseSections => Set<CourseSection>();
    public DbSet<CourseBranchMapping> CourseBranchMappings => Set<CourseBranchMapping>();
    public DbSet<CourseStudyMode> CourseStudyModes => Set<CourseStudyMode>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Period> Periods => Set<Period>();

    // Org structure
    public DbSet<OrgSession> OrgSessions => Set<OrgSession>();
    public DbSet<OrgBatch> OrgBatches => Set<OrgBatch>();
    public DbSet<OrgClass> OrgClasses => Set<OrgClass>();
    public DbSet<OrgClassSection> OrgClassSections => Set<OrgClassSection>();
    public DbSet<OrgTask> OrgTasks => Set<OrgTask>();

    // People (identity/accounts live in enricher-ai-extension; profiles link via external refs)
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<StudentBatch> StudentBatches => Set<StudentBatch>();
    public DbSet<ProfileDocument> ProfileDocuments => Set<ProfileDocument>();
    public DbSet<UserGenderType> UserGenderTypes => Set<UserGenderType>();
    public DbSet<UserMaritalStatusType> UserMaritalStatusTypes => Set<UserMaritalStatusType>();
    public DbSet<BloodGroup> BloodGroups => Set<BloodGroup>();
    public DbSet<UserReservationCategoryType> UserReservationCategoryTypes => Set<UserReservationCategoryType>();

    // Fees (operational fee structure/challans; accounting in enricher-ai-extension)
    public DbSet<FeeType> FeeTypes => Set<FeeType>();
    public DbSet<FeeTax> FeeTaxes => Set<FeeTax>();
    public DbSet<FeeConcessionType> FeeConcessionTypes => Set<FeeConcessionType>();
    public DbSet<FeePenalityType> FeePenalityTypes => Set<FeePenalityType>();
    public DbSet<FeePenalityTypeRule> FeePenalityTypeRules => Set<FeePenalityTypeRule>();
    public DbSet<FeePlan> FeePlans => Set<FeePlan>();
    public DbSet<FeeStructure> FeeStructures => Set<FeeStructure>();
    public DbSet<FeeStructureSchedule> FeeStructureSchedules => Set<FeeStructureSchedule>();
    public DbSet<FeeChallan> FeeChallans => Set<FeeChallan>();
    public DbSet<FeeChallanDetail> FeeChallanDetails => Set<FeeChallanDetail>();
    public DbSet<FeeChallanReceipt> FeeChallanReceipts => Set<FeeChallanReceipt>();
    public DbSet<FeeReminder> FeeReminders => Set<FeeReminder>();
    public DbSet<FrequencyType> FrequencyTypes => Set<FrequencyType>();

    // Transport
    public DbSet<Transport> Transports => Set<Transport>();
    public DbSet<Vechiles> Vechiles => Set<Vechiles>();
    public DbSet<TransportRoute> TransportRoutes => Set<TransportRoute>();
    public DbSet<TransportRouteSchedule> TransportRouteSchedules => Set<TransportRouteSchedule>();
    public DbSet<TransportUser> TransportUsers => Set<TransportUser>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema(DefaultSchema);
        base.OnModelCreatingExtension(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        builder.ApplyConfigurationsFromAssembly(typeof(Course).Assembly);

        ApplyTenantQueryFilters(builder);
    }
}
