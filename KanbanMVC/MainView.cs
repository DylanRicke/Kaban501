using KanbanMVC;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KanbanForms
{
    public partial class MainView : Form
    {
        private KanbanTaskModel? _selectedItem = new();
        public TaskNewDel NewTask;
        public TaskDeleteDel DeleteTask;
        public SaveDel Save;
        public LoadDel LoadUp;
        public TaskEditDel EditTask;
        public MainView()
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
            AddEditView addEdit = new AddEditView(_selectedItem);
            addEdit.ShowDialog();
            NewTask(_selectedItem);
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            EditTask(_selectedItem);
            EditButton.Enabled = false;
        }

        private void ToDoListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ToDoListBox.SelectedIndex != -1)
            {
                _selectedItem = (KanbanTaskModel)ToDoListBox.SelectedItem;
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
                _selectedItem = (KanbanTaskModel)WorkingOnListBox.SelectedItem;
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
                _selectedItem = (KanbanTaskModel)DoneListBox.SelectedItem;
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
                DeleteTask(_selectedItem);
                EditButton.Enabled = false;
                DeleteButton.Enabled = false;
        }
        private void MainWindowForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Save();
        }
        private void MainWindowForm_Load(object sender, EventArgs e)
        {
            LoadUp();
        }
        private void ChangeToRed(object sender, DrawItemEventArgs e) 
        {
            if (e.Index < 0) return;

            ListBox b = (ListBox)sender;
            KanbanTaskModel task = (KanbanTaskModel)b.Items[e.Index];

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
        public void RefreshView(List<KanbanTaskModel> toDo, List<KanbanTaskModel> workingOn, List<KanbanTaskModel> done) 
        {
            {
                ToDoListBox.Items.Clear();
                WorkingOnListBox.Items.Clear();
                DoneListBox.Items.Clear();

                foreach (KanbanTaskModel task in toDo)
                    ToDoListBox.Items.Add(task);

                foreach (KanbanTaskModel task in workingOn)
                    WorkingOnListBox.Items.Add(task);

                foreach (KanbanTaskModel task in done)
                    DoneListBox.Items.Add(task);
            }
        }
    }
}
