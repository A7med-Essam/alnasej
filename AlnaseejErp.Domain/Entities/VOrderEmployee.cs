using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VOrderEmployee
    {
        public int FId { get; set; }
        public string FName { get; set; }
        public DateTime FDate { get; set; }
        public int FImpoId { get; set; }
        public int FBuildingId { get; set; }
        public int FUnitId { get; set; }
        public int FServiceId { get; set; }
        public string FServDesc { get; set; }
        public string FDemand { get; set; }
        public DateTime FServDate { get; set; }
        public int FStateId { get; set; }
        public string FRefuse { get; set; }
        public string FFeild1 { get; set; }
        public string FFeild2 { get; set; }
        public string FFeild3 { get; set; }
        public string FDesc { get; set; }
        public DateTime FExecDate { get; set; }
        public int FServProvId { get; set; }
        public decimal FCost { get; set; }
        public int FLoadingId { get; set; }
        public int FSupplierId { get; set; }
        public int PercProp { get; set; }
        public string Fduration { get; set; }
        public string Frate { get; set; }
        public DateTime? LastOrderDemand { get; set; }
        public int? OrderCount { get; set; }
        public string OrderStatus { get; set; }
        public DateTime? ActualEndDate { get; set; }
        public decimal? ActualLabourValue { get; set; }
        public string ActualMaterialDescription { get; set; }
        public string ActualMaterialDescriptionA { get; set; }
        public decimal? ActualMaterialValue { get; set; }
        public decimal? ActualTotalOrderValue { get; set; }
        public DateTime? EndDate { get; set; }
        public string ExtraOrderDescription { get; set; }
        public string ExtraOrderDescriptionA { get; set; }
        public string FnameA { get; set; }
        public decimal? LabourValue { get; set; }
        public string MaterialDescription { get; set; }
        public string MaterialDescriptionA { get; set; }
        public decimal? MaterialValue { get; set; }
        public decimal? TotalOrderValue { get; set; }
        public string LoadingName { get; set; }
        public string SupplierName { get; set; }
        public string ServiceName { get; set; }
        public string BuldingName { get; set; }
        public string UnitName { get; set; }
        public string LoadingNameA { get; set; }
        public string SupplierNameA { get; set; }
        public string ServiceNameA { get; set; }
        public string BuldingNameA { get; set; }
        public string UnitNameA { get; set; }
        public string Periority { get; set; }
        public string Duration { get; set; }
        public string OrderStatusValue { get; set; }
        public string PeriorityA { get; set; }
        public string DurationA { get; set; }
        public string OrderStatusValueA { get; set; }
        public string FdurationValue { get; set; }
        public string FdurationValueA { get; set; }
        public string EmployeeId { get; set; }
        public decimal OrderHourShare { get; set; }
        public float HourCost { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeArabicName { get; set; }
    }
}
