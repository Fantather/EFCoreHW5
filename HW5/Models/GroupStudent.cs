using System;
using System.Collections.Generic;
using System.Text;

namespace HW5.Models
{
    public class GroupStudent
    {
        public int Id { get; set; }
        public int GroupId { get; set; }
        public Group Group { get; set; } = null!;
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;
    }
}
