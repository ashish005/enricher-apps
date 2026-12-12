using Shared.Core.Domains;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace TMS.DomainEntities
{
    public class VehicleType: OrgEntityAudit
    {
        //Definitive SUV,MUV, Loader,MINI,Truck
        public int Id { get; set; }  
        [StringLength(100)]
        public string Name { get; set; }
        [StringLength(50)]
        public string MasterType { get; set; }
        public bool IsForGoods { get; set; }
   }
}