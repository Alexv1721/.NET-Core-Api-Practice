using System.ComponentModel.DataAnnotations;
namespace backend.Models
{
    public class UserModel
{
    [Key]
    [Required]
    public int id{get;set;}
    [Required]
    [MinLength(3)]
    public string username{get;set;}
    
    [Required]
    [EmailAddress]
    public string email{get;set;}

    [Required]
    [MinLength(8)]
    public string password{get;set;}

    public List<Todo> todos {get;set;}
}
}