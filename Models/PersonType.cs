using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerSession.Entities.Models
{
    public class PersonType
    {
        public int Id { get; set; }
        public string TypeName { get; set; } // Normal / VIP
        public int Priority { get; set; }
    }
}
