using Microsoft.AspNetCore.Mvc;
using Sitko.Blockly.Data.Entities;
using Sitko.Blockly.Demo.Client.Data;
using Sitko.Blockly.Json;
using Sitko.Core.Blazor.Forms;

namespace Sitko.Blockly.Demo.Controllers;

[ApiController]
[Route("/api/Post")]
public class PostsController(IPostEditor postEditor) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Post>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var post = await postEditor.GetAsync(id, cancellationToken);
        return post is null ? NotFound() : new JsonResult(post, BlocklyJsonExtensions.BlocklyJsonOptions);
    }

    [HttpPost]
    public Task<FormSaveResult> AddAsync(Post post, CancellationToken cancellationToken) =>
        postEditor.AddAsync(post, cancellationToken);

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<FormSaveResult>> UpdateAsync(Guid id, Post post,
        CancellationToken cancellationToken)
    {
        if (id != post.Id)
        {
            return BadRequest();
        }

        return await postEditor.UpdateAsync(post, cancellationToken);
    }
}
