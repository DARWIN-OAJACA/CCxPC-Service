
using System;

namespace SistemaILP.DAL.CentroCostoPorcentajeCuenta.Entities;
public class CentroCostoPorcentajeCuenta
{
    public int CtrCtoPctId { get; set; }
    public int CentroCostoId { get; set; }
    public int GrupoId { get; set; }
    public bool Recibe { get; set; }
    public bool Reparte { get; set; }
    public byte Mes { get; set; }
    public decimal PorcentajeFijo { get; set; }
    public decimal PorcentajeVar { get; set; }
    public int UsuarioId { get; set; }
    public int ProgramaId { get; set; }
    public DateTime FechaMod { get; set; }
    public TimeSpan HoraMod { get; set; }
    public int EstadoId { get; set; }
}
