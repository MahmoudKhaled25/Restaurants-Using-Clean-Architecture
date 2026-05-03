using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.User.Commands;

public class UpdateUserDetailsCommandHandler(IUserStore<ApplicationUser> userStore) : IRequestHandler<UpdateUserDetailsCommand>
{
    private readonly IUserStore<ApplicationUser> _userStore = userStore;

    public async Task Handle(UpdateUserDetailsCommand request, CancellationToken cancellationToken)
    {

        throw new NotImplementedException();
    }
}
