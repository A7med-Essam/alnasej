using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class Smssetting
    {
        public int Id { get; set; }
        public string SystemId { get; set; }
        public string HostName { get; set; }
        public int? Port { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool Ssl { get; set; }
        public int Ton { get; set; }
        public int Npi { get; set; }
        public int SystemType { get; set; }
        public bool IsDeleted { get; set; }
        public bool Active { get; set; }
        public string HttpServerUrl { get; set; }
        public string HttpServerUserField { get; set; }
        public string HttpServerPassField { get; set; }
        public string HttpServerSenderField { get; set; }
        public string HttpServerMsgField { get; set; }
        public string HttpServerRecieverField { get; set; }
        public string HttpServerEncodingEnglishField { get; set; }
        public string HttpServerEncodingArabicField { get; set; }
        public string HttpUserName { get; set; }
        public string HttpPassword { get; set; }
        public string HttpEncodingEnglish { get; set; }
        public string HttpEncodingArabic { get; set; }
    }
}
