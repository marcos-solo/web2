using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using web2.Models;
using web2.Services;

namespace web2.Pages
{
    public class IndexModel : PageModel
    {
        private readonly TodoService _todoService;

        public IndexModel(TodoService todoService)
        {
            _todoService = todoService;
        }

        public List<TodoItem> Items { get; set; } = new();

        // Current filter: "all", "active", or "done"
        public string Filter { get; set; } = "all";

        // Items after applying the current filter
        public List<TodoItem> FilteredItems =>
            Filter switch
            {
                "active" => Items.Where(i => !i.IsDone).ToList(),
                "done" => Items.Where(i => i.IsDone).ToList(),
                _ => Items
            };

        public void OnGet(string? filter)
        {
            Filter = (filter ?? "all").ToLowerInvariant();
            if (Filter is not ("all" or "active" or "done"))
                Filter = "all";

            Items = _todoService.GetAll();
        }

        public IActionResult OnPostAdd(string title)
        {
            _todoService.Add(title);
            return RedirectToPage();
        }

        public IActionResult OnPostToggle(int id)
        {
            _todoService.Toggle(id);
            return RedirectToPage();
        }

        public IActionResult OnPostDelete(int id)
        {
            _todoService.Delete(id);
            return RedirectToPage();
        }
    }
}