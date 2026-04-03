using System.ComponentModel.DataAnnotations;
using backend.Models;

public class Todo{
    [Key]
    public int id{get;set;}

    [Required]
    public string title{get;set;}
    [Required]
    public bool completed{get;set;}

    public int userId{get;set;}
    public UserModel user{get;set;}


}