namespace NovaCore.Content.Infrastructure.Jobs;

public sealed class ContentJobSettings
{
    /// <summary>Configuration section name.</summary>
    public const string Section = "Jobs";

    /// <summary>Whether scheduled publishing and purging run.</summary>
    public bool Enabled { get; set; } = true;
    /// <summary>How long deleted content can be restored.</summary>
    public TimeSpan DeletedRetention { get; set; } = TimeSpan.FromDays(7);
    /// <summary>Most items purged per run.</summary>
    public int PurgeBatchSize { get; set; } = 100;
}
