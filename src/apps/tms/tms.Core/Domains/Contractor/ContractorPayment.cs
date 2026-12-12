using Shared.Core.Domains;
namespace TMS.DomainEntities
{
    public class ContractorPayment : OrgEntityAudit
    {
        public int Id { get; set; }
        public int PayoutId { get; set; }
        public int PaymentId { get; set; }
        public virtual VehiclePayout Payout { get; set; } = null!;
        public virtual Payment Payment { get; set; } = null!;
    }
}