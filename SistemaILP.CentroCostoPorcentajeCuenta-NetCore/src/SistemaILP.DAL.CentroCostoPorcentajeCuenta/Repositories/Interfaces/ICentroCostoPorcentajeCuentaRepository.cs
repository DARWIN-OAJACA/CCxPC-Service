using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaILP.DAL.CentroCostoPorcentajeCuenta.Repositories.Interfaces
{
    public interface ICentroCostoPorcentajeCuentaRepository
    {
        Task<IEnumerable<CentroCostoPorcentajeCuenta>> GetAllAsync();
        Task<CentroCostoPorcentajeCuenta?> GetByIdAsync(int id);
        Task<IEnumerable<CentroCostoPorcentajeCuenta>>
            GetByCentroCostoMesAsync(int centroCostoId, byte mes);
        Task AddAsync(CentroCostoPorcentajeCuenta entity);
        Task UpdateAsync(CentroCostoPorcentajeCuenta entity);
        Task DeleteAsync(int id);

    }
}
