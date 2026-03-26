using SistemaILP.CRL.CentroCostoPorcentajeCuenta.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaILP.BLL.CentroCostoPorcentajeCuenta.Logic.Interfaces
{
    public interface ICentroCostoPorcentajeCuentaBL
    {
        Task<IEnumerable<CentroCostoPorcentajeCuentaDto>> GetAllAsync();
        Task<CentroCostoPorcentajeCuentaDto?> GetByIdAsync(int id);
        Task<IEnumerable<CentroCostoPorcentajeCuentaDto>>
            GetByCentroCostoMesAsync(int centroCostoId, byte mes);
        Task<int> CreateAsync(CreateCentroCostoPorcentajeCuentaDto dto);

    }
}
