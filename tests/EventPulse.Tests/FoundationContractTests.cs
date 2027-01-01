using System.ComponentModel.DataAnnotations;
using EventPulse.Application.Common;
using EventPulse.Application.Options;
using EventPulse.Domain.Exceptions;

namespace EventPulse.Tests;

public sealed class FoundationContractTests
{
    [Fact]
    public void DomainExceptions_ExposeExpectedHttpStatusCodes()
    {
        Assert.Equal(400, new BadRequestException("bad").StatusCode);
        Assert.Equal(401, new UnauthorizedException("unauth").StatusCode);
        Assert.Equal(403, new ForbiddenException("forbid").StatusCode);
        Assert.Equal(404, new NotFoundException("missing").StatusCode);
        Assert.Equal(409, new ConflictException("dup").StatusCode);
    }

    [Fact]
    public void JwtOptions_RejectsShortSecretKey()
    {
        var shortKeyOptions = new JwtOptions
        {
            Issuer = "EventPulse.Api",
            Audience = "EventPulse.Client",
            SecretKey = "too-short",
            ExpiryMinutes = 60
        };

        var results = new List<ValidationResult>();
        var valid = Validator.TryValidateObject(shortKeyOptions, new ValidationContext(shortKeyOptions), results, validateAllProperties: true);

        Assert.False(valid);
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(JwtOptions.SecretKey)));
    }

    [Fact]
    public void PagedResult_ComputesTotalPagesAndNavigationFlags()
    {
        var page = new PagedResult<string>(["a", "b"], Page: 2, PageSize: 2, TotalCount: 5);

        Assert.Equal(3, page.TotalPages);
        Assert.True(page.HasPreviousPage);
        Assert.True(page.HasNextPage);
    }
}
