using FluentMigrator;

namespace Tema.Migrations
{
    [Migration(20240916002)]
    public class CreateBonTable : Migration
    {
        public override void Up()
        {
            Create.Table("Bon")
                .WithColumn("Id").AsInt32().PrimaryKey().Identity()
                .WithColumn("IdGhiseu").AsInt32().NotNullable()
                .WithColumn("Stare").AsInt32().NotNullable().WithDefaultValue(1) // InCursDePreluare
                .WithColumn("CreatedAt").AsDateTime().NotNullable().WithDefaultValue(SystemMethods.CurrentDateTime)
                .WithColumn("ModifiedAt").AsDateTime().NotNullable().WithDefaultValue(SystemMethods.CurrentDateTime);

            // Foreign Key c?tre Ghiseu
            Create.ForeignKey("FK_Bon_Ghiseu")
                .FromTable("Bon").ForeignColumn("IdGhiseu")
                .ToTable("Ghiseu").PrimaryColumn("Id");

            // Index-uri pentru performan??
            Create.Index("IX_Bon_IdGhiseu").OnTable("Bon").OnColumn("IdGhiseu");
            Create.Index("IX_Bon_Stare").OnTable("Bon").OnColumn("Stare");
            Create.Index("IX_Bon_CreatedAt").OnTable("Bon").OnColumn("CreatedAt");
        }

        public override void Down()
        {
            Delete.Index("IX_Bon_IdGhiseu").OnTable("Bon");
            Delete.Index("IX_Bon_Stare").OnTable("Bon");
            Delete.Index("IX_Bon_CreatedAt").OnTable("Bon");
            Delete.ForeignKey("FK_Bon_Ghiseu").OnTable("Bon");
            Delete.Table("Bon");
        }
    }
}