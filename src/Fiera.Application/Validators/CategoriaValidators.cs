using Fiera.Application.DTOs;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Emgu.CV.XFeatures2D.BEBLID;

namespace Fiera.Application.Validators
{
  public class CreateCategoriaValidator : AbstractValidator<CreateCategoriaDto>
  {
    public CreateCategoriaValidator()
    {
      RuleFor(x => x.Nome)
          .NotEmpty().WithMessage("Il nome è obbligatorio")
          .MaximumLength(200).WithMessage("Il nome non può superare 200 caratteri");

      RuleFor(x => x.Descrizione)
          .MaximumLength(2000).When(x => !string.IsNullOrEmpty(x.Descrizione))
          .WithMessage("La descrizione non può superare 2000 caratteri");

      RuleFor(x => x.Immagine)
          .Must(BeValidImage).When(x => x.Immagine != null)
          .WithMessage("Il file deve essere un'immagine valida (jpg, jpeg, png, gif)")
          .Must(BeValidSize).When(x => x.Immagine != null)
          .WithMessage("L'immagine non può superare 5MB");

      RuleFor(x => x.Tags)
      .Must(x => x == null || x.Count <= 20)
      .WithMessage("Non puoi inserire più di 20 tags");
    }

    private bool BeValidImage(IFormFile? file)
    {
      if (file == null) return true;
      var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
      var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
      return allowedExtensions.Contains(extension) && file.Length <= 5 * 1024 * 1024;
    }

    private bool BeValidSize(IFormFile? file)
    {
      if (file == null) return true;
      return file.Length <= 5 * 1024 * 1024;
    }
  }
}
