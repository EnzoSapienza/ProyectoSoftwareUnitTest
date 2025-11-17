namespace Application.Interfaces
{
    public interface IJwtService
    {
        Guid GetUserIdFromToken();

        int GetRoleIdFromToken();
    }
}
