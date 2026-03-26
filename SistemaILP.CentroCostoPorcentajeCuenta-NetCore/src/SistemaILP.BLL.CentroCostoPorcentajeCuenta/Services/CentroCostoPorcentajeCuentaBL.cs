using SistemaILP.BLL.CentroCostoPorcentajeCuenta.Logic.Interfaces;
using SistemaILP.CRL.CentroCostoPorcentajeCuenta.Dtos;
using SistemaILP.DAL.CentroCostoPorcentajeCuenta.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class CentroCostoPorcentajeCuentaBl
    : ICentroCostoPorcentajeCuentaBL
{
    private readonly ICentroCostoPorcentajeCuentaRepository _repo;

    public CentroCostoPorcentajeCuentaService(
        ICentroCostoPorcentajeCuentaRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<CentroCostoPorcentajeCuentaDto>> GetAllAsync()
    {
        var data = await _repo.GetAllAsync();
        return data.Select(x => new CentroCostoPorcentajeCuentaDto
        {
            CtrCtoPctId = x.CtrCtoPctId,
            CentroCostoId = x.CentroCostoId,
            GrupoId = x.GrupoId,
            Mes = x.Mes,
            PorcentajeFijo = x.PorcentajeFijo,
            PorcentajeVar = x.PorcentajeVar,
            EstadoId = x.EstadoId
        });
    }

    public async Task<int> CreateAsync(CreateCentroCostoPorcentajeCuentaDto dto)
    {
        if (dto.PorcentajeFijo + dto.PorcentajeVar > 100)
            throw new InvalidOperationException(
                "La suma de porcentajes no puede exceder 100");

        var entity = new CentroCostoPorcentajeCuenta
        {
            CentroCostoId = dto.CentroCostoId,
            GrupoId = dto.GrupoId,
            Mes = dto.Mes,
            PorcentajeFijo = dto.PorcentajeFijo,
            PorcentajeVar = dto.PorcentajeVar,
            Recibe = dto.Recibe,
            Reparte = dto.Reparte,
            UsuarioId = dto.UsuarioId,
            ProgramaId = dto.ProgramaId,
            FechaMod = DateTime.Today,
            HoraMod = DateTime.Now.TimeOfDay,
            EstadoId = dto.EstadoId
        };

        await _repo.AddAsync(entity);
        return entity.CtrCtoPctId;
    }

    public Task<CentroCostoPorcentajeCuentaDto?> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<CentroCostoPorcentajeCuentaDto>> GetByCentroCostoMesAsync(int centroCostoId, byte mes)
    {
        throw new NotImplementedException();
    }
}