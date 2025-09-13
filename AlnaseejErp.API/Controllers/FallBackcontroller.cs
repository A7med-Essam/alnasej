using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AlnaseejErp.API.Controllers
{
    public class FallBackcontroller:Controller
    {
       public ActionResult Index()
        {
            return PhysicalFile(Path.Combine
                                       (Directory.GetCurrentDirectory(), "wwwroot", "index.html"), 
                                "text/html");
        }
    }
}
