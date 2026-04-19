using ToDoListApp.Models;

namespace ToDoListApp.ViewModels
{
    public class IndexVM
    {
        internal User? users;

        public List<ToDoTask> Tasks { get; set; }
        public Models.User User { get; set; }

        
    }
}
