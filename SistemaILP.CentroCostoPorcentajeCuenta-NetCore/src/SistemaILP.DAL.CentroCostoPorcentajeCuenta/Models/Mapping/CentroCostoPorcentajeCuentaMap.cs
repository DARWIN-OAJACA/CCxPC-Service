
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace SistemaILP.DAL.CentroCostoPorcentajeCuenta.Entities;
public class CentroCostoPorcentajeCuentaMap : IEntityTypeConfiguration<CentroCostoPorcentajeCuenta>
{
    public void Configure(EntityTypeBuilder<CentroCostoPorcentajeCuenta> builder)
    {
        builder.ToTable("CentroCostoPorcentajeCuenta", "dbo");
        builder.HasKey(x => x.CtrCtoPctId);
        builder.Property(x => x.PorcentajeFijo).HasPrecision(10,2);
        builder.Property(x => x.PorcentajeVar).HasPrecision(10,2);
    }
}
