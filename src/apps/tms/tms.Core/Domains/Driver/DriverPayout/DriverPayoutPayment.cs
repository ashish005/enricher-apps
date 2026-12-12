using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;
using Shared.Core.Enums;

namespace TMS.DomainEntities
{
    public class DriverPayoutPayment : OrgEntityAudit
    {
        public int Id { get; set; }
        public int PayoutId { get; set; }
        public int PaymentId { get; set; }
        public virtual DriverPayout Payout { get; set; } = null!;
        public virtual Payment Payment { get; set; } = null!;

        public object GetGridRow()
        {
            return new
            {
                Id = Id,
                PayoutId = PayoutId,
                TrxnModeId = Payment.TrxnModeId,
                TransactionId = Payment.Transaction?.Id,

                VoucherTypeId = Payment.VoucherTypeId,
                PartyId = Payment.PartyId,
                UserId = Payment.UserId,

                VoucherNo = Payment.VoucherNo,
                VoucherDate = Payment.VoucherDate,
                NetAmount = Payment.NetAmount,
                Remark = Payment.Remark,

                TrxnModeName = Payment.TrxnMode.Name,
                Head = Payment.User.Name,
                Roles = Payment.User.UserRoleMapper.Select(r => r.Role.Name)
            };
        }
    }
}