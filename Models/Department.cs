using System.Collections.Generic;

namespace EF_CORE_T2_AutoMapper.Models
{
    public class Department
    {
        public int Id { get; set; }          // PK
        public string Name { get; set; }     // Department Name

        // Navigation Property - One Department → Many Employees
        public virtual ICollection<Employee> Employees { get; set; }
    }
}