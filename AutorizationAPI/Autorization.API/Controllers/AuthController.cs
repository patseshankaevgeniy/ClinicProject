using Autorization.API.Constants;
using Autorization.API.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Autorization.API.Controllers;

[Route(RouteCostants.AuthRoute)]
[ApiController]
public class AuthController() : ControllerBase
{
    [HttpPost(RouteCostants.SignUpRoute)]
    public async Task<ActionResult> SignUpAsync(SignUpDto signUpDto)
    {

        return Ok();
    }

    [AllowAnonymous]
    [HttpPost(RouteCostants.SignInRoute)]
    public async Task<ActionResult> SignInAsync(SignInDto signInDto)
    {
        
        return Ok();
    }
}