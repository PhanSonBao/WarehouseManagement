using MediatR;
using Microsoft.AspNetCore.Mvc;
using WarehouseManagement.Application.Features.Authentication.Login;

namespace WarehouseManagement.API.Controllers.Authentication;

[ApiController]
[Route("api/[controller]")]
public class Login(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> CheckLogin(FormCollection collection)
    {
        string uid = collection["uid"]!;
        string pwd = collection["pwd"]!;

        var query = new LoginCommand(collection);

        if (query != null)
        {

        }

        return Ok();
    }
}
