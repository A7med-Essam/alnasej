using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Shared.Helpers
{
    public class ValidationResult
    {
        public string Key { get; set; }
        public string ValidationError { get; set; }
    }
}
