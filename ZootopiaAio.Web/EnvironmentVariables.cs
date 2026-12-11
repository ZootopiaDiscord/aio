namespace ZootopiaAio.Web;

internal static class EnvironmentVariables
{
    /// <summary>
    /// Discord invite link the join button points to.
    /// </summary>
    public const string InviteUrl = "INVITE_URL";

    /// <summary>
    /// ID of the Discord server the channel links point to.
    /// </summary>
    public const string ServerId = "DISCORD_SERVER_ID";

    /// <summary>
    /// Connection string of the Postgres database that holds the site content.
    /// </summary>
    public const string PostgresConnection = "POSTGRES_CONNECTION";
}