using System;

namespace AlnaseejErp.Domain.DTOs.ProductionManagement
{
    public class ShowSizelDto
    {
        public string CustName { get; set; }
        public string Telephone { get; set; }
        public double Invvalue { get; set; }
        public int ManOrderTypeID { get; set; }
        public int Custid { get; set; }
        public int ID { get; set; }
        public DateTime Date { get; set; }
        public DateTime ValidUntil { get; set; }
        public string BranchNameEn { get; set; }
        public string BranchNameAr { get; set; }
        public string Desc { get; set; }
        public int Jobid { get; set; }
        public string DeliveryNameEn { get; set; }
        public string DeliveryNameAr { get; set; }
        public int Statusid { get; set; }
        public string Manstatusid { get; set; }
        public string UIG_IMG_M { get; set; }
        public string Mobile { get; set; }
        public string SalesManName { get; set; }
        public string SizeManName { get; set; }
    }
}
