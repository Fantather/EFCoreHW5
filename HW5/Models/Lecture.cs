using System;
using System.Collections.Generic;
using System.Text;

namespace HW5.Models
{
    public class Lecture
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int SubjectId { get; set; }
        public Subject Subject { get; set; } = null!;
        public int TeacherId { get; set; }
        public Teacher Teacher { get; set; } = null!;
        public List<GroupLecture> GroupsLectures { get; set; } = new();
    }
}
