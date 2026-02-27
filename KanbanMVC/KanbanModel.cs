using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KanbanMVC
{
    public class KanbanModel
    {
        public List<KanbanTaskModel> ToDoList { get; set; } = new();
        public List<KanbanTaskModel> WorkingOnList { get; set; } = new();
        public List<KanbanTaskModel> DoneList { get; set; } = new();
    }
}
