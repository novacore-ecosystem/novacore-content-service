namespace NovaCore.Content.Application.Common.Permissions;

/// <summary>
/// Permission keys of this service
/// </summary>
public static class ContentPermissions
{
    public static class ContentType
    {
        /// <summary>Read content types</summary>
        public const string View = "content-service:types:view";
        /// <summary>Change content types and their fields</summary>
        public const string Manage = "content-service:types:manage";
    }

    public static class Taxonomy
    {
        /// <summary>Read categories and tags</summary>
        public const string View = "content-service:taxonomies:view";
        /// <summary>Change categories and tags</summary>
        public const string Manage = "content-service:taxonomies:manage";
    }

    public static class Content
    {
        /// <summary>Read content in any state</summary>
        public const string View = "content-service:contents:view";
        /// <summary>Write, classify, archive and delete content</summary>
        public const string Manage = "content-service:contents:manage";
        /// <summary>Review, publish, schedule and unpublish content</summary>
        public const string Publish = "content-service:contents:publish";
    }

    public static class DeadLetter
    {
        /// <summary>Read events that kept failing</summary>
        public const string View = "content-service:dead-letters:view";
        /// <summary>Run failed events again</summary>
        public const string Manage = "content-service:dead-letters:manage";
    }
}
