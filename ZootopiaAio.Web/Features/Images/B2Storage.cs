using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;

namespace ZootopiaAio.Web.Features.Images;

/// <summary>
/// Store images in the public Backblaze B2 bucket. Objects are never deleted.
/// </summary>
public sealed class B2Storage(IAmazonS3 s3, string bucket)
{
    // Keys are never reused, so an image can be cached for good.
    private const string CacheControl = "public, max-age=31536000, immutable";

    public static B2Storage Create(string endpoint, string bucket, string keyId, string applicationKey)
    {
        var config = new AmazonS3Config
        {
            ServiceURL = endpoint,

            RequestChecksumCalculation = RequestChecksumCalculation.WHEN_REQUIRED,
            ResponseChecksumValidation = ResponseChecksumValidation.WHEN_REQUIRED
        };

        return new B2Storage(new AmazonS3Client(new BasicAWSCredentials(keyId, applicationKey), config), bucket);
    }

    public async Task UploadAsync(string key, Stream content, string contentType, CancellationToken ct)
    {
        var request = new PutObjectRequest
        {
            BucketName = bucket,
            Key = key,
            InputStream = content,
            AutoCloseStream = false,
            ContentType = contentType
        };
        request.Headers.CacheControl = CacheControl;

        await s3.PutObjectAsync(request, ct);
    }
}
