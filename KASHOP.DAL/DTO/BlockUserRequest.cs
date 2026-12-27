using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KASHOP.DAL.DTO
{
    public class BlockUserRequest
    {
        [Range(1,3650)]
        public int? DurationInDays { get; set; }
        public string Reason { get; set; }
    }
}
