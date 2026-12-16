namespace ZootopiaAio.App.Authentication;

/// <summary>
/// Track whether the session expired and the app is on its way to sign-in.
/// </summary>
internal sealed class SessionExpiry
{
    /// <summary>True once a request was answered with 401.</summary>
    public bool IsExpired { get; private set; }

    /// <summary>Raised once, when the session is first found expired.</summary>
    public event Action? Expired;

    /// <summary>Mark the session expired and notify listeners.</summary>
    public void MarkExpired()
    {
        if (IsExpired)
        {
            return;
        }

        IsExpired = true;
        Expired?.Invoke();
    }
}
