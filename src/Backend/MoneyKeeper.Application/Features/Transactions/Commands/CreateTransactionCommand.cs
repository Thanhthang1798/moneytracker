using FluentValidation;
using MediatR;
using MoneyKeeper.Application.Common.Interfaces;
using MoneyKeeper.Application.Features.Transactions.Models;
using MoneyKeeper.Domain.Entities;
using MoneyKeeper.Domain.Enums;

namespace MoneyKeeper.Application.Features.Transactions.Commands;

public sealed record CreateTransactionCommand(Guid UserId, TransactionType Type, decimal Amount, Guid AccountId, Guid? ToAccountId, Guid? CategoryId, DateOnly Date, string? Note, string? AttachmentUrl) : IRequest<TransactionDto>;

public sealed class CreateTransactionCommandValidator : AbstractValidator<CreateTransactionCommand>
{
    public CreateTransactionCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.AccountId).NotEmpty();
        RuleFor(x => x.Note).MaximumLength(500);
        RuleFor(x => x.ToAccountId).NotEmpty().When(x => x.Type == TransactionType.Transfer);
        RuleFor(x => x.CategoryId).NotEmpty().When(x => x.Type != TransactionType.Transfer);
    }
}

public sealed class CreateTransactionCommandHandler(
    IAccountRepository accounts,
    ITransactionRepository transactions,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateTransactionCommand, TransactionDto>
{
    public async Task<TransactionDto> Handle(CreateTransactionCommand request, CancellationToken cancellationToken)
    {
        var sourceAccount = await accounts.GetByIdForUserAsync(request.AccountId, request.UserId, cancellationToken)
            ?? throw new KeyNotFoundException("Account was not found.");

        if (request.Type == TransactionType.Income)
        {
            sourceAccount.Apply(request.Amount);
        }
        else
        {
            sourceAccount.Apply(-request.Amount);
        }

        if (request.Type == TransactionType.Transfer && request.ToAccountId.HasValue)
        {
            var destinationAccount = await accounts.GetByIdForUserAsync(request.ToAccountId.Value, request.UserId, cancellationToken)
                ?? throw new KeyNotFoundException("Destination account was not found.");
            destinationAccount.Apply(request.Amount);
        }

        var transaction = new Transaction(request.UserId, request.Type, request.Amount, request.AccountId, request.CategoryId, request.ToAccountId, request.Date, request.Note, request.AttachmentUrl);
        await transactions.AddAsync(transaction, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new TransactionDto(transaction.Id, transaction.Type, transaction.Amount, transaction.AccountId, transaction.ToAccountId, transaction.CategoryId, transaction.Date, transaction.Note, transaction.AttachmentUrl);
    }
}
