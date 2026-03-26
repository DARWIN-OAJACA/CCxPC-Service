
namespace SistemaILP.CRL.CentroCostoPorcentajeCuenta.Dtos;
public class UpdateCentroCostoPorcentajeCuentaDto
{
    public int CtrCtoPctId { get; set; }
    public bool Recibe { get; set; }
    public bool Reparte { get; set; }
    public decimal PorcentajeFijo { get; set; }
    public decimal PorcentajeVar { get; set; }
    public int EstadoId { get; set; }
}
