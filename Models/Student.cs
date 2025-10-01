using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P01StudentSystem.Models
{
    internal class Student
    {
        public int StudentId { get; set; }

        public string Name { get; set; }

        public DateOnly Birthday { get; set; }

        public string Phone {  get; set; }

        public DateTime RegisteredOn { get; set; }
    }
}
