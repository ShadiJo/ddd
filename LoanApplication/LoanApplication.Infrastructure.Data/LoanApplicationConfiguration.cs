using LoanApplication.Domain.Enums;
using LoanApplication.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LoanApplication.Infrastructure.Data;

public class LoanApplicationConfiguration : IEntityTypeConfiguration<LoanApplication.Domain.Entities.LoanApplication>
{
    public void Configure(
        EntityTypeBuilder<LoanApplication.Domain.Entities.LoanApplication> builder
    )
    {
        builder.ToTable("LoanApplications");

        // Domain events are in-memory only and are never stored.
        builder.Ignore(x => x.DomainEvents);

        // Primary Key
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasConversion(id => id.Id, value => new LoanApplicationId(value))
            .HasColumnName("Id")
            .ValueGeneratedNever();

        // Optimistic concurrency token from AggregateRoot
        builder.Property(x => x.Version)
            .IsConcurrencyToken();

        // BorrowerId (EmployeeId value object)
        builder.Property(x => x.BorrowerId)
            .HasConversion(id => id.Value, value => new EmployeeId(value))
            .HasColumnName("BorrowerId");

        // Status (enum as byte)
        builder.Property(x => x.Status)
            .HasConversion(
                status => (byte)status,
                value => (LoanApplicationStatus)value)
            .HasColumnName("Status")
            .IsRequired();

        // SubmittedAt
        builder.Property(x => x.SubmittedAt)
            .HasColumnName("SubmittedAt")
            .IsRequired();

        // DecidedBy (nullable EmployeeId)
        builder.Property(x => x.DecidedBy)
            .HasConversion(
                id => id.HasValue ? id.Value.Value : (Guid?)null,
                value => value.HasValue ? new EmployeeId(value.Value) : null)
            .HasColumnName("DecidedBy");

        // DecidedAt (nullable)
        builder.Property(x => x.DecidedAt)
            .HasColumnName("DecidedAt");

        // BorrowerRespondedAt (nullable)
        builder.Property(x => x.BorrowerRespondedAt)
            .HasColumnName("BorrowerRespondedAt");

        // ConditionalOfferExpiresAt (nullable)
        builder.Property(x => x.ConditionalOfferExpiresAt)
            .HasColumnName("ConditionalOfferExpiresAt");

        // RequestedTerms (Owned)
        builder.OwnsOne<LoanTerms>(
            x => x.RequestedTerms,
            requestedTerms =>
            {
                requestedTerms.Property(q => q.Amount)
                    .HasConversion(
                        amount => amount.Value.Amount,
                        value => new LoanAmount(new Money(value)))
                    .HasColumnName("RequestedAmount")
                    .HasPrecision(18, 2)
                    .IsRequired();

                requestedTerms.Property(q => q.Period)
                    .HasConversion(period => period.Months, value => new PaymentPeriod(value))
                    .HasColumnName("RequestedPeriodMonths")
                    .IsRequired();

                requestedTerms.Property(q => q.Rate)
                    .HasConversion(rate => rate.Percent, value => new InterestRate(value))
                    .HasColumnName("RequestedInterestRate")
                    .HasPrecision(5, 2)
                    .IsRequired();
            });

        // ProposedTerms (Owned, nullable)
        builder.OwnsOne<LoanTerms>(
            x => x.ProposedTerms,
            proposedTerms =>
            {
                proposedTerms.Property(q => q.Amount)
                    .HasConversion(
                        amount => amount.Value.Amount,
                        value => new LoanAmount(new Money(value)))
                    .HasColumnName("ProposedAmount")
                    .HasPrecision(18, 2);

                proposedTerms.Property(q => q.Period)
                    .HasConversion(period => period.Months, value => new PaymentPeriod(value))
                    .HasColumnName("ProposedPeriodMonths");

                proposedTerms.Property(q => q.Rate)
                    .HasConversion(rate => rate.Percent, value => new InterestRate(value))
                    .HasColumnName("ProposedInterestRate")
                    .HasPrecision(5, 2);
            });

        // Guarantors (OwnedMany) - use explicit type in lambda like original
        builder.OwnsMany<Guarantor>(
            x => x.Guarantors,
            (OwnedNavigationBuilder<LoanApplication.Domain.Entities.LoanApplication, Guarantor> guarantor) =>
            {
                guarantor.ToTable("LoanApplicationGuarantors");

                guarantor.WithOwner()
                    .HasForeignKey("LoanApplicationId");

                guarantor.Property<int>("Id")
                    .ValueGeneratedOnAdd();
                guarantor.HasKey("Id");

                guarantor.Property(g => g.NationalId)
                    .HasConversion(nc => nc.Value, value => new NationalCode(value))
                    .HasColumnName("NationalCode")
                    .HasMaxLength(10)
                    .IsRequired();

                guarantor.Property(g => g.FullName)
                    .HasColumnName("FullName")
                    .HasMaxLength(200)
                    .IsRequired();

                guarantor.Property(g => g.PhoneNumber)
                    .HasConversion(pn => pn.Value, value => new PhoneNumber(value))
                    .HasColumnName("PhoneNumber")
                    .HasMaxLength(11)
                    .IsRequired();

                guarantor.Property(g => g.EmployeeId)
                    .HasConversion(
                        id => id.HasValue ? id.Value.Value : (Guid?)null,
                        value => value.HasValue ? new EmployeeId(value.Value) : null)
                    .HasColumnName("EmployeeId");
            });

        // Guarantors is exposed as a read-only list, so EF must fill the private _guarantors field.
        builder.Navigation(x => x.Guarantors).UsePropertyAccessMode(PropertyAccessMode.Field);

        // Indexes for common queries
        builder.HasIndex(x => x.BorrowerId)
            .HasDatabaseName("IX_LoanApplications_BorrowerId");

        builder.HasIndex(x => x.Status)
            .HasDatabaseName("IX_LoanApplications_Status");

        builder.HasIndex(x => x.SubmittedAt)
            .HasDatabaseName("IX_LoanApplications_SubmittedAt");
    }
}