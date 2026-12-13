using FluentValidation;
using ZootopiaAio.Web.Client;

namespace ZootopiaAio.Web.Features.EditContent;

internal static class ContentMarkupValidation
{
    extension<T>(IRuleBuilder<T, string> rule)
    {
        /// <summary>
        /// Reject text with any tag other than the ones <see cref="ContentMarkup" /> expands. The landing page would
        /// show such a tag as text, so the mod gets a clear error instead.
        /// </summary>
        public IRuleBuilderOptionsConditions<T, string> OnlyAllowedTags()
        {
            return rule.Custom((text, context) =>
            {
                // A missing text is reported by the rule's own NotEmpty or NotNull check.
                if (text is null)
                {
                    return;
                }

                var disallowed = ContentMarkup.FindDisallowedTags(text);

                if (disallowed.Count > 0)
                {
                    context.AddFailure(
                        $"Contains tags that are not allowed: {string.Join(", ", disallowed)}. Only <channel>…</>, <command>…</> and <u>…</u> are allowed.");
                }
            });
        }

        /// <summary>
        /// Reject text with any tag or line break, for fields the landing page shows as plain text. Such a tag would
        /// show as text and a line break as a space, so the mod gets a clear error instead.
        /// </summary>
        public IRuleBuilderOptionsConditions<T, string> PlainText()
        {
            return rule.Custom((text, context) =>
            {
                // A missing text is reported by the rule's own NotEmpty or NotNull check.
                if (text is null)
                {
                    return;
                }

                var tags = ContentMarkup.FindTags(text);

                if (tags.Count > 0)
                {
                    context.AddFailure($"Contains tags, which are not allowed here: {string.Join(", ", tags)}.");
                }

                if (ContentMarkup.HasLineBreak(text))
                {
                    context.AddFailure("Contains line breaks, which are not allowed here. Write it on one line.");
                }
            });
        }
    }
}
