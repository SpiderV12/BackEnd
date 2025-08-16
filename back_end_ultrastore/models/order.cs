using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Orders
{
    [Key]
    public string IdOrder { get; set; }

    public string IdUser { get; set; }
   
     [ForeignKey("IdUser")]
     public virtual  User User { get; set; }   

    public int AddressId { get; set; }

    [ForeignKey(nameof(AddressId))]
    public virtual Address Address { get; set; }

    public virtual List<OrderItem> OrderItems { get; set; }
}

public class OrderItem
{
    [Key]
    public int IdOrderIteam { get; set; } 

    public string IdOrder { get; set; }

    public int IdProduct { get; set; }

    [ForeignKey(nameof(IdOrder))]
    public virtual Orders Order { get; set; }

    [ForeignKey(nameof(IdProduct))]
    public virtual Product Product { get; set; }
}
public class Address
{
    [Key]
    public int AddressID { get; set; }
    public string IdUser { get; set; }

    [ForeignKey("IdUser")]
    public virtual User User { get; set; }   
    public string Phone { get; set; }
    public string AddressLine1 { get; set; }
    public string City { get; set; }
    public string State { get; set; }
    public string Country { get; set; }
    public string PostalCode { get; set; }



}