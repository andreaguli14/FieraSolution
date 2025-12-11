using Fiera.Application.DTOs;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using static Emgu.CV.XFeatures2D.BEBLID;


namespace Fiera.Application.Validators
{
  public class CreateStandValidator : AbstractValidator<CreateStandDto>
  {
    public CreateStandValidator()
    {
      RuleFor(x => x.Nome)
          .NotEmpty().WithMessage("Il nome è obbligatorio")
          .MaximumLength(200).WithMessage("Il nome non può superare 200 caratteri");

      RuleFor(x => x.Dimensioni)
          .NotEmpty().WithMessage("Le dimensioni sono obbligatorie")
          .Matches(@"^\d+x\d+$")
          .WithMessage("Le dimensioni devono essere nel formato NxN (es: 3x3, 4x6)");

      RuleFor(x => x.PadiglioneId)
          .NotEmpty().WithMessage("Il padiglione è obbligatorio");

      RuleFor(x => x.SettoreId)
          .NotEmpty().WithMessage("Il settore è obbligatorio");

      RuleFor(x => x.Immagine)
         .Must(BeValidImage).When(x => x.Immagine != null)
         .WithMessage("Il file deve essere un'immagine valida (jpg, jpeg, png, gif)")
         .Must(BeValidSize).When(x => x.Immagine != null)
         .WithMessage("L'immagine non può superare 5MB");

      RuleFor(x => x.AssegnatoA)
          .MaximumLength(300).When(x => !string.IsNullOrEmpty(x.AssegnatoA))
          .WithMessage("AssegnatoA non può superare 300 caratteri");

      RuleFor(x => x.Descrizione)
          .MaximumLength(5000).When(x => !string.IsNullOrEmpty(x.Descrizione))
          .WithMessage("La descrizione non può superare 5000 caratteri");

      RuleFor(x => x.Tags)
        .Must(x => x == null || x.Count <= 20)
        .WithMessage("Non puoi inserire più di 20 tags");
    }

    private bool BeValidImage(IFormFile? file)
    {
      if (file == null) return true;
      var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
      var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
      return allowedExtensions.Contains(extension);
    }

    private bool BeValidSize(IFormFile? file)
    {
      if (file == null) return true;
      return file.Length <= 5 * 1024 * 1024;
    }
  }

}
