namespace NovaCore.Content.Application.Common.Permissions;

/// <summary>
/// Permission keys of this service.
/// </summary>
public static class ContentPermissions
{
    public static class ContentType
    {
        /// <summary>Read content types.</summary>
        public const string View = "content-type:view";
        /// <summary>Change content types and their fields.</summary>
        public const string Manage = "content-type:manage";
    }

    public static class Taxonomy
    {
        /// <summary>Read categories and tags.</summary>
        public const string View = "content-taxonomy:view";
        /// <summary>Change categories and tags.</summary>
        public const string Manage = "content-taxonomy:manage";
    }

    public static class Content
    {
        /// <summary>Read content in any state.</summary>
        public const string View = "content:view";
        /// <summary>Write, classify, archive and delete content.</summary>
        public const string Manage = "content:manage";
        /// <summary>Review, publish, schedule and unpublish content.</summary>
        public const string Publish = "content:publish";
    }

    public static class DeadLetter
    {
        /// <summary>Read events that kept failing.</summary>
        public const string View = "content-dead-letter:view";
        /// <summary>Run failed events again.</summary>
        public const string Manage = "content-dead-letter:manage";
    }
}
