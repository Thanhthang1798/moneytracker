using FluentValidation;
using MediatR;
using MoneyKeeper.Application.Common.Interfaces;
using MoneyKeeper.Application.Features.Accounts.Models;
using MoneyKeeper.Domain.Entities;
using MoneyKeeper.Domain.Enums;

namespace MoneyKeeper.Application.Features.Accounts.Commands;

public sealed record CreateAccountCommand(Guid UserId, string Name, AccountType Type, string Currency, decimal InitialBalance, string Color, string Icon) : IRequest<AccountDto>;

public sealed class CreateAccountCommandValidator : AbstractValidator<CreateAccountCommand>
{
    public CreateAccountCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Currency).NotEmpty().Length(3);
        RuleFor(x => x.Color).NotEmpty().MaximumLength(32);
        RuleFor(x => x.Icon).NotEmpty().MaximumLength(64);
    }
}

public sealed class CreateAccountCommandHandler(IAccountRepository accounts, IUnitOfWork unitOfWork) : IRequestHandler<CreateAccountCommand, AccountDto>
{
    public async Task<AccountDto> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
    {
        var account = new Account(request.UserId, request.Name, request.Type, request.Currency, request.InitialBalance, request.Color, request.Icon);
        await accounts.AddAsync(account, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new AccountDto(account.Id, account.Name, account.Type, account.Currency, account.Balance, account.InitialBalance, account.Color, account.Icon, account.IsActive);
    }
}
