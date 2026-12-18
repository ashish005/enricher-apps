using Shared.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace TMS.DomainEntities
{
	public class VehicleModel : OrgEntityAudit
	{
		//Definitive Maruti ALTO 800, Punch
		public int Id { get; set; }
		[StringLength(100)]
		public string Name { get; set; } = null!;
		[StringLength(50)] public string? Code { get; set; }
		public int ManufactureId { get; set; }
		public int VehicleTypeId { get; set; }
		public int FuelTypeId { get; set; }
		public double Mileage { get; set; }

		public virtual VehicleManufacturer Manufacture { get; set; } = null!;
		public virtual FuelType FuelType { get; set; } = null!;
		public virtual VehicleType VehicleType { get; set; } = null!;
	}
}
