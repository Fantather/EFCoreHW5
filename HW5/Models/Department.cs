using System;
using System.Collections.Generic;
using System.Text;

namespace HW5.Models
{
    public class Department
    {
        public int Id { get; set; }
        public int Building { get; set; }
        public decimal Financing { get; set; }
        public string Name { get; set; } = null!;
        public int FacultyId { get; set; }
        public Faculty Faculty { get; set; } = null!;
        public List<Group> Groups { get; set; } = new();
    }
}
