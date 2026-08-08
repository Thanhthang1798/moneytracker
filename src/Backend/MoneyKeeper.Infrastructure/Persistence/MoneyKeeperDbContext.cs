using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;
using System.Text;
using MoneyKeeper.Application.Common.Interfaces;
using MoneyKeeper.Domain.Common;
using MoneyKeeper.Domain.Entities;
using MoneyKeeper.Domain.Enums;

namespace MoneyKeeper.Infrastructure.Persistence;

public sealed class MoneyKeeperDbContext(DbContextOptions<MoneyKeeperDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Budget> Budgets => Set<Budget>();
    public DbSet<Debt> Debts => Set<Debt>();
    public DbSet<DebtPayment> DebtPayments => Set<DebtPayment>();
    public DbSet<SavingsGoal> SavingsGoals => Set<SavingsGoal>();
    public DbSet<SavingsAccount> SavingsAccounts => Set<SavingsAccount>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MoneyKeeperDbContext).Assembly);

        ConfigureUsers(modelBuilder);
        ConfigureAccounts(modelBuilder);
        ConfigureCategories(modelBuilder);
        ConfigureTransactions(modelBuilder);
        ConfigureBudgets(modelBuilder);
        ConfigureDebts(modelBuilder);
        ConfigureSavings(modelBuilder);
        SeedSystemCategories(modelBuilder);
        ApplySnakeCaseNames(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    { 
        foreach (var entry in ChangeTracker.Entries<AuditableEntity>().Where(x => x.State == EntityState.Modified))
        {
            var token = entry.Entity; 
            entry.Entity.MarkUpdated();
        }

        return base.SaveChangesAsync(cancellationToken);
    }

    private static void ConfigureUsers(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(builder =>
        {
            builder.ToTable("users");
            builder.HasKey(x => x.Id);
            builder.HasIndex(x => x.Email).IsUnique();
            builder.Property(x => x.Email).HasMaxLength(256).IsRequired();
            builder.Property(x => x.PasswordHash).HasMaxLength(200).IsRequired();
            builder.Property(x => x.FullName).HasMaxLength(160).IsRequired();
            builder.Property(x => x.AvatarUrl).HasMaxLength(500);
            builder.Property(x => x.PhoneNumber).HasMaxLength(32);
            builder.Metadata.FindNavigation(nameof(User.RefreshTokens))!.SetPropertyAccessMode(PropertyAccessMode.Field);

            builder.HasMany<RefreshToken>(nameof(User.RefreshTokens))
                .WithOne()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RefreshToken>(builder =>
        {
            builder.ToTable("refresh_tokens");
            builder.HasKey(x => x.Id);
            builder.HasIndex(x => new { x.UserId, x.ExpiresAt });
            builder.Property(x => x.TokenHash).HasMaxLength(200).IsRequired();
            builder.Property(x => x.CreatedByIp).HasMaxLength(64);
            builder.Property(x => x.RevokedByIp).HasMaxLength(64);
            builder.Property(x => x.ReplacedByTokenHash).HasMaxLength(200);
        });
    }

    private static void ConfigureAccounts(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(builder =>
        {
            builder.ToTable("accounts");
            builder.HasKey(x => x.Id);
            builder.HasIndex(x => new { x.UserId, x.IsActive });
            builder.Property(x => x.Name).HasMaxLength(120).IsRequired();
            builder.Property(x => x.Currency).HasMaxLength(3).IsRequired();
            builder.Property(x => x.Balance).HasPrecision(18, 2);
            builder.Property(x => x.InitialBalance).HasPrecision(18, 2);
            builder.Property(x => x.Color).HasMaxLength(32).IsRequired();
            builder.Property(x => x.Icon).HasMaxLength(64).IsRequired();
        });
    }

    private static void ConfigureCategories(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(builder =>
        {
            builder.ToTable("categories");
            builder.HasKey(x => x.Id);
            builder.HasIndex(x => new { x.UserId, x.Type });
            builder.Property(x => x.Name).HasMaxLength(120).IsRequired();
            builder.Property(x => x.Icon).HasMaxLength(64).IsRequired();
            builder.Property(x => x.Color).HasMaxLength(32).IsRequired();
        });
    }

    private static void ConfigureTransactions(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Transaction>(builder =>
        {
            builder.ToTable("transactions");
            builder.HasKey(x => x.Id);
            builder.HasIndex(x => new { x.UserId, x.Date });
            builder.HasIndex(x => new { x.UserId, x.CategoryId, x.Date });
            builder.HasIndex(x => new { x.AccountId, x.Date });
            builder.HasIndex(x => new { x.UserId, x.Type, x.Date });
            builder.Property(x => x.Amount).HasPrecision(18, 2);
            builder.Property(x => x.Note).HasMaxLength(500);
            builder.Property(x => x.AttachmentUrl).HasMaxLength(500);
            builder.ToTable(table => table.HasCheckConstraint("ck_transactions_amount_positive", "amount > 0"));
        });
    }

    private static void ConfigureBudgets(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Budget>(builder =>
        {
            builder.ToTable("budgets");
            builder.HasKey(x => x.Id);
            builder.HasIndex(x => new { x.UserId, x.CategoryId, x.Period, x.Year, x.Month }).IsUnique();
            builder.Property(x => x.Amount).HasPrecision(18, 2);
            builder.ToTable(table => table.HasCheckConstraint("ck_budgets_amount_positive", "amount > 0"));
        });
    }

    private static void ConfigureDebts(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Debt>(builder =>
        {
            builder.ToTable("debts");
            builder.HasKey(x => x.Id);
            builder.HasIndex(x => new { x.UserId, x.Status });
            builder.Property(x => x.PersonName).HasMaxLength(160).IsRequired();
            builder.Property(x => x.PersonPhone).HasMaxLength(32);
            builder.Property(x => x.Note).HasMaxLength(500);
            builder.Property(x => x.Amount).HasPrecision(18, 2);
            builder.Property(x => x.PaidAmount).HasPrecision(18, 2);
            builder.Property(x => x.InterestRate).HasPrecision(8, 6);
            builder.ToTable(table =>
            {
                table.HasCheckConstraint("ck_debts_amount_positive", "amount > 0");
                table.HasCheckConstraint("ck_debts_interest_rate_range", "interest_rate >= 0 AND interest_rate <= 1");
            });
        });

        modelBuilder.Entity<DebtPayment>(builder =>
        {
            builder.ToTable("debt_payments");
            builder.HasKey(x => x.Id);
            builder.HasIndex(x => new { x.DebtId, x.PaymentDate });
            builder.Property(x => x.Amount).HasPrecision(18, 2);
            builder.Property(x => x.Note).HasMaxLength(500);
            builder.ToTable(table => table.HasCheckConstraint("ck_debt_payments_amount_positive", "amount > 0"));
        });
    }

    private static void ConfigureSavings(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SavingsGoal>(builder =>
        {
            builder.ToTable("savings_goals");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).HasMaxLength(160).IsRequired();
            builder.Property(x => x.TargetAmount).HasPrecision(18, 2);
            builder.Property(x => x.CurrentAmount).HasPrecision(18, 2);
            builder.Property(x => x.Icon).HasMaxLength(64).IsRequired();
            builder.Property(x => x.Color).HasMaxLength(32).IsRequired();
        });

        modelBuilder.Entity<SavingsAccount>(builder =>
        {
            builder.ToTable("savings_accounts");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.BankName).HasMaxLength(160).IsRequired();
            builder.Property(x => x.AccountNumber).HasMaxLength(64);
            builder.Property(x => x.PrincipalAmount).HasPrecision(18, 2);
            builder.Property(x => x.InterestRate).HasPrecision(8, 6);
            builder.Property(x => x.Status).HasMaxLength(32).IsRequired();
        });
    }

    private static void SeedSystemCategories(ModelBuilder modelBuilder)
    {
        var now = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var categories = new[]
        {
            new { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Name = "Salary", Type = CategoryType.Income, Icon = "briefcase", Color = "#16a34a" },
            new { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Name = "Gift", Type = CategoryType.Income, Icon = "gift", Color = "#0ea5e9" },
            new { Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), Name = "Food", Type = CategoryType.Expense, Icon = "utensils", Color = "#f97316" },
            new { Id = Guid.Parse("44444444-4444-4444-4444-444444444444"), Name = "Transport", Type = CategoryType.Expense, Icon = "car", Color = "#6366f1" },
            new { Id = Guid.Parse("55555555-5555-5555-5555-555555555555"), Name = "Housing", Type = CategoryType.Expense, Icon = "home", Color = "#9333ea" }
        };

        modelBuilder.Entity<Category>().HasData(categories.Select(category => new
        {
            category.Id,
            UserId = (Guid?)null,
            category.Name,
            category.Type,
            ParentId = (Guid?)null,
            category.Icon,
            category.Color,
            IsSystem = true,
            CreatedAt = now,
            UpdatedAt = (DateTimeOffset?)null
        }));
    }

    private static void ApplySnakeCaseNames(ModelBuilder modelBuilder)
    {
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            entity.SetTableName(ToSnakeCase(entity.GetTableName()));

            foreach (var property in entity.GetProperties())
            {
                property.SetColumnName(ToSnakeCase(property.GetColumnName()));
            }

            foreach (var key in entity.GetKeys())
            {
                key.SetName(ToSnakeCase(key.GetName()));
            }

            foreach (var foreignKey in entity.GetForeignKeys())
            {
                foreignKey.SetConstraintName(ToSnakeCase(foreignKey.GetConstraintName()));
            }

            foreach (var index in entity.GetIndexes())
            {
                index.SetDatabaseName(ToSnakeCase(index.GetDatabaseName()));
            }
        }
    }

    private static string? ToSnakeCase(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        var builder = new StringBuilder(value.Length + 8);

        for (var i = 0; i < value.Length; i++)
        {
            var current = value[i];
            if (char.IsUpper(current))
            {
                if (i > 0 && value[i - 1] != '_' && !char.IsUpper(value[i - 1]))
                {
                    builder.Append('_');
                }

                builder.Append(char.ToLowerInvariant(current));
                continue;
            }

            builder.Append(current);
        }

        return builder.ToString();
    }
}
