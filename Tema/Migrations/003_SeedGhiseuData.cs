using FluentMigrator;

namespace Tema.Migrations
{
    [Migration(20240916003)]
    public class SeedGhiseuData : Migration
    {
        public override void Up()
        {
            var ghisee = new[]
            {
                new { Cod = "TAX001", Denumire = "Taxe si Impozite", Descriere = "Plata taxelor locale si impozitelor", Icon = "tax-icon" },
                new { Cod = "REG001", Denumire = "Registratura", Descriere = "Inregistrarea documentelor oficiale", Icon = "registry-icon" },
                new { Cod = "URB001", Denumire = "Urbanism", Descriere = "Autorizatii de construire si urbanism", Icon = "urban-icon" },
                new { Cod = "STA001", Denumire = "Stare Civila", Descriere = "Acte de stare civila", Icon = "civil-icon" },
                new { Cod = "ASS001", Denumire = "Asistenta Sociala", Descriere = "Servicii de asistenta sociala", Icon = "social-icon" },
                new { Cod = "ECO001", Denumire = "Protectia Mediului", Descriere = "Autorizatii de mediu", Icon = "eco-icon" },
                new { Cod = "COM001", Denumire = "Autorizari Comerciale", Descriere = "Licente comerciale", Icon = "commerce-icon" },
                new { Cod = "TRA001", Denumire = "Transport Public", Descriere = "Abonamente transport", Icon = "transport-icon" },
                new { Cod = "SAN001", Denumire = "Sanatate Publica", Descriere = "Certificate sanitare", Icon = "health-icon" },
                new { Cod = "CUL001", Denumire = "Cultura", Descriere = "Evenimente culturale", Icon = "culture-icon" },
                new { Cod = "SPO001", Denumire = "Sport", Descriere = "Facilitati sportive", Icon = "sport-icon" },
                new { Cod = "EDU001", Denumire = "Educatie", Descriere = "Servicii educationale", Icon = "education-icon" },
                new { Cod = "TUR001", Denumire = "Turism", Descriere = "Informatii turistice", Icon = "tourism-icon" },
                new { Cod = "AGR001", Denumire = "Agricultura", Descriere = "Subventii agricole", Icon = "agriculture-icon" },
                new { Cod = "VET001", Denumire = "Veterinar", Descriere = "Servicii veterinare", Icon = "vet-icon" },
                new { Cod = "POL001", Denumire = "Politie Locala", Descriere = "Servicii politie locala", Icon = "police-icon" }
            };

            // Inseram primele 16 ghisee definite explicit
            foreach (var ghiseu in ghisee)
            {
                Insert.IntoTable("Ghiseu")
                    .Row(new
                    {
                        Cod = ghiseu.Cod,
                        Denumire = ghiseu.Denumire,
                        Descriere = ghiseu.Descriere,
                        Icon = ghiseu.Icon,
                        Activ = true
                    });
            }

            // Generam restul de 84 de ghisee pentru a ajunge la 100
            for (int i = 17; i <= 100; i++)
            {
                var padded = i.ToString("D3");
                Insert.IntoTable("Ghiseu")
                    .Row(new
                    {
                        Cod = $"GEN{padded}",
                        Denumire = $"Ghiseul General {i}",
                        Descriere = $"Servicii generale pentru ghiseul numarul {i}",
                        Icon = "generic-icon",
                        Activ = true
                    });
            }
        }

        public override void Down()
        {
            Delete.FromTable("Ghiseu").AllRows();
        }
    }
}