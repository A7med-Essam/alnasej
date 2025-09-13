using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductManagement
{
    public class ModelTypelDto
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public List<CommonSimpleDTO> DetailList{ get; set; }
    }
    }
