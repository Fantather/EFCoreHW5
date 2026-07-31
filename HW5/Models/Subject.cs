using System;
using System.Collections.Generic;
using System.Text;

namespace HW5.Models
{
    public class Subject
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public List<Lecture> Lectures { get; set; } = new();
    }
}
