using Microsoft.AspNetCore.Mvc;
using SistemaILP.BLL.CentroCostoPorcentajeCuenta.Logic.Interfaces;
using SistemaILP.CRL.CentroCostoPorcentajeCuenta.Dtos;

[ApiController]
[Route("api/centro-costo-porcentaje-cuenta")]
public class CentroCostoPorcentajeCuentaController : ControllerBase
{
    private readonly ICentroCostoPorcentajeCuentaBL _service;

    public CentroCostoPorcentajeCuentaController(
        ICentroCostoPorcentajeCuentaBL service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetAll()
        => Ok(_service.GetAllAsync());

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
        => Ok(_service.GetByIdAsync(id));

    [HttpGet("centro-costo/{centroCostoId}/mes/{mes}")]
    public IActionResult GetByCentroCostoMes(int centroCostoId, byte mes)
        => Ok(_service.GetByCentroCostoMesAsync(centroCostoId, mes));

    [HttpPost]
    public IActionResult Create(CreateCentroCostoPorcentajeCuentaDto dto)
        => Ok(_service.CreateAsync(dto));

    [HttpPut("{id}")]
    //public IActionResult Update(int id, ActualizarCentroCostoPctDto dto)
    //    => Ok(_service.Update(id, dto));

    //[HttpDelete("{id}")]
    //public IActionResult Delete(int id)
    //    => Ok(_service.Delete(id));
}