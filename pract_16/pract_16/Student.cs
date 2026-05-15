using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace pract_16
{
    class Student
    {
        private string name;
        private string group;
        private string major;
        public List<Subject> Subjects { get; set; } = new List<Subject>();
        public string Name { get { return name; } set { name = value; } }
        public string Group { get { return group; } set { group = value; } }
        public string Major { get { return major; } set { major = value; } }
        public Student() { }
        public Student(string name, string group, string major)
        {
            this.name = name;
            this.group = group;
            this.major = major;
        }
        public string PerformanceString
        {
            get
            {
                if (Subjects == null || Subjects.Count == 0) return "Нет оценок";
                return string.Join(", ", Subjects.Select(s => $"{s.Title}: {s.Grade}"));
            }
        }
    } 
}
