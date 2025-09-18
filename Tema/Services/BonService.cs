using Tema.Models;
using Tema.Repositories;
using Tema.DTOs;
using Tema.Infrastructure;

namespace Tema.Services
{
    public interface IBonService
    {
        Task<IEnumerable<Bon>> GetAllAsync();
        Task<Bon> GetByIdAsync(int id);
        Task<IEnumerable<Bon>> GetByGhiseuAsync(int ghiseuId);
        Task<BonResponse> CreateAsync(CreateBonRequest request);
        Task MarkAsInProgressAsync(int id);
        Task MarkAsReceivedAsync(int id);
        Task<CloseResponse> CloseAsync(int id);
    }

    public class BonService : IBonService
    {
        private readonly IBonRepository _bonRepository;
        private readonly IGhiseuRepository _ghiseuRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<BonService> _logger;

        public BonService(
            IBonRepository bonRepository, 
            IGhiseuRepository ghiseuRepository,
            IUnitOfWork unitOfWork,
            ILogger<BonService> logger)
        {
            _bonRepository = bonRepository;
            _ghiseuRepository = ghiseuRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<IEnumerable<Bon>> GetAllAsync()
        {
            return await _bonRepository.GetAllAsync();
        }

        public async Task<Bon> GetByIdAsync(int id)
        {
            var bon = await _bonRepository.GetByIdAsync(id);
            if (bon == null)
            {
                throw new ArgumentException($"Bonul cu ID {id} nu a fost gasit");
            }
            return bon;
        }

        public async Task<IEnumerable<Bon>> GetByGhiseuAsync(int ghiseuId)
        {
            return await _bonRepository.GetBonuriByGhiseuAsync(ghiseuId);
        }

        public async Task<BonResponse> CreateAsync(CreateBonRequest request)
        {
            return await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var ghiseu = await _ghiseuRepository.GetByIdAsync(request.IdGhiseu);
                if (ghiseu == null)
                {
                    throw new ArgumentException($"Ghiseul cu ID {request.IdGhiseu} nu exista");
                }

                if (!ghiseu.Activ)
                {
                    throw new InvalidOperationException($"Ghiseul {ghiseu.Denumire} nu este activ in acest moment");
                }

                var bon = new Bon
                {
                    IdGhiseu = request.IdGhiseu,
                    Stare = StareEnum.InCursDePreluare,
                    CreatedAt = DateTime.Now,
                    ModifiedAt = DateTime.Now
                };

                var id = await _bonRepository.AddAsync(bon);
                bon.Id = id;

                return new BonResponse
                {
                    Id = bon.Id,
                    NumarBon = $"BON{DateTime.Now:yyyyMMdd}{id:D6}",
                    GhiseuDenumire = ghiseu.Denumire,
                    TipPersoana = request.TipPersoana,
                    Stare = bon.Stare,
                    CreatedAt = bon.CreatedAt,
                    Message = $"Bon eliberat cu succes pentru ghiseul {ghiseu.Denumire}. Va rugam sa asteptati sa fiti chemat."
                };
            });
        }

        public async Task MarkAsInProgressAsync(int id)
        {
            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var success = await _bonRepository.MarkAsInProgressAsync(id);
                if (!success)
                {
                    throw new ArgumentException($"Bonul cu ID {id} nu a fost gasit");
                }
            });
        }

        public async Task MarkAsReceivedAsync(int id)
        {
            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var success = await _bonRepository.MarkAsReceivedAsync(id);
                if (!success)
                {
                    throw new ArgumentException($"Bonul cu ID {id} nu a fost gasit");
                }
            });
        }

        public async Task<CloseResponse> CloseAsync(int id)
        {
            return await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var success = await _bonRepository.MarkAsClosedAsync(id);
                if (!success)
                {
                    throw new ArgumentException($"Bonul cu ID {id} nu a fost gasit");
                }

                return new CloseResponse
                {
                    Message = "Bonul a fost inchis cu succes. Multumim pentru utilizarea serviciilor noastre!",
                    RestartUrl = "/api/application/start"
                };
            });
        }
    }
}