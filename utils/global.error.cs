using Microsoft.AspNetCore.Mvc;

[Route("/error")]
public class GlobalError : ControllerBase
{
    public IActionResult HandleError()
    {
        return StatusCode(500, "Something went wrong");
    }

}
