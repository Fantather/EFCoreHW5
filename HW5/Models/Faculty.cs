using System;
using System.Collections.Generic;
using System.Text;

namespace HW5.Models
{
    public class Faculty
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public List<Department> Departments { get; set; } = new();
    }
}
