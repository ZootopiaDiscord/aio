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

    /// <summary>
    /// S3 endpoint of the B2 region the image bucket is in.
    /// </summary>
    public const string S3Endpoint = "S3_ENDPOINT";

    /// <summary>
    /// Name of the public B2 bucket for uploaded images.
    /// </summary>
    public const string S3Bucket = "S3_BUCKET";

    /// <summary>
    /// ID of the B2 application key, limited to <see cref="S3Bucket" />.
    /// </summary>
    public const string S3KeyId = "S3_KEY_ID";

    /// <summary>
    /// B2 application key for <see cref="S3KeyId" />.
    /// </summary>
    public const string S3ApplicationKey = "S3_APPLICATION_KEY";

    /// <summary>
    /// Public URL of the image bucket. Image keys are appended to it.
    /// </summary>
    public const string ImagesBaseUrl = "IMAGES_BASE_URL";
}
