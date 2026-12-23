using LinguaCommunity.Application.Interfaces;
using LinguaCommunity.Domain.Models.Articles;

namespace LinguaCommunity.Infrastructure.Persistense.Repositories;

public class TranslationsRepository(ArticlesContext context): ITranslationRepository
{
    public void AddTranslation(TranslatedArticle translation) => 
        context.Translations.Add(translation);
}
