using Karata.Trivia.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Karata.Trivia.Data;

public sealed class QuestionConfiguration : IEntityTypeConfiguration<Question>
{
    private QuestionConfiguration() { }

    public static readonly QuestionConfiguration Instance = new();

    public void Configure(EntityTypeBuilder<Question> builder)
    {
        builder
            .HasIndex(question => new { question.Id, TopicId = question.TopicId })
            .IsUnique();
        builder
            .HasMany(question => question.Choices)
            .WithOne(choice => choice.Question)
            .HasForeignKey(choice => choice.QuestionId)
            .OnDelete(DeleteBehavior.Restrict);
        builder
            .Property(question => question.Text)
            .HasMaxLength(1000);
    }
}
