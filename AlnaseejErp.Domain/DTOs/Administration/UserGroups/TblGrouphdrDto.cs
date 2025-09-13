namespace AlnaseejErp.Domain.DTOs.Administration.UserGroups
{
    public class TblGrouphdrDto
    {
        public int Groupid { get; set; }
        public string Groupname { get; set; }
        public string Groupnamearabic { get; set; }
        public string Decription { get; set; }
        public string Descriptionarabic { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
    }
}