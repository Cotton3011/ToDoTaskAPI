using FluentValidation;
using ToDoTaskAPI.Dtos.Requests;

namespace ToDoTaskAPI.Validators;

/// <summary>
/// Todo 作成のバリデーションルール
/// </summary>
public class CreateTodoRequestValidator : AbstractValidator<CreateTodoRequest>
{
    public CreateTodoRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("タイトルは必須です。")
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .MaximumLength(2000)
            .When(x => x.Description != null);
    }
}
