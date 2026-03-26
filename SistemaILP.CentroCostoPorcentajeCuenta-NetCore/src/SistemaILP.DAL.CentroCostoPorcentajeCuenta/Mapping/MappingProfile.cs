
using AutoMapper;
using SistemaILP.CRL.CentroCostoPorcentajeCuenta.Dtos;
using SistemaILP.DAL.CentroCostoPorcentajeCuenta.Entities;
namespace SistemaILP.BLL.CentroCostoPorcentajeCuenta;
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<CentroCostoPorcentajeCuenta, CentroCostoPorcentajeCuentaDto>();
        CreateMap<CreateCentroCostoPorcentajeCuentaDto, CentroCostoPorcentajeCuenta>();
        CreateMap<UpdateCentroCostoPorcentajeCuentaDto, CentroCostoPorcentajeCuenta>();
    }
}
