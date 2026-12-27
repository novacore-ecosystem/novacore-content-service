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
        /// <summary>Create</summary>
        public const string Create = "content-service:types:create";
        /// <summary>Change</summary>
        public const string Update = "content-service:types:update";
    }

    public static class Taxonomy
    {
        /// <summary>Read categories and tags</summary>
        public const string View = "content-service:taxonomies:view";
        /// <summary>Create</summary>
        public const string Create = "content-service:taxonomies:create";
        /// <summary>Change</summary>
        public const string Update = "content-service:taxonomies:update";
        /// <summary>Delete</summary>
        public const string Delete = "content-service:taxonomies:delete";
    }

    public static class Content
    {
        /// <summary>Read content in any state</summary>
        public const string View = "content-service:contents:view";
        /// <summary>Create</summary>
        public const string Create = "content-service:contents:create";
        /// <summary>Change</summary>
        public const string Update = "content-service:contents:update";
        /// <summary>Delete</summary>
        public const string Delete = "content-service:contents:delete";
        /// <summary>Archive and restore</summary>
        public const string Archive = "content-service:contents:archive";
        /// <summary>Submit for review</summary>
        public const string Submit = "content-service:contents:submit";
        /// <summary>Review, publish, schedule and unpublish content</summary>
        public const string Publish = "content-service:contents:publish";
    }

    public static class DeadLetter
    {
        /// <summary>Read events that kept failing</summary>
        public const string View = "content-service:dead-letters:view";
        /// <summary>Run failed events again</summary>
        public const string Retry = "content-service:dead-letters:retry";
    }
}
