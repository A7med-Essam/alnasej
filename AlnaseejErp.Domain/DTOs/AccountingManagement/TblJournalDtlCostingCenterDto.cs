namespace AlnaseejErp.Domain.DTOs.AccountingManagement
{
    public class TblJournalDtlCostingCenterDto
    {
        public int JournalHdrId { get; set; }
        public int JournalDtlId { get; set; }
        public int CostCenterId { get; set; }
        public decimal Value { get; set; }
    }
}
