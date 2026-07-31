using System;
using System.Collections.Generic;
using System.Text;

namespace HW5.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Rating { get; set; }
        public string Surname { get; set; } = null!;
        public List<GroupStudent> GroupsStudents { get; set; } = new();
    }
}
