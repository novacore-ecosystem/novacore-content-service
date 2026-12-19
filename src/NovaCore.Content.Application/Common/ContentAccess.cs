using NovaCore.BuildingBlock.Application.Abstractions.Authorization;
using NovaCore.Content.Application.Common.Permissions;

namespace NovaCore.Content.Application.Common;

public static class ContentAccess
{
    /// <summary>
    /// Lists the visibilities of published content the caller may read
    /// </summary>
    /// <param name="currentUser">Caller</param>
    /// <returns>A collection of visibilities</returns>
    public static IReadOnlyList<ContentVisibility> ReadableBy(
        ICurrentUserService currentUser)
    {
        if (!currentUser.IsAuthenticated())
            return [ContentVisibility.Public];

        var owned = currentUser.GetPermissions();
        if (PermissionExpression.IsGranted(owned, ContentPermissions.Content.View))
            return [
                ContentVisibility.Public,
                ContentVisibility.Authenticated,
                ContentVisibility.Internal,
            ];

        return [ContentVisibility.Public, ContentVisibility.Authenticated];
    }
}
