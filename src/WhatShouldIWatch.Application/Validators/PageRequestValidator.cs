using FluentValidation;
using WhatShouldIWatch.Application.Common;

namespace WhatShouldIWatch.Application.Validators;

public sealed class PageRequestValidator : AbstractValidator<PageRequest>
{
    public PageRequestValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).LessThanOrEqualTo(500); // TMDB caps list pages at 500
        RuleFor(x => x.PageSize).InclusiveBetween(1, PageRequest.MaxPageSize);
    }
}
