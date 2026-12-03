using LinqToDB.Mapping;

namespace Infrastructure;

public class Account5Week
{
    [PrimaryKey] 
    public string AccountID { get; set; }
    public string SumTotalDays { get; set; }

    [Association(ThisKey = nameof(AccountID), OtherKey = nameof(User.Account5ID))]
    public string AccountUser { get; set; }

}

