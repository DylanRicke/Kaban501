using Kanban501;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace KanbanForms
{
    public partial class MainWindowForm : Form
    {
        private KabanTask? _selectedItem;
        public MainWindowForm()
        {
            InitializeComponent();
            this.FormClosing += MainWindowForm_FormClosing;
            this.Load += MainWindowForm_Load;
            ToDoListBox.DrawMode = DrawMode.OwnerDrawFixed;
            WorkingOnListBox.DrawMode = DrawMode.OwnerDrawFixed;
            DoneListBox.DrawMode = DrawMode.OwnerDrawFixed;

            ToDoListBox.DrawItem += ChangeToRed;
            WorkingOnListBox.DrawItem += ChangeToRed;
            DoneListBox.DrawItem += ChangeToRed;

        }

        private void NewButton_Click(object sender, EventArgs e)
        {
            KabanTask task = new KabanTask();
            AddEdit addEdit = new AddEdit(task);
            addEdit.ShowDialog();
            if (task.Status == "ToDo")
            {
                if(ToDoListBox.Items.Count <= 14) 
                    SortPriority(task, ToDoListBox);
                else
                    MessageBox.Show("Working On Box Full");
            }
            if (task.Status == "WorkingOn")
            {
                if(WorkingOnListBox.Items.Count <= 2)
                    SortPriority(task, WorkingOnListBox);
                else
                    MessageBox.Show("Working On Box Full");
            }
            if (task.Status == "Done")
            {
                SortPriority(task, DoneListBox);
            }
            EditButton.Enabled = false;
            DeleteButton.Enabled = false;
            ToDoListBox.Invalidate();
            WorkingOnListBox.Invalidate();
            DoneListBox.Invalidate();

        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            KabanTask task = _selectedItem;
            if (_selectedItem != null)
            {
                if (task.Status == "ToDo")
                {
                    ToDoListBox.Items.Remove(task);
                }
                if (task.Status == "WorkingOn")
                {
                    WorkingOnListBox.Items.Remove(task);
                }
                if (task.Status == "Done")
                {
                    DoneListBox.Items.Remove(task);
                }
                AddEdit addEdit = new AddEdit(_selectedItem);
                addEdit.ShowDialog();
                if (task.Status == "ToDo")
                {
                    if (ToDoListBox.Items.Count <= 14)
                    { 
                        SortPriority(task, ToDoListBox);
                        ToDoListBox.Invalidate();
                    }
                    else
                        MessageBox.Show("Working On Box Full"); 
                }
                if (task.Status == "WorkingOn")
                {
                    if (WorkingOnListBox.Items.Count <= 2)
                    {
                        SortPriority(task, WorkingOnListBox);
                        WorkingOnListBox.Invalidate();
                    }
                    else
                        MessageBox.Show("Working On Box Full");
                }
                if (task.Status == "Done")
                {
                    SortPriority(task, DoneListBox);

                }
                EditButton.Enabled = false;

            }
        }

        private void ToDoListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ToDoListBox.SelectedIndex != -1)
            {
                _selectedItem = (KabanTask)ToDoListBox.SelectedItem;
                WorkingOnListBox.ClearSelected();
                DoneListBox.ClearSelected();
            }
            if (_selectedItem != null)
            {
                EditButton.Enabled = true;
                DeleteButton.Enabled = true;
            }
        }

        private void WorkingOnListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (WorkingOnListBox.SelectedIndex != -1)
            {
                _selectedItem = (KabanTask)WorkingOnListBox.SelectedItem;
                ToDoListBox.ClearSelected();
                DoneListBox.ClearSelected();

                if (_selectedItem != null)
                {
                    EditButton.Enabled = true;
                    DeleteButton.Enabled = true;
                }
            }
        }

        private void DoneListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DoneListBox.SelectedIndex != -1)
            {
                _selectedItem = (KabanTask)DoneListBox.SelectedItem;
                ToDoListBox.ClearSelected();
                WorkingOnListBox.ClearSelected();
            }
            if (_selectedItem != null)
            {
                EditButton.Enabled = true;
                DeleteButton.Enabled = true;
            }
        }
        
        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (_selectedItem != null)
            {
                KabanTask task = _selectedItem;
                if (_selectedItem != null)
                {
                    if (task.Status == "ToDo")
                    {
                        ToDoListBox.Items.Remove(task);
                        ToDoListBox.Invalidate();

                    }
                    if (task.Status == "WorkingOn")
                    {
                        WorkingOnListBox.Items.Remove(task);
                        WorkingOnListBox.Invalidate();
                    }
                    if (task.Status == "Done")
                    {
                        DoneListBox.Items.Remove(task);
                        DoneListBox.Invalidate();
                    }
                }
                EditButton.Enabled = false;
                DeleteButton.Enabled = false;
            }
        }
        private void MainWindowForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveTasks();
        }

        private void SaveTasks()
        {
            List<string> lines = new List<string>();

            foreach (KabanTask task in ToDoListBox.Items)
                lines.Add(task.ConvertToSave());
            foreach (KabanTask task in WorkingOnListBox.Items)
                lines.Add(task.ConvertToSave());
            foreach (KabanTask task in DoneListBox.Items)
                lines.Add(task.ConvertToSave());

            File.WriteAllLines("GoalActivity.txt", lines);
        }
        private void MainWindowForm_Load(object sender, EventArgs e)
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
                    KabanTask task = new KabanTask(properties[0], properties[1], date, properties[3], int.Parse(properties[4]));
                    if (task.Status == "ToDo")
                        SortPriority(task, ToDoListBox);
                    else if (task.Status == "WorkingOn")
                        SortPriority(task, WorkingOnListBox);
                    else if (task.Status == "Done")
                        SortPriority(task, DoneListBox);
                    ToDoListBox.Invalidate();
                    WorkingOnListBox.Invalidate();
                    DoneListBox.Invalidate();

                }
            }
        }
        private void ChangeToRed(object sender, DrawItemEventArgs e) 
        {
            if (e.Index < 0) return;

            ListBox b = (ListBox)sender;
            KabanTask task = (KabanTask)b.Items[e.Index];

            Color textColor = Color.Black;

            if(task.DueDate < DateTime.Now)
                textColor = Color.Red;

            e.DrawBackground();
            TextRenderer.DrawText(
                e.Graphics,
                task.Name.ToString(),
                e.Font,
                e.Bounds,
                textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter
                );
            e.DrawFocusRectangle();
        }
        private void SortPriority(KabanTask task, ListBox listbox) 
        {
            KabanTask[] items = listbox.Items.Cast<KabanTask>().ToArray();
            if (items.Count() == 0) 
                listbox.Items.Add(task);
            else
            {
                for (int i = 0; i < items.Count(); i++)
                {
                    if (task.Priority < items[i].Priority)
                    {
                        listbox.Items.Insert(i, task);
                        return;
                    }
                    else if (i == items.Count() - 1)
                    {
                        listbox.Items.Add(task);
                        return;
                    }
                }
            }
        }
    }
}
