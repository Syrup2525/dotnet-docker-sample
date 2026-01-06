namespace MyApi.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/users")]
public class UsersController : ControllerBase
{
    private readonly IUserService _svc;
    public UsersController(IUserService svc) => _svc = svc;

    [HttpGet]
    [Authorize]
    [RequireScope("users.read")]
    public ActionResult<IEnumerable<User>> List() => Ok(_svc.List());

    [HttpGet("{id:guid}")]
    [Authorize]
    [RequireScope("users.read")]
    public ActionResult<User> Get(Guid id)
    {
        var user = _svc.Get(id);
        return user is null ? NotFound() : Ok(user);
    }

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    [RequireScope("users.write")]
    public ActionResult<User> Create([FromBody] CreateUserRequest req)
    {
        var user = _svc.Create(req.Name, req.Email);
        return CreatedAtAction(nameof(Get), new { id = user.Id, version = "1" }, user);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = "AdminOnly")]
    [RequireScope("users.write")]
    public ActionResult<User> Update(Guid id, [FromBody] UpdateUserRequest req)
    {
        var updated = _svc.Update(id, req.Name, req.Email);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "AdminOnly")]
    [RequireScope("users.write")]
    public IActionResult Delete(Guid id)
    {
        var ok = _svc.Delete(id);
        return ok ? NoContent() : NotFound();
    }
}
