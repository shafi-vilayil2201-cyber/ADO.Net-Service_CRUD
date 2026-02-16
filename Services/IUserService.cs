using SampleAdo.Models;

namespace SampleAdo.Services
{
    public interface IUserService
    {
        string TestConnection();
        List <UserDto> GetUser();
        UserDto GetUserById(int Id);
        int AddUser(UserDto user);
        int UpdateUser(UserDto user);
        int DeleteUser(int id);
    } 
}