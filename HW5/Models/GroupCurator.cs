using System;
using System.Collections.Generic;
using System.Text;

namespace HW5.Models
{
    public class GroupCurator
    {
        public int Id { get; set; }
        public int CuratorId { get; set; }
        public Curator Curator { get; set; } = null!;
        public int GroupId { get; set; }
        public Group Group { get; set; } = null!;
    }
}
