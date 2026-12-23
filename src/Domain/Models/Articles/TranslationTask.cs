using LinguaCommunity.Domain.Models.Support;

namespace LinguaCommunity.Domain.Models.Articles;

public record struct TranslationTaskId(Guid Id);

public class TranslationTask
{
    public TranslationTask(Article article, LanguageId languageId)
    {
        ArticleId = article.Id;
        SourceVersion = article.Version;
        LanguageId = languageId;
    }

    public TranslationTaskId Id { get; } = new TranslationTaskId(Guid.CreateVersion7());
    public ArticleId ArticleId { get; }
    public int SourceVersion { get; }
    public LanguageId LanguageId { get; }
    public TranslationStatus Status { get; private set; } = TranslationStatus.Pending;
    public TranslationPriority Priority { get; private set; } = TranslationPriority.Normal;
    public DateTime? CompletedAt { get; private set; }
    public int RetryCount { get; private set; } = 0;
    public DateTime? LockedUntil { get; private set; }
    public DateTime? NextTryAt { get; private set; }
    public string? ErrorMessage { get; private set; }
    public TranslatedArticleId? TranslationId { get; private set; }
}
