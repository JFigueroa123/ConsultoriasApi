using AutoMapper;
using Consultorias.Core.Dtos.Request;
using Consultorias.Core.Dtos.Responses;
using Consultorias.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Infraestructure.Mapping
{
    public class AutomapperProfile : Profile
    {
        public AutomapperProfile()
        {
            CreateMap<Usuarios, UsuariosRequestDto>().ReverseMap();
            CreateMap<Usuarios, UsuariosResponseDto>().ReverseMap();

            CreateMap<Clientes, ClientesResponseDto>().ReverseMap();
            CreateMap<Clientes, ClientesRequestDto>().ReverseMap();

            CreateMap<VisitasClientes, VisitasClientesRequestDto>().ReverseMap();
            CreateMap<VisitasClientes, VisitasClientesResponseDto>().ReverseMap();

            CreateMap<OpcionesMenuN1, OpcionesMenuN1ResponseDto>().ReverseMap();
            CreateMap<UsuariosOpcionesMenuN1, UsuariosOpcionesMenuN1ResponseDto>().ReverseMap();

            CreateMap<Estados, EstadosResponseDto>().ReverseMap();
        }
    }
}
