using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF01_ASS_2.Model
{
    public class Badge
    {
        public int Id { get; set; }

        public string Number { get; set; }
        public DateTime IssuedDate { get; set; }
        public string Tier { get; set; } // Standard / VIP

        public int AttendeeId { get; set; }
        public Attendee Attendee { get; set; }
    }
}
