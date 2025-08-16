using System.Collections.Generic;
using System.Text.Json.Serialization;

public class AttributeValueadd
{
    [JsonPropertyName("Key")]
    public string Key { get; set; }

    [JsonPropertyName("Value")]
    public string Value { get; set; }
}

public class ProductDetailsadd
{
    [JsonPropertyName("Brand")]
    public string Brand { get; set; }
}

public class Categoryadd
{
    [JsonPropertyName("NameCategory")]
    public string NameCategory { get; set; }
}

public class Productadd
{
    [JsonPropertyName("NameProduct")]
    public string NameProduct { get; set; }

    [JsonPropertyName("Description")]
    public string Description { get; set; }

    [JsonPropertyName("Price")]
    public int Price { get; set; }

    [JsonPropertyName("ProductDetails")]
    public ProductDetailsadd ProductDetails { get; set; }

    [JsonPropertyName("Category")]
    public Categoryadd Category { get; set; }
     
         [JsonPropertyName("Count")]

    public int Count { get; set; }

    [JsonPropertyName("Attributes")]
    public List<AttributeValueadd> Attributes { get; set; }

    [JsonPropertyName("ImgeName")]
    public string ImgeName { get; set; }
}