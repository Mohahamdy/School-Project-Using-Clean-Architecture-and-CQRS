using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class Subject
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(100)]
        public string Name { get; set; }

        public DateTime Period { get; set; }

        public virtual ICollection<StudentSubject> StudentSubjects { get; set; } = [];

        public virtual ICollection<DepartmentSubject> DepartmentSubjects { get; set; } = [];
    }
}
