using Microsoft.AspNetCore.Identity;

namespace TodoSignals_Backend.Models
{
    public class UserModel : IdentityUser
    {
        public string Name { get; set; } = string.Empty;
        public ICollection<TodoListModel> TodoLists { get; set; } = [];
    }
}
