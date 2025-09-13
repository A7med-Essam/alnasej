using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ArApNoteType
    {
        public ArApNoteType()
        {
            ArApNotifications = new HashSet<ArApNotification>();
        }

        public short FId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }

        public virtual ICollection<ArApNotification> ArApNotifications { get; set; }
    }
}
