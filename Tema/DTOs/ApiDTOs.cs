using Tema.Models;

namespace Tema.DTOs
{
    // Application DTOs
    public class StartResponse
    {
        public string Message { get; set; } = string.Empty;
        public object Options { get; set; } = new();
    }

    public class GhiseeResponse
    {
        public TipPersoanaEnum TipPersoana { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<GhiseuOption> Ghisee { get; set; } = new();
    }

    public class GhiseuOption
    {
        public int Id { get; set; }
        public string Cod { get; set; } = string.Empty;
        public string Denumire { get; set; } = string.Empty;
        public string Descriere { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
    }

    public class ElibereazaBonRequest
    {
        public int IdGhiseu { get; set; }
        public TipPersoanaEnum TipPersoana { get; set; }
    }

    public class FinalizeResponse
    {
        public string Message { get; set; } = string.Empty;
        public ChitantaInfo Chitanta { get; set; } = new();
        public string RestartMessage { get; set; } = string.Empty;
        public string RestartUrl { get; set; } = string.Empty;
    }

    public class ChitantaInfo
    {
        public string NumarBon { get; set; } = string.Empty;
        public string GhiseuDenumire { get; set; } = string.Empty;
        public DateTime DataOra { get; set; }
        public string Stare { get; set; } = string.Empty;
    }

    // Ghiseu DTOs
    public class CreateGhiseuRequest
    {
        public string Cod { get; set; } = string.Empty;
        public string Denumire { get; set; } = string.Empty;
        public string? Descriere { get; set; }
        public string? Icon { get; set; }
    }

    public class UpdateGhiseuRequest
    {
        public string Cod { get; set; } = string.Empty;
        public string Denumire { get; set; } = string.Empty;
        public string? Descriere { get; set; }
        public string? Icon { get; set; }
    }

    // Bon DTOs
    public class CreateBonRequest
    {
        public int IdGhiseu { get; set; }
        public TipPersoanaEnum TipPersoana { get; set; }
    }

    public class BonResponse
    {
        public int Id { get; set; }
        public string NumarBon { get; set; } = string.Empty;
        public string GhiseuDenumire { get; set; } = string.Empty;
        public TipPersoanaEnum TipPersoana { get; set; }
        public StareEnum Stare { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class CloseResponse
    {
        public string Message { get; set; } = string.Empty;
        public string RestartUrl { get; set; } = string.Empty;
    }
}