using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class Department
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(100)]
        public string Name { get; set; }

        public virtual ICollection<Student> Students { get; set; } = [];
        public virtual ICollection<DepartmentSubject> DepartmentSubjects { get; set; } = [];
    }
}
