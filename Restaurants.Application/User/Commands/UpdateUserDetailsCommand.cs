using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.User.Commands;

public record UpdateUserDetailsCommand(DateOnly? DateOfBirth, string? Nationality) : IRequest;

