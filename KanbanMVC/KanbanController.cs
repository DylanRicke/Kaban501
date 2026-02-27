using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace KanbanMVC
{
    public class KanbanController
    {
        private KanbanModel model;
        public RefreshViewDel RefreshView; 

        public void NewTask(KanbanTaskModel task) 
        {
            
            switch(task.Status) 
            {
                case Status.ToDo: model.ToDoList.Add(task); break;
                case Status.WorkingOn: model.WorkingOnList.Add(task);break;
                case Status.Done: model.DoneList.Add(task); break;
            }
            RefreshView(model.ToDoList, model.WorkingOnList, model.DoneList);
        }
        public void DeleteTask(KanbanTaskModel task) 
        {
            switch (task.Status)
            {
                case Status.ToDo: model.ToDoList.Remove(task); break;
                case Status.WorkingOn: model.WorkingOnList.Remove(task); break;
                case Status.Done: model.DoneList.Remove(task); break;
            }
        }
        public void SaveModel() 
        {
             List<string> lines = new List<string>();

            foreach (KanbanTaskModel task in model.ToDoList)
                lines.Add(task.ConvertToSave());
            foreach (KanbanTaskModel task in model.WorkingOnList)
                lines.Add(task.ConvertToSave());
            foreach (KanbanTaskModel task in model.DoneList)
                lines.Add(task.ConvertToSave());

            File.WriteAllLines("GoalActivity.txt", lines);
        }
        public void LoadModel() 
        {
            string filePath = "GoalActivity.txt";

            if (!File.Exists(filePath))
                return;

            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] properties = line.Split(',');
                    DateTime date = DateTime.Parse(properties[2]);
                    Status status = Enum.Parse<Status>(properties[3]);
                    KanbanTaskModel task = new KanbanTaskModel(properties[0], properties[1], date, status, int.Parse(properties[4]));
                    if (task.Status == Status.ToDo)
                        SortPriority(task, model.ToDoList);
                    else if (task.Status == Status.WorkingOn)
                        SortPriority(task, model.WorkingOnList);
                    else if (task.Status == Status.Done)
                        SortPriority(task, model.DoneList);

                    RefreshView(model.ToDoList, model.WorkingOnList, model.DoneList); //make delegate

                }
            }
        }
        private void SortPriority(KanbanTaskModel task,  List<KanbanTaskModel> list) 
        {
            if (list.Count() == 0)
                list.Add(task);
            else
            {
                for (int i = 0; i < list.Count(); i++)
                {
                    if (task.Priority < list[i].Priority)
                    {
                        list.Insert(i, task);
                        return;
                    }
                    else if (i == list.Count() - 1)
                    {
                        list.Add(task);
                        return;
                    }
                }
            }
        }
        public void EditTask(KanbanTaskModel task) 
        {
            if (task != null)
            {
                if (task.Status == Status.ToDo)
                {
                    model.ToDoList.Remove(task);
                }
                if (task.Status == Status.WorkingOn)
                {
                    model.WorkingOnList.Remove(task);
                }
                if (task.Status == Status.Done)
                {
                    model.DoneList.Remove(task);
                }
                AddEditView addEdit = new AddEditView(task);
                addEdit.ShowDialog();
                if (task.Status == Status.ToDo)
                {
                    if (model.ToDoList.Count <= 14)
                    {
                        SortPriority(task, model.ToDoList);
                    }
                    else
                        MessageBox.Show("To Do Box Full");
                }
                if (task.Status == Status.WorkingOn)
                {
                    if (model.WorkingOnList.Count <= 2)
                    {
                        SortPriority(task, model.WorkingOnList);
                    }
                    else
                        MessageBox.Show("Working On Box Full");
                }
                if (task.Status == Status.Done)
                {
                    SortPriority(task, model.DoneList);
                }
                RefreshView(model.ToDoList, model.WorkingOnList, model.DoneList);
            }
        }
    }
}
