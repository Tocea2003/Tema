using Tema.Models;
using Tema.Repositories;
using Tema.DTOs;

namespace Tema.Services
{
    public interface IApplicationService
    {
        StartResponse GetStartOptions();
        Task<GhiseeResponse> GetGhiseeForPersonTypeAsync(TipPersoanaEnum tipPersoana);
        Task<BonResponse> ElibereazaBonAsync(ElibereazaBonRequest request);
        Task<FinalizeResponse> FinalizeAsync(int bonId);
    }

    public class ApplicationService : IApplicationService
    {
        private readonly IGhiseuRepository _ghiseuRepository;
        private readonly IBonRepository _bonRepository;
        private readonly ILogger<ApplicationService> _logger;

        public ApplicationService(IGhiseuRepository ghiseuRepository, IBonRepository bonRepository, ILogger<ApplicationService> logger)
        {
            _ghiseuRepository = ghiseuRepository;
            _bonRepository = bonRepository;
            _logger = logger;
        }

        public StartResponse GetStartOptions()
        {
            return new StartResponse
            {
                Message = "Bine ati venit! Va rugam sa selectati tipul de persoana:",
                Options = new[]
                {
                    new { Value = (int)TipPersoanaEnum.Fizica, Text = "Persoana Fizica" },
                    new { Value = (int)TipPersoanaEnum.Juridica, Text = "Persoana Juridica" }
                }
            };
        }

        public async Task<GhiseeResponse> GetGhiseeForPersonTypeAsync(TipPersoanaEnum tipPersoana)
        {
            var ghisee = await _ghiseuRepository.GetActiveGhiseeAsync();
            
            return new GhiseeResponse
            {
                TipPersoana = tipPersoana,
                Message = $"Selectati ghiseul dorit pentru {(tipPersoana == TipPersoanaEnum.Fizica ? "persoana fizica" : "persoana juridica")}:",
                Ghisee = ghisee.Select(g => new GhiseuOption
                {
                    Id = g.Id,
                    Cod = g.Cod,
                    Denumire = g.Denumire,
                    Descriere = g.Descriere,
                    Icon = g.Icon
                }).ToList()
            };
        }

        public async Task<BonResponse> ElibereazaBonAsync(ElibereazaBonRequest request)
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
        }

        public async Task<FinalizeResponse> FinalizeAsync(int bonId)
        {
            var bon = await _bonRepository.GetByIdAsync(bonId);
            if (bon == null)
            {
                throw new ArgumentException($"Bonul cu ID {bonId} nu a fost gasit");
            }

            await _bonRepository.MarkAsClosedAsync(bonId);

            return new FinalizeResponse
            {
                Message = "Procesul a fost finalizat cu succes!",
                Chitanta = new ChitantaInfo
                {
                    NumarBon = $"BON{bon.CreatedAt:yyyyMMdd}{bonId:D6}",
                    GhiseuDenumire = bon.Ghiseu?.Denumire ?? "N/A",
                    DataOra = DateTime.Now,
                    Stare = "Finalizat"
                },
                RestartMessage = "Aplicatia va reporni in curand...",
                RestartUrl = "/api/application/start"
            };
        }
    }
}