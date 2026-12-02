using System.ComponentModel.DataAnnotations;
using Infrastructure;
using LinqToDB;

namespace Service;

public class UserService(MyDatabaseConnection db)
{
    public List<User> GetUsers()
    {
       
        
        return db.Users.ToList();
    }
    
}