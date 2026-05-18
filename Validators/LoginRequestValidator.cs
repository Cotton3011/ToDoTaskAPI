using FluentValidation;
using ToDoTaskAPI.Dtos.Requests;

namespace ToDoTaskAPI.Validators;

/// <summary>
/// ログインのバリデーションルール
/// </summary>
public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("メールアドレスは必須です。")
            .EmailAddress().WithMessage("有効なメールアドレス形式で入力してください。");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("パスワードは必須です。");
    }
}
