using NovaCore.BuildingBlock.Application.Abstractions.Services;
using NovaCore.Content.Application.Common;
using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Domain.Contents.Enums;

namespace NovaCore.Content.UnitTests.Application;

public class ContentAccessTests
{
    [Fact]
    public void An_anonymous_caller_reads_public_content_only()
    {
        var currentUser = CreateUser(isAuthenticated: false);

        ContentAccess.ReadableBy(currentUser)
            .ShouldBe([ContentVisibility.Public]);
    }

    [Fact]
    public void A_signed_in_caller_does_not_read_internal_content()
    {
        var currentUser = CreateUser(isAuthenticated: true);

        ContentAccess.ReadableBy(currentUser)
            .ShouldNotContain(ContentVisibility.Internal);
    }

    [Theory]
    [InlineData(ContentPermissions.Content.View)]
    [InlineData("content-service:full")]
    public void A_caller_allowed_to_view_content_reads_internal_content(
        string permission)
    {
        var currentUser = CreateUser(
            isAuthenticated: true,
            permission);

        ContentAccess.ReadableBy(currentUser)
            .ShouldContain(ContentVisibility.Internal);
    }

    private static ICurrentUserService CreateUser(
        bool isAuthenticated,
        params string[] permissions)
    {
        var currentUser = Substitute.For<ICurrentUserService>();
        currentUser.IsAuthenticated().Returns(isAuthenticated);
        currentUser.GetPermissions().Returns(permissions.ToHashSet());

        return currentUser;
    }
}
