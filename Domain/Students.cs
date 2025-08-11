using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain
{
    public class Students
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength  (50)]
        public string? Name { get; set; }

        [MaxLength (50)]
        public string? Email { get; set; }

        public ICollection<StudentCourse> StudentCourse { get; set; }
    }
}
