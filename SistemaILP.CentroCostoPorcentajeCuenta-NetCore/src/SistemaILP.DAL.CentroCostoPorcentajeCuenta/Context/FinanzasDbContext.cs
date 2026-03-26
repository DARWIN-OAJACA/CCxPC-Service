using Microsoft.EntityFrameworkCore;
using SistemaILP.DAL.CentroCostoPorcentajeCuenta.Entities;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace SistemaILP.DAL.CentroCostoPorcentajeCuenta.DbContexts;

public class FinanzasDbContext : DbContext
{
    public FinanzasDbContext(DbContextOptions<FinanzasDbContext> options)
        : base(options) { }

    public DbSet<CentroCostoPorcentajeCuenta> CentroCostoPorcentajeCuenta =>
        Set<CentroCostoPorcentajeCuenta>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(
            new CentroCostoPorcentajeCuentaMap());
    }
}