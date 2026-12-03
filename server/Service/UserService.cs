using System.ComponentModel.DataAnnotations;
using Infrastructure;
using LinqToDB;
using Facet;

namespace Service;

public class UserService(MyDatabaseConnection db)
{
    public List<User> GetUsers()
    {
        
        return db.Users
            .LoadWith(u => u.Account5Week)
            .ToList();
    }
    
}