using System;
using System.Collections.Generic;
using System.Text;

namespace HW5.Models
{
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Year { get; set; }
        public int DepartmentId { get; set; }
        public Department Department { get; set; } = null!;

        public List<GroupCurator> GroupsCurators { get; set; } = new();
        public List<GroupLecture> GroupsLectures { get; set; } = new();
        public List<GroupStudent> GroupsStudents { get; set; } = new();
    }
}
