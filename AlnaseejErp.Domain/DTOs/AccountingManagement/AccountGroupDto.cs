namespace AlnaseejErp.Domain.DTOs.AccountingManagement
{
    public class AccountGroupDto
    {
        public int Id { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
    }
}
