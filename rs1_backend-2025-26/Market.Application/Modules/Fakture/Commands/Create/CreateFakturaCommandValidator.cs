using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Fakture.Commands.Create
{
    public class CreateFakturaCommandValidator : AbstractValidator<CreateFakturaCommand>
    {
        public CreateFakturaCommandValidator()
        {
            RuleFor(x => x.BrojRacuna)
     .NotEmpty().WithMessage("Broj računa je obavezan.")
     .MaximumLength(50).WithMessage("Broj računa ne smije biti duži od 50 znakova.");
            
           
        }
    }
}
