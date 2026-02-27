using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kanban501
{
    public class KabanTask
    {
        public string Name { get; set; } = "";

        public string Resources { get; set; } = "";

        public DateTime DueDate { get; set; } = DateTime.Now;

        public string Status { get; set; } = "";

        public int Priority { get; set; } = 2;


        public KabanTask() { }
        public KabanTask(string n, string r, DateTime d, string s, int p) 
        {
            Name = n;
            Resources = r;
            DueDate = d;
            Status = s;
            Priority = p;
        }
        public override string ToString()
        {
            return Name;
        }
        public string ConvertToSave()
        {
            string text = string.Format("{0},{1},{2},{3},{4}", Name, Resources, DueDate.ToString(), Status, Priority);
            return text;
        }
    }
}
