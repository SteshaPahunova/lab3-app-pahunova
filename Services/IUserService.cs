public interface IUserService
{
    Task<List<User>> GetFormattedUsersAsync();
}
