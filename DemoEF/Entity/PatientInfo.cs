using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoEF.Entity
{
    [Table("PatientInfo")]
    public class PatientInfo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AutoID { get; set; }
        [Required]
        public string PatientID { get; set; }
        [Required]
        public string PatientName { get; set; }
        [Required]
        public string Gender { get; set; }
        public string BirthDay { get; set; }
        public int PatientAge { get; set; }
    }
}
