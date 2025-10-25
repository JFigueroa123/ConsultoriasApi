using AutoMapper;
using Consultorias.Api2.Responses;
using Consultorias.Core.Dtos.Responses;
using Consultorias.Core.Exceptions;
using Consultorias.Core.Interfaces.Services;
using Consultorias.Core.QueryFilters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Consultorias.Api2.Controllers
{
    [Authorize]
    [Produces("application/json")]
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosOpcionesMenuN1Controller : ControllerBase
    {
        private readonly IUsuariosOpcionesMenuN1Service _service;
        private readonly IMapper _mapper;
        private readonly IPasswordService _passwordService;

        public UsuariosOpcionesMenuN1Controller(IUsuariosOpcionesMenuN1Service Service, IMapper mapper, IPasswordService passwordService)
        {
            _service = Service;
            _mapper = mapper;
            _passwordService = passwordService;
        }

        /// <summary>
        /// Optiene todos las opciones del menú principal, enviar filter
        /// </summary>
        /// <param name="filter"></param>
        /// <returns>Lista de clientes</returns>
        [HttpGet]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(AppResponse<IEnumerable<UsuariosOpcionesMenuN1ResponseDto>>))]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Get([FromQuery] UsuariosOpcionesMenuN1QueryFilters filter)
        {
            var opcionesMenuUser = await _service.GetUsuariosOpcionesMenuN1(filter);

            var opcionesMenuUserDto = _mapper.Map<IEnumerable<UsuariosOpcionesMenuN1ResponseDto>>(opcionesMenuUser);

            var response = new AppResponse<IEnumerable<UsuariosOpcionesMenuN1ResponseDto>>(opcionesMenuUserDto, opcionesMenuUser.metadata);

            return Ok(response);
        }


        /// <summary>
        /// Optiene todos las opciones del menú principal que tiene asignado el usuario, enviar filter
        /// </summary>
        /// <param name="idUsuario"></param>
        /// <returns>Lista de clientes</returns>
        [HttpGet("{idUsuario}")]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(AppResponse<IEnumerable<UsuariosOpcionesMenuN1ResponseDto>>))]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetByIdUsuasrio(int idUsuario)
        {

            if (idUsuario == 0)
                throw new AppException("idUsuario es requerido. Verifique");

            var opcionesMenuUser = await _service.GetUsuariosOpcionesMenuN1ByIdUsuario(idUsuario);

            var opcionesMenuUserDto = _mapper.Map<IEnumerable<UsuariosOpcionesMenuN1ResponseDto>>(opcionesMenuUser);

            var response = new AppResponse<IEnumerable<UsuariosOpcionesMenuN1ResponseDto>>(opcionesMenuUserDto);

            return Ok(response);
        }
    }
}
