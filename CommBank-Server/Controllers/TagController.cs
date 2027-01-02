

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using CommBank.Services;
using CommBank.Models;

namespace CommBank.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class TagController : ControllerBase
{
    private readonly ITagsService _tagsService;

    public TagController(ITagsService tagsService) =>
        _tagsService = tagsService;

    // GET: api/Tag
    [HttpGet]
    public async Task<List<Tag>> Get() =>
        await _tagsService.GetAsync();

    // GET: api/Tag/{id}
    [HttpGet("{id:length(24)}")]
    public async Task<ActionResult<Tag>> Get(string id)
    {
        var tag = await _tagsService.GetAsync(id);

        if (tag == null)
            return NotFound("Tag not found.");

        return Ok(tag);
    }
}
