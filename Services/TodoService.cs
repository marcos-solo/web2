using web2.Data;
using web2.Models;

namespace web2.Services
{
    public class TodoService
    {
        private readonly TodoDbContext _db;

        public TodoService(TodoDbContext db)
        {
            _db = db;
        }

        public List<TodoItem> GetAll() =>
            _db.TodoItems.OrderBy(i => i.CreatedAt).ToList();

        public void Add(string title)
        {
            if (string.IsNullOrWhiteSpace(title)) return;
            _db.TodoItems.Add(new TodoItem { Title = title.Trim() });
            _db.SaveChanges();
        }

        public void Toggle(int id)
        {
            var item = _db.TodoItems.Find(id);
            if (item != null)
            {
                item.IsDone = !item.IsDone;
                _db.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var item = _db.TodoItems.Find(id);
            if (item != null)
            {
                _db.TodoItems.Remove(item);
                _db.SaveChanges();
            }
        }
    }
}