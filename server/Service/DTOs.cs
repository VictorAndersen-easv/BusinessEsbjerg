using Facet;
using Infrastructure;


[Facet(sourceType: typeof(User), exclude: nameof(User.Account5Week))]
public partial class UserDTO
{
    public Account5WeekDTO Account5Week { get; set; }
};


[Facet(sourceType:typeof(Account5Week), exclude: nameof(Account5Week.AccountUser))]
public partial class Account5WeekDTO;