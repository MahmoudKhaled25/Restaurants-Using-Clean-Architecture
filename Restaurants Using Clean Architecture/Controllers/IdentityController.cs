using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restaurants.Application.User.Commands;
using System.Security.Claims;

namespace Restaurants_Using_Clean_Architecture.Controllers;

[Route("api/[controller]")]
[ApiController]
public class IdentityController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    //[HttpPut("user")]
    //public async Task<IActionResult> UpdateUserDetails(UpdateUserDetailsCommand command)
    //{
        
    //}
}
