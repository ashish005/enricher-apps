using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core;

namespace Shared.Core.Domains;

/// <summary>
/// Audit trail of automated worker job executions. One row per job run so
/// operators can replay failures, verify idempotency, and observe worker health
/// without touching production transactional data.
/// </summary>
public class AutomationJob : OrgBranchEntityAudit
{
    public int Id { get; set; }

    /// <summary>Worker name that executed the job (e.g., RentalAutomationWorker).</summary>
    [StringLength(100)]
    public string WorkerName { get; set; } = null!;

    /// <summary>Logical job within the worker (e.g., LateFeeAccrual, LeaseInstallments).</summary>
    [StringLength(100)]
    public string JobName { get; set; } = null!;

    /// <summary>Manual, Schedule, or Outbox trigger.</summary>
    [StringLength(50)]
    public string TriggerType { get; set; } = null!;

    /// <summary>Status of the job execution (Queued, Running, Completed, Failed, Retrying, Cancelled).</summary>
    [StringLength(50)]
    public string Status { get; set; } = "Queued";

    /// <summary>Branch the job ran against.</summary>
    public Guid BranchId { get; set; }

    /// <summary>UTC window the job was responsible for.</summary>
    public DateOnly BusinessDate { get; set; }

    public DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }

    /// <summary>Total records evaluated.</summary>
    public int RecordsEvaluated { get; set; }

    /// <summary>Records successfully processed.</summary>
    public int RecordsSucceeded { get; set; }

    /// <summary>Records that failed (see ErrorDetails).</summary>
    public int RecordsFailed { get; set; }

    /// <summary>Serialised error details for the last failure.</summary>
    public string? ErrorDetails { get; set; }

    /// <summary>Serialised input parameters for replay/debugging.</summary>
    public string? Parameters { get; set; }

    public int Attempt { get; set; } = 1;

    /// <summary>Outbox message id produced by this run (for tracing).</summary>
    [StringLength(100)]
    public string? OutboxMessageId { get; set; }
}