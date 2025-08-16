using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

public class UserDatil {
    [Key ,ForeignKey(nameof(User))]
    public string id { get; set; }
    public int age { get; set; }

    public string Country { get; set; }

    public virtual User User { get; set; }
}



public class User : IdentityUser
{
    public virtual UserDatil userDatil { get; set; }

    public virtual List<WishList> WishLists { get; set; }

    public virtual List<Orders> Orders { get; set; }
    
    public virtual List<Address> Addresses { get; set; }
}   

