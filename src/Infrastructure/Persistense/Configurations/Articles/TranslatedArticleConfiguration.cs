using LinguaCommunity.Domain.Models.Articles;
using LinguaCommunity.Domain.Models.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinguaCommunity.Infrastructure.Persistense.Configurations.Articles;

public class TranslatedArticleConfiguration: IEntityTypeConfiguration<TranslatedArticle>
{
    public void Configure(EntityTypeBuilder<TranslatedArticle> builder)
    {
        builder.ToTable("Articles", nameof(Schema.Translations));

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id)
            .HasConversion(
                id => id.Id,
                value => new TranslatedArticleId(value))
            .ValueGeneratedNever();

        builder.Property(a => a.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.HasOne<Language>()
            .WithMany()
            .HasForeignKey(a => a.LanguageId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Article>()
            .WithMany()
            .HasForeignKey(a => a.ArticleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(a => a.Version)
            .IsRequired();
    }
}
