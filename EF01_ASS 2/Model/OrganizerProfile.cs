using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF01_ASS_2.Model
{
    public class OrganizerProfile
    {
        [Key]
        [ ForeignKey("Organizer")]
        public int Id { get; set; }

        public string Bio { get; set; }
        public string Website { get; set; }
        public string LogoUrl { get; set; }

        public Organizer Organizer { get; set; }
    }
}
