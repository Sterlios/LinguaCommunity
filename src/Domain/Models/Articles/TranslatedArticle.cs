using LinguaCommunity.Domain.Models.Support;

namespace LinguaCommunity.Domain.Models.Articles;

public record struct TranslatedArticleId(Guid Id);

public class TranslatedArticle
{
    private TranslatedArticle() { }

    public TranslatedArticle(ArticleId articleId, int sourceVersion, LanguageId languageId)
    {
        ArticleId = articleId;
        SourceVersion = sourceVersion;
        LanguageId = languageId;
    }

    public TranslatedArticleId Id { get; } = new TranslatedArticleId(Guid.CreateVersion7());
    public ArticleId ArticleId { get; }
    public int SourceVersion { get; }
    public LanguageId LanguageId { get; }
    public string Title { get; private set; } = null!;
    public string Content { get; private set; } = null!;
    public int Version { get; private set; } = 1;
    public DateTime? UpdatedAt { get; private set; }
}