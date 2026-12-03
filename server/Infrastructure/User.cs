using LinqToDB.Mapping;

namespace Infrastructure;

public class User
{
    [PrimaryKey] public string UserID { get; set; }
    public string UserName { get; set; }
    public string UserEmail { get; set; }
    public string UserPassword { get; set; }
    
    public string Account5ID { get; set; }
    
    [Association(ThisKey = nameof(Account5ID), OtherKey = nameof(Account5Week.AccountID))]
    public Account5Week Account5Week { get; set; }

}

