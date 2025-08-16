

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.VisualBasic;
public class CartUser
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)] 
    public int Cartid { get; set; }

    public string UserId { get; set; }
    public int Productid { get; set; }

    [ForeignKey("UserId")]
    public virtual User User { get; set; }

    [ForeignKey("Productid")]
    public virtual Product Product { get; set; }




    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


}