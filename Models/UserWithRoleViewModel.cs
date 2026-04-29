namespace Safe_Final_Project.Models
{
    public class UserWithRoleViewModel
    {
        public ApplicationUser User { get; set; } = default!;
        public string Role { get; set; } = string.Empty;
    }
}
