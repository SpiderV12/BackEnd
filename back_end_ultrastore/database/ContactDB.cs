using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : IdentityDbContext<User, IdentityRole, string>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    public DbSet<UserDatil> UserDatils { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductDetails> ProductDetails { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<CategoryAttribute> CategoryAttributes { get; set; }
    public DbSet<AttributeValue> AttributeValues { get; set; }
    public DbSet<ProductThing> ProductThing { get; set; }
    public DbSet<CommentProducr> CommentProducr { get; set; }
    public DbSet<WishList> WishList { get; set; }
    public DbSet<SuggestionsIDeaUser> SuggestionsIDeaUser { get; set; }

public DbSet<SuggestionsProductUser> SuggestionsProductUser { get; set; }
public DbSet<CartUser> CartUser { get; set; }
public DbSet<Orders> Orders { get; set; }
public DbSet<OrderItem> OrderItem { get; set; }

public DbSet<Address> Address { get; set; }

}



