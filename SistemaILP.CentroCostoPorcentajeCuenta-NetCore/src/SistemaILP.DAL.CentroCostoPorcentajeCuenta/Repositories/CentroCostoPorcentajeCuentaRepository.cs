using SistemaILP.DAL.CentroCostoPorcentajeCuenta.DbContexts;
using SistemaILP.DAL.CentroCostoPorcentajeCuenta.Entities;
using SistemaILP.DAL.CentroCostoPorcentajeCuenta.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaILP.DAL.CentroCostoPorcentajeCuenta.Repositories
{
    public class CentroCostoPorcentajeCuentaRepository
    : ICentroCostoPorcentajeCuentaRepository
    {
        private readonly FinanzasDbContext _context;

        public CentroCostoPorcentajeCuentaRepository(
            FinanzasDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CentroCostoPorcentajeCuenta>> GetAllAsync()
            => await _context.CentroCostoPorcentajeCuenta.ToListAsync();

        public async Task<CentroCostoPorcentajeCuenta?> GetByIdAsync(int id)
            => await _context.CentroCostoPorcentajeCuenta
                .FirstOrDefaultAsync(x => x.CtrCtoPctId == id);

        public async Task<IEnumerable<CentroCostoPorcentajeCuenta>>
            GetByCentroCostoMesAsync(int centroCostoId, byte mes)
            => await _context.CentroCostoPorcentajeCuenta
                .Where(x => x.CentroCostoId == centroCostoId && x.Mes == mes)
                .ToListAsync();

        public async Task AddAsync(CentroCostoPorcentajeCuenta entity)
        {
            _context.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(CentroCostoPorcentajeCuenta entity)
        {
            _context.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity is null) return;

            _context.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
