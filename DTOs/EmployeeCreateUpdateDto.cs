namespace EF_CORE_T2_AutoMapper.DTOs
{
   
        public class EmployeeCreateUpdateDto
        {
            public string Name { get; set; }

            public decimal Salary { get; set; }

            public DateTime JoiningDate { get; set; }

            public int DepartmentId { get; set; }
        }

}
