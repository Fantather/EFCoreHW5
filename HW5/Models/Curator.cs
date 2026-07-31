using System;
using System.Collections.Generic;
using System.Text;

namespace HW5.Models
{
    public class Curator
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Surname { get; set; } = null!;
        public List<GroupCurator> GroupsCurators { get; set; } = new();
    }
}
