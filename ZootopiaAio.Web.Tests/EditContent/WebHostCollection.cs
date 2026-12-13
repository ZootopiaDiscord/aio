namespace ZootopiaAio.Web.Tests.EditContent;

/// <summary>
/// Every test class that uses <see cref="WebHostFixture" />. FastEndpoints resolves handlers through one static
/// service provider, so two hosts running at once would send each other's commands and events.
/// </summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class WebHostCollection
{
    public const string Name = "WebHost";
}
