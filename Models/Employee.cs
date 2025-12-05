

namespace EF_CORE_T2_AutoMapper.Models
{
    public class Employee
    {
        public int Id { get; set; }                // Primary Key

        public string Name { get; set; }           // Employee Name

        public decimal Salary { get; set; }        // Salary

        public DateTime JoiningDate { get; set; }  // Date of joining

        // 🔹 Foreign Key
        public int DepartmentId { get; set; }

        // 🔹 Navigation Property (virtual for Lazy Loading)
        public virtual Department Department { get; set; }
    }
}
