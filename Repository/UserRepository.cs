using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
public class UserRepository:IUserRepository
{
    private readonly UserDBContext _context;
    public UserRepository(UserDBContext context)
    {
        _context=context;
    }

    public void save()
    {
        _context.SaveChanges();
    }
   public async Task<ActionResult<UserResponseDTO>> registerUser(UserModel user)
    {
      await _context.Users.AddAsync(user);
      save();
      return new UserResponseDTO
      {
          username=user.username,
          email=user.email
      };
      
    }
    public async Task<UserModel> FindUserByEmail(string email)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.email == email);
    }

}