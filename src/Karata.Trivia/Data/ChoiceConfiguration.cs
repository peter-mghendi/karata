using Karata.Trivia.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Karata.Trivia.Data;

public sealed class ChoiceConfiguration : IEntityTypeConfiguration<Choice>
{
    private ChoiceConfiguration() { }

    public static readonly ChoiceConfiguration Instance = new();

    public void Configure(EntityTypeBuilder<Choice> builder)
    {
        builder
            .HasIndex(choice => new { choice.Id, choice.QuestionId })
            .IsUnique();
        builder
            .Property(choice => choice.Text)
            .HasMaxLength(1000);
    }
}
