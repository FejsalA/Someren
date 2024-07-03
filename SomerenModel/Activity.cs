using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SomerenModel
{
    public class Activity
    {
        public int ID { get; set; } //The ID to identify which activity it is.
        public string Name { get; set; }
        public int StudentCount { get; set; } // The amount of participants
        public int MentorCount { get; set; }  // Idem Dito
        public string Description { get; set; }
    }
}
