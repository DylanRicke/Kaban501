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


        public KabanTask() { }
        public KabanTask(string n, string r, DateTime d, string s) 
        {
            Name = n;
            Resources = r;
            DueDate = d;
            Status = s;
        }
        public override string ToString()
        {
            return Name;
        }
        public string ConvertToSave()
        {
            string text = string.Format("{0},{1},{2},{3}", Name, Resources, DueDate.ToString(), Status);
            return text;
        }
    }
}
