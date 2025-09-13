using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs
{
    public  class UserStoreDto
    {
        public int UserId { get; set; }
        public int StoreId { get; set; }
        public bool Bind { get; set; }
    }
}
