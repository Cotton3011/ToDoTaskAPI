using FluentValidation;
using ToDoTaskAPI.Dtos.Requests;

namespace ToDoTaskAPI.Validators;

/// <summary>
/// Todo 更新のバリデーションルール
/// </summary>
public class UpdateTodoRequestValidator : AbstractValidator<UpdateTodoRequest>
{
    public UpdateTodoRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("タイトルは必須です。")
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .MaximumLength(2000)
            .When(x => x.Description != null);
    }
}
