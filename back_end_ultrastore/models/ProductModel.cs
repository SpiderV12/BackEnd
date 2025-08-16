using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Product
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)] 
    public int Id { get; set; }
    public string NameProduct { get; set; }

    public string Description { get; set; }

    public int Price { get; set; }

    public int Count { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; }

    public virtual ProductDetails ProductDetails { get; set; }

    public virtual List<AttributeValue> AttributeValues { get; set; }

    public virtual ProductThing ProductThing { get; set; }
    
        public virtual List<WishList> WishLists { get; set; }
 
}
public class ProductThing
{
    [Key]
    public int IdProduct { get; set; }

    public string ImageURL { get; set; }


    [ForeignKey(nameof(IdProduct))]
    public virtual Product Product { get; set; }  
 
}

public class ProductDetails
{
    [Key, ForeignKey("Product")]
    public int ProductId { get; set; }

    public virtual Product Product { get; set; }

    public string Brand { get; set; }

    public int CategoryId { get; set; }

    [ForeignKey("CategoryId")]
    public virtual  Category Category { get; set; }
}

public class Category
{
    [Key]
[DatabaseGenerated(DatabaseGeneratedOption.Identity)]

    public int Id { get; set; }

    public string NameCategory { get; set; }

    public virtual  List<CategoryAttribute> Attributes { get; set; }
}

public class CategoryAttribute
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)] 
    public int Id { get; set; } 

    public string Key { get; set; }

    public int CategoryId { get; set; }

    [ForeignKey("CategoryId")]
    public virtual Category Category { get; set; }
}

public class AttributeValue
{
    [Key]
       [DatabaseGenerated(DatabaseGeneratedOption.Identity)] 
 
    public int Id { get; set; } 

    public int CategoryAttributeId { get; set; }

    [ForeignKey("CategoryAttributeId")]
    public virtual CategoryAttribute CategoryAttribute { get; set; }

    public int ProductId { get; set; }

    [ForeignKey("ProductId")]
    public virtual Product Product { get; set; }

    public string Value { get; set; }
}
public class CommentProducr
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int IdComment { get; set; }
    public int IdProduct { get; set; }
    public string title { get; set; }
    public string body { get; set; }
    [ForeignKey("IdProduct")]     
    public  virtual  Product Product { get; set; }

} 