using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ArabyTempView
    {
        public int EmpCode { get; set; }
        public string EmpName { get; set; }
        public int DepartmentId { get; set; }
        public string DepartName { get; set; }
        public long LogId { get; set; }
        public DateTime LogDate { get; set; }
        public string ArriveTime { get; set; }
        public string DelayTime { get; set; }
        public string ArriveAt { get; set; }
        public int? DelayInMinutes { get; set; }
        public decimal DelayTimeCount { get; set; }
        public string DelayPeriod { get; set; }
        public decimal DelayValue { get; set; }
        public string LeaveTime { get; set; }
        public string OverTime { get; set; }
        public string LeaveAt { get; set; }
        public int? OverTimeInMinutes { get; set; }
        public decimal OverTimeCount { get; set; }
        public string OverPeriod { get; set; }
        public decimal OverValue { get; set; }
        public int StatusId { get; set; }
        public string FNameA { get; set; }
        public string AbsentWithoutPermission { get; set; }
        public decimal WithoutTimeCount { get; set; }
        public decimal WithoutValue { get; set; }
        public string AbsentWithPermission { get; set; }
        public decimal WithTimeCount { get; set; }
        public decimal WithValue { get; set; }
        public int? LeaveBeforeTime { get; set; }
        public decimal LeveBeforeTimeCount { get; set; }
        public string LeveBeforePeriod { get; set; }
        public decimal LeveBeforeValue { get; set; }
        public double? Punishment { get; set; }
        public double? Rewards { get; set; }
        public int? WithoutInmonth { get; set; }
        public int? WithoutInYear { get; set; }
        public int? WithInmonth { get; set; }
        public int? WithInYear { get; set; }
        public int? Alternative { get; set; }
        public int? ServiceYears { get; set; }
        public int? ServiceMonthes { get; set; }
        public string BranchName { get; set; }
        public string SectionName { get; set; }
        public decimal? DelayInmonth { get; set; }
        public decimal? DelayInYear { get; set; }
        public int PeriodId { get; set; }
        public int? BranchCode { get; set; }
        public int SectionCode { get; set; }
        public double? DelayValueInMonth { get; set; }
        public double? DelayValueInYear { get; set; }
        public int? LeaveBeforeTimeInmonth { get; set; }
        public int? LeaveBeforeTimeInYear { get; set; }
    }
}
