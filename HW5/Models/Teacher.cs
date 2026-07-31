using System;
using System.Collections.Generic;
using System.Text;

namespace HW5.Models
{
    public class Teacher
    {
        public int Id { get; set; }
        public bool IsProfessor { get; set; }
        public string Name { get; set; } = null!;
        public decimal Salary { get; set; }
        public string Surname { get; set; } = null!;
        public List<Lecture> Lectures { get; set; } = new();
    }
}
