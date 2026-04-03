using backend.Models;
using Microsoft.AspNetCore.Mvc;

public interface IUserRepository
{
    Task<ActionResult<UserResponseDTO>>  registerUser([FromBody] UserModel user);
   Task<UserModel> FindUserByEmail(string email);
    void save();
}