using Microsoft.AspNetCore.Mvc;

namespace WorkoutTracker.Controllers;

[ApiController]
[Route("[controller]")]
public class HelloController : ControllerBase
{
    [HttpGet]
    public string SayHello()
    {
        return "Hello!";
    }

    [HttpGet("{name}/{age}")]
    public string HelloAnel(string name, int age, string color, int livingYear)
    {
        return $"Hello {name}! Are you {age}?\n Are you eyes {color}? Do you live here for {livingYear}?";
    }

}