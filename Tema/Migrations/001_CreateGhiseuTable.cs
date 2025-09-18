using FluentMigrator;

namespace Tema.Migrations
{
    [Migration(20240916001)]
    public class CreateGhiseuTable : Migration
    {
        public override void Up()
        {
            Create.Table("Ghiseu")
                .WithColumn("Id").AsInt32().PrimaryKey().Identity()
                .WithColumn("Cod").AsString(50).NotNullable()
                .WithColumn("Denumire").AsString(200).NotNullable()
                .WithColumn("Descriere").AsString(500).Nullable()
                .WithColumn("Icon").AsString(100).Nullable()
                .WithColumn("Activ").AsBoolean().NotNullable().WithDefaultValue(true);

            // Index pentru c?ut?ri rapide
            Create.Index("IX_Ghiseu_Cod").OnTable("Ghiseu").OnColumn("Cod");
            Create.Index("IX_Ghiseu_Activ").OnTable("Ghiseu").OnColumn("Activ");
        }

        public override void Down()
        {
            Delete.Index("IX_Ghiseu_Cod").OnTable("Ghiseu");
            Delete.Index("IX_Ghiseu_Activ").OnTable("Ghiseu");
            Delete.Table("Ghiseu");
        }
    }
}