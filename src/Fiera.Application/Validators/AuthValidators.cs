using Fiera.Application.DTOs;
using FluentValidation;


namespace Fiera.Application.Validators
{
  public class RegisterValidator : AbstractValidator<RegisterDto>
  {
    public RegisterValidator()
    {
      RuleFor(x => x.Email)
          .NotEmpty().WithMessage("L'email è obbligatoria")
          .EmailAddress().WithMessage("Email non valida")
          .MaximumLength(256);

      RuleFor(x => x.Password)
          .NotEmpty().WithMessage("La password è obbligatoria")
          .MinimumLength(8).WithMessage("La password deve essere di almeno 8 caratteri")
          .Matches(@"[A-Z]").WithMessage("La password deve contenere almeno una lettera maiuscola")
          .Matches(@"[a-z]").WithMessage("La password deve contenere almeno una lettera minuscola")
          .Matches(@"[0-9]").WithMessage("La password deve contenere almeno un numero")
          .Matches(@"[\W_]").WithMessage("La password deve contenere almeno un carattere speciale");

      RuleFor(x => x.ConfirmPassword)
          .Equal(x => x.Password).WithMessage("Le password non corrispondono");

      RuleFor(x => x.FirstName)
          .NotEmpty().WithMessage("Il nome è obbligatorio")
          .MaximumLength(100);

      RuleFor(x => x.LastName)
          .NotEmpty().WithMessage("Il cognome è obbligatorio")
          .MaximumLength(100);

      RuleFor(x => x.Role)
               .NotEmpty().WithMessage("Il ruolo è obbligatorio")
               .Must(x => x == "Admin" || x == "Supervisor")
               .WithMessage("Il ruolo deve essere Admin o Supervisor");
    }
  }

  public class LoginValidator : AbstractValidator<LoginDto>
  {
    public LoginValidator()
    {
      RuleFor(x => x.Email)
          .NotEmpty().WithMessage("L'email è obbligatoria")
          .EmailAddress().WithMessage("Email non valida");

      RuleFor(x => x.Password)
          .NotEmpty().WithMessage("La password è obbligatoria");
    }
  }

  public class ForgotPasswordValidator : AbstractValidator<ForgotPasswordDto>
  {
    public ForgotPasswordValidator()  
    {
      RuleFor(x => x.Email)
          .NotEmpty().WithMessage("L'email è obbligatoria")
          .EmailAddress().WithMessage("Email non valida");
    }
  }

  public class ResetPasswordValidator : AbstractValidator<ResetPasswordDto>
  {
    public ResetPasswordValidator()
    {
      RuleFor(x => x.Email)
          .NotEmpty().WithMessage("L'email è obbligatoria")
          .EmailAddress().WithMessage("Email non valida");

      RuleFor(x => x.Token)
          .NotEmpty().WithMessage("Il token è obbligatorio");

      RuleFor(x => x.NewPassword)
          .NotEmpty().WithMessage("La password è obbligatoria")
          .MinimumLength(8).WithMessage("La password deve essere di almeno 8 caratteri")
          .Matches(@"[A-Z]").WithMessage("Deve contenere almeno una lettera maiuscola")
          .Matches(@"[a-z]").WithMessage("Deve contenere almeno una lettera minuscola")
          .Matches(@"[0-9]").WithMessage("Deve contenere almeno un numero")
          .Matches(@"[\W_]").WithMessage("Deve contenere almeno un carattere speciale");
    }
  }

}
