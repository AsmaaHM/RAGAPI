using Microsoft.EntityFrameworkCore;
using RAGAPI.Models;

namespace RAGAPI.Data;

public sealed class ChatHistoryDbContext(DbContextOptions<ChatHistoryDbContext> options) : DbContext(options)
{
    public DbSet<ConversationEntity> Conversations => Set<ConversationEntity>();

    public DbSet<ChatMessageEntity> ChatMessages => Set<ChatMessageEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ConversationEntity>(entity =>
        {
            entity.ToTable("Conversations");
            entity.HasKey(conversation => conversation.ConversationId);
            entity.Property(conversation => conversation.ConversationId).HasMaxLength(64);
        });

        modelBuilder.Entity<ChatMessageEntity>(entity =>
        {
            entity.ToTable("ChatHistory");
            entity.HasKey(message => message.Id);
            entity.Property(message => message.Id).ValueGeneratedOnAdd();
            entity.Property(message => message.MessageJson).IsRequired();
            entity.Property(message => message.CreatedAtUtc)
                .HasDefaultValueSql("strftime('%Y-%m-%dT%H:%M:%fZ', 'now')")
                .ValueGeneratedOnAdd();
            entity.HasIndex(message => new
            {
                message.ConversationId,
                message.CreatedAtUtc,
                message.Id
            });
            entity.HasOne(message => message.Conversation)
                .WithMany(conversation => conversation.Messages)
                .HasForeignKey(message => message.ConversationId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
