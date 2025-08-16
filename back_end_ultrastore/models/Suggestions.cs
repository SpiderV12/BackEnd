using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class SuggestionsIDeaUser
{
    [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

    public int Id { get; set; }




    public string TextOFIdea { get; set; }
}

public class SuggestionsProductUser
{
    [Key]
   [DatabaseGenerated(DatabaseGeneratedOption.Identity)] 

    public int Id { get; set; }

    public string name { get; set; }

    public string Brand { get; set; }
    



}
