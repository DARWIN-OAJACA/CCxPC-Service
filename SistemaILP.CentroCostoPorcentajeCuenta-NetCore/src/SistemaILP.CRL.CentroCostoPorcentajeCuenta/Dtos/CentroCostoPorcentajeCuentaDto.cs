
namespace SistemaILP.CRL.CentroCostoPorcentajeCuenta.Dtos;
public class CentroCostoPorcentajeCuentaDto
{
    public int CtrCtoPctId { get; set; }
    public int CentroCostoId { get; set; }
    public int GrupoId { get; set; }
    public bool Recibe { get; set; }
    public bool Reparte { get; set; }
    public byte Mes { get; set; }
    public decimal PorcentajeFijo { get; set; }
    public decimal PorcentajeVar { get; set; }
    public int EstadoId { get; set; }
}
