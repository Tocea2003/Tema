using FluentValidation;
using Tema.DTOs;
using Tema.Models;
using Tema.Repositories;

namespace Tema.Validators
{
    public class CreateBonRequestValidator : AbstractValidator<CreateBonRequest>
    {
        private readonly IGhiseuRepository _ghiseuRepository;

        public CreateBonRequestValidator(IGhiseuRepository ghiseuRepository)
        {
            _ghiseuRepository = ghiseuRepository;

            RuleFor(x => x.IdGhiseu)
                .GreaterThan(0)
                .WithMessage("ID-ul ghiseului trebuie sa fie mai mare decat 0")
                .MustAsync(GhiseuExists)
                .WithMessage("Ghiseul specificat nu exista")
                .MustAsync(GhiseuIsActive)
                .WithMessage("Ghiseul specificat nu este activ");

            RuleFor(x => x.TipPersoana)
                .IsInEnum()
                .WithMessage("Tipul de persoana trebuie sa fie valid (1=Fizica, 2=Juridica)");
        }

        private async Task<bool> GhiseuExists(int ghiseuId, CancellationToken cancellationToken)
        {
            try
            {
                var ghiseu = await _ghiseuRepository.GetByIdAsync(ghiseuId);
                return ghiseu != null;
            }
            catch
            {
                return false;
            }
        }

        private async Task<bool> GhiseuIsActive(int ghiseuId, CancellationToken cancellationToken)
        {
            try
            {
                var ghiseu = await _ghiseuRepository.GetByIdAsync(ghiseuId);
                return ghiseu?.Activ == true;
            }
            catch
            {
                return false;
            }
        }
    }

    public class CreateGhiseuRequestValidator : AbstractValidator<CreateGhiseuRequest>
    {
        public CreateGhiseuRequestValidator()
        {
            RuleFor(x => x.Cod)
                .NotEmpty()
                .WithMessage("Codul este obligatoriu")
                .Length(3, 50)
                .WithMessage("Codul trebuie sa aiba intre 3 si 50 de caractere");

            RuleFor(x => x.Denumire)
                .NotEmpty()
                .WithMessage("Denumirea este obligatorie")
                .Length(5, 200)
                .WithMessage("Denumirea trebuie sa aiba intre 5 si 200 de caractere");

            RuleFor(x => x.Descriere)
                .MaximumLength(500)
                .WithMessage("Descrierea nu poate depasi 500 de caractere");

            RuleFor(x => x.Icon)
                .MaximumLength(100)
                .WithMessage("Icon-ul nu poate depasi 100 de caractere");
        }
    }

    public class UpdateGhiseuRequestValidator : AbstractValidator<UpdateGhiseuRequest>
    {
        public UpdateGhiseuRequestValidator()
        {
            RuleFor(x => x.Cod)
                .NotEmpty()
                .WithMessage("Codul este obligatoriu")
                .Length(3, 50)
                .WithMessage("Codul trebuie sa aiba intre 3 si 50 de caractere");

            RuleFor(x => x.Denumire)
                .NotEmpty()
                .WithMessage("Denumirea este obligatorie")
                .Length(5, 200)
                .WithMessage("Denumirea trebuie sa aiba intre 5 si 200 de caractere");

            RuleFor(x => x.Descriere)
                .MaximumLength(500)
                .WithMessage("Descrierea nu poate depasi 500 de caractere");

            RuleFor(x => x.Icon)
                .MaximumLength(100)
                .WithMessage("Icon-ul nu poate depasi 100 de caractere");
        }
    }

    public class ElibereazaBonRequestValidator : AbstractValidator<ElibereazaBonRequest>
    {
        private readonly IGhiseuRepository _ghiseuRepository;

        public ElibereazaBonRequestValidator(IGhiseuRepository ghiseuRepository)
        {
            _ghiseuRepository = ghiseuRepository;

            RuleFor(x => x.IdGhiseu)
                .GreaterThan(0)
                .WithMessage("ID-ul ghiseului trebuie sa fie mai mare decat 0")
                .MustAsync(GhiseuExists)
                .WithMessage("Ghiseul specificat nu exista")
                .MustAsync(GhiseuIsActive)
                .WithMessage("Ghiseul specificat nu este activ");

            RuleFor(x => x.TipPersoana)
                .IsInEnum()
                .WithMessage("Tipul de persoana trebuie sa fie valid (1=Fizica, 2=Juridica)");
        }

        private async Task<bool> GhiseuExists(int ghiseuId, CancellationToken cancellationToken)
        {
            try
            {
                var ghiseu = await _ghiseuRepository.GetByIdAsync(ghiseuId);
                return ghiseu != null;
            }
            catch
            {
                return false;
            }
        }

        private async Task<bool> GhiseuIsActive(int ghiseuId, CancellationToken cancellationToken)
        {
            try
            {
                var ghiseu = await _ghiseuRepository.GetByIdAsync(ghiseuId);
                return ghiseu?.Activ == true;
            }
            catch
            {
                return false;
            }
        }
    }
}