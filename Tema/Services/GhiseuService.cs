using Tema.Models;
using Tema.Repositories;
using Tema.DTOs;

namespace Tema.Services
{
    public interface IGhiseuService
    {
        Task<IEnumerable<Ghiseu>> GetAllAsync();
        Task<IEnumerable<Ghiseu>> GetActiveAsync();
        Task<Ghiseu> GetByIdAsync(int id);
        Task<Ghiseu> CreateAsync(CreateGhiseuRequest request);
        Task UpdateAsync(int id, UpdateGhiseuRequest request);
        Task ActivateAsync(int id);
        Task DeactivateAsync(int id);
        Task DeleteAsync(int id);
    }

    public class GhiseuService : IGhiseuService
    {
        private readonly IGhiseuRepository _repository;
        private readonly ILogger<GhiseuService> _logger;

        public GhiseuService(IGhiseuRepository repository, ILogger<GhiseuService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<IEnumerable<Ghiseu>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<IEnumerable<Ghiseu>> GetActiveAsync()
        {
            return await _repository.GetActiveGhiseeAsync();
        }

        public async Task<Ghiseu> GetByIdAsync(int id)
        {
            var ghiseu = await _repository.GetByIdAsync(id);
            if (ghiseu == null)
            {
                throw new ArgumentException($"Ghiseul cu ID {id} nu a fost gasit");
            }
            return ghiseu;
        }

        public async Task<Ghiseu> CreateAsync(CreateGhiseuRequest request)
        {
            var ghiseu = new Ghiseu
            {
                Cod = request.Cod,
                Denumire = request.Denumire,
                Descriere = request.Descriere ?? string.Empty,
                Icon = request.Icon ?? string.Empty,
                Activ = true
            };

            var id = await _repository.AddAsync(ghiseu);
            ghiseu.Id = id;
            return ghiseu;
        }

        public async Task UpdateAsync(int id, UpdateGhiseuRequest request)
        {
            var ghiseu = await GetByIdAsync(id);
            
            ghiseu.Cod = request.Cod;
            ghiseu.Denumire = request.Denumire;
            ghiseu.Descriere = request.Descriere ?? string.Empty;
            ghiseu.Icon = request.Icon ?? string.Empty;

            var success = await _repository.UpdateAsync(ghiseu);
            if (!success)
            {
                throw new InvalidOperationException("Nu s-a putut actualiza ghiseul");
            }
        }

        public async Task ActivateAsync(int id)
        {
            var success = await _repository.MarkAsActiveAsync(id);
            if (!success)
            {
                throw new ArgumentException($"Ghiseul cu ID {id} nu a fost gasit");
            }
        }

        public async Task DeactivateAsync(int id)
        {
            var success = await _repository.MarkAsInactiveAsync(id);
            if (!success)
            {
                throw new ArgumentException($"Ghiseul cu ID {id} nu a fost gasit");
            }
        }

        public async Task DeleteAsync(int id)
        {
            var success = await _repository.DeleteAsync(id);
            if (!success)
            {
                throw new ArgumentException($"Ghiseul cu ID {id} nu a fost gasit");
            }
        }
    }
}