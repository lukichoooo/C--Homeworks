using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[Route("Home")]
public class HomeController : Controller
{
    [Route("Hello")]
    public string Hello() => "Hewoooo :3";
}
