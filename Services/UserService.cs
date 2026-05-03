using Microsoft.EntityFrameworkCore;

public class UserService : IUserService
{
    private readonly AppDbContext _context;
    public UserService(AppDbContext context) => _context = context;

    public async Task<List<User>> GetFormattedUsersAsync()
    {
        return await _context.Users.OrderBy(u => u.Name).ToListAsync();
    }
}
