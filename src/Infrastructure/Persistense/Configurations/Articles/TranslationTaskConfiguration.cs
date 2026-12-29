using LinguaCommunity.Domain.Models.Articles;
using LinguaCommunity.Domain.Models.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinguaCommunity.Infrastructure.Persistense.Configurations.Articles;

public class TranslationTaskConfiguration: IEntityTypeConfiguration<TranslationTask>
{
    public void Configure(EntityTypeBuilder<TranslationTask> builder)
    {
        builder.ToTable("Tasks", nameof(Schema.Translations));

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id)
            .HasConversion(
                id => id.Id,
                value => new TranslationTaskId(value))
            .ValueGeneratedNever();

        builder.HasOne<Language>()
            .WithMany()
            .HasForeignKey(a => a.LanguageId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(a => a.Priority)
            .IsRequired()
            .HasConversion(
                priority => priority.ToString(),
                value => Enum.Parse<TranslationPriority>(value))
            .HasDefaultValue(TranslationPriority.Normal);

        builder.Property(a => a.Status)
            .IsRequired()
            .HasConversion(
                status => status.ToString(),
                value => Enum.Parse<TranslationStatus>(value));

        builder.HasOne<Article>()
            .WithMany()
            .HasForeignKey(a => a.ArticleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<TranslatedArticle>()
            .WithOne()
            .HasForeignKey<TranslationTask>(t => t.TranslationId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
