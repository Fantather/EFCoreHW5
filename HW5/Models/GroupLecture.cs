using System;
using System.Collections.Generic;
using System.Text;

namespace HW5.Models
{
    public class GroupLecture
    {
        public int Id { get; set; }
        public int GroupId { get; set; }
        public Group Group { get; set; } = null!;
        public int LectureId { get; set; }
        public Lecture Lecture { get; set; } = null!;
    }
}
