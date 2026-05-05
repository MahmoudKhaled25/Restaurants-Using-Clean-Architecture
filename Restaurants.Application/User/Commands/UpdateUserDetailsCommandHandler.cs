using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.User.Commands;

public class UpdateUserDetailsCommandHandler(IUserStore<ApplicationUser> userStore,IUserContext userContext) : IRequestHandler<UpdateUserDetailsCommand>
{
    private readonly IUserStore<ApplicationUser> _userStore = userStore;
    private readonly IUserContext _userContext = userContext;

    public async Task Handle(UpdateUserDetailsCommand request, CancellationToken cancellationToken)
    {
        var user = _userContext.GetCurrentUser();

        var dbUser = await _userStore.FindByIdAsync(user!.Id, cancellationToken);

        if (dbUser is null)
            throw new InvalidOperationException();

        dbUser.BirthOfDate = request.DateOfBirth;
        dbUser.Nationality = request.Nationality;

        await _userStore.UpdateAsync(dbUser,cancellationToken);
        return;
    }
}
