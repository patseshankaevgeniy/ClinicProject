using Authorization.BLL.Models;
using Authorization.BLL.Services.Interfaces;
using Autorization.API.Constants;
using Autorization.API.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Autorization.API.Controllers;

[Route(RouteCostants.AuthRoute)]
[ApiController]
public class AuthController(IAuthService _authService) : ControllerBase
{
    [HttpPost(RouteCostants.SignUpRoute)]
    public async Task<ActionResult<AuthResultDto>> SignUpAsync(SignUpDto signUpDto)
    {
        var result = await _authService.SignUpAsync(new SignUpModel 
        {
            Email = signUpDto.Email,
            UserName = signUpDto.UserName,
            Password = signUpDto.Password
        });
        
        var authResultDto = new AuthResultDto
        {
            AccessToken = result.AccessToken
        };
        return Ok(authResultDto);
    }

    [AllowAnonymous]
    [HttpPost(RouteCostants.SignInRoute)]
    public async Task<ActionResult<AuthResultDto>> SignInAsync(SignInDto signInDto)
    {
        var result = await _authService.SignInAsync(new SignInModel
        {
            Email = signInDto.Email,
            Password = signInDto.Password
        });

        var authResultDto = new AuthResultDto
        {
            AccessToken = result.AccessToken
        };
        return Ok(authResultDto);
    }
}