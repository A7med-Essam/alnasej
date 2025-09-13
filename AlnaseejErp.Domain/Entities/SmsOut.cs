using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class SmsOut
    {
        public int SmsOutId { get; set; }
        public string SmsOutReceiver { get; set; }
        public string SmsOutOperator { get; set; }
        public string SmsOutMsgtype { get; set; }
        public string SmsOutSender { get; set; }
        public string SmsOutReference { get; set; }
        public string SmsOutStatus { get; set; }
        public DateTime? SmsOutSenttime { get; set; }
        public DateTime? SmsOutReceivedtime { get; set; }
        public string SmsOutUser { get; set; }
        public int? SmsOutLang { get; set; }
        public long? SmsOutUfId { get; set; }
        public string SmsOutMsgView { get; set; }
        public int? SmsCount { get; set; }
        public int? SmsStatus { get; set; }
        public string SmsId { get; set; }
        public int? SmsResentcount { get; set; }
        public string SmsResent { get; set; }
    }
}
