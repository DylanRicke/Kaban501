using KanbanForms;

namespace KanbanMVC
{
    public delegate void TaskNewDel(KanbanTaskModel task);
    public delegate void TaskDeleteDel(KanbanTaskModel task);
    public delegate void SaveDel();
    public delegate void LoadDel();
    public delegate void TaskEditDel(KanbanTaskModel task);
    public delegate void RefreshViewDel(List<KanbanTaskModel> toDo, List<KanbanTaskModel> workingOn, List<KanbanTaskModel> done);
    class Program
    {
        static void Main(string[] args)
        {
            KanbanController controller = new KanbanController();
            MainView view = new MainView();
            controller.RefreshView = view.RefreshView;

            view.NewTask = controller.NewTask;
            view.DeleteTask = controller.DeleteTask;
            view.Save = controller.SaveModel;
            view.LoadUp = controller.LoadModel;   
            view.EditTask = controller.EditTask;
        }
    }
}