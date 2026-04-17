namespace InstagramClone.Controllers;

[Route("Error")]
public class ErrorController : Controller
{
    [HttpGet("NotFound")]
    public IActionResult NotFoundPage()
    {
        Response.StatusCode = StatusCodes.Status404NotFound;
        return View("NotFound");
    }

    [HttpGet("UserNotFound")]
    public IActionResult UserNotFound(string? username)
    {
        ViewData["RequestedUser"] = username;
        Response.StatusCode = StatusCodes.Status404NotFound;
        return View();
    }
}
