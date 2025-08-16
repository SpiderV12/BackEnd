class  attrkeyvalue
{
   public string Key { get; set; }
   public   string Value { get; set; }
}
class  dataqueue
{
  public  int IdProduct { get; set; }
  public  string NameProduct { get; set; }
   public string Description { get; set; }
   public int Price { get; set; }
   public int IdCategory { get; set; }
  public  string NameCategory { get; set; }

  public  string Brand { get; set; }

  public virtual  List<attrkeyvalue> attributes { get; set; }

  public  string    productImageURL  { get; set; }
    


}

