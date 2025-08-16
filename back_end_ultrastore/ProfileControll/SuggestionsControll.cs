using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("/api/[controller]")]
public class ProfileSuggestion : ControllerBase
{


    protected readonly ApplicationDbContext _applicationDbContext;

    public ProfileSuggestion(ApplicationDbContext applicationDbContext)
    {
        _applicationDbContext = applicationDbContext;
    }

    [HttpPost("AddUsersIdea")]
    public async Task<ActionResult> addIdeasUsers([FromBody] SuggestionsIDeaUserDTO suggestionsIDeaUserDTO)
    {
        try
        {
            var save = await _applicationDbContext.SuggestionsIDeaUser.AddAsync(new SuggestionsIDeaUser
            {
                TextOFIdea = suggestionsIDeaUserDTO.TextOFIdea
            });
            await _applicationDbContext.SaveChangesAsync();
            return Ok("Is save ");
        }
        catch
        {
            return BadRequest("Error");
        }

    }

 [HttpPost("AddProductSugg")]
    public async Task<ActionResult> addProducrsugg([FromBody] SuggestionsProductUser suggestionsProductUser)
    {
        try
        {
            var save = await _applicationDbContext.SuggestionsProductUser.AddAsync(new SuggestionsProductUser
            {
                name = suggestionsProductUser.name,
                Brand = suggestionsProductUser.Brand
            });
            await _applicationDbContext.SaveChangesAsync();
            return Ok("Is save ");
        }
        catch
        {
            return BadRequest("Error");
        }

    }




}