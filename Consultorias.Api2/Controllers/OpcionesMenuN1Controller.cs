using AutoMapper;
using Consultorias.Api2.Responses;
using Consultorias.Core.Dtos.Responses;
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
    public class OpcionesMenuN1Controller : ControllerBase
    {
        private readonly IOpcionesMenuN1Service _service;
        private readonly IMapper _mapper;
        private readonly IPasswordService _passwordService;

        public OpcionesMenuN1Controller(IOpcionesMenuN1Service Service, IMapper mapper, IPasswordService passwordService)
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
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(AppResponse<IEnumerable<OpcionesMenuN1ResponseDto>>))]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetClientes([FromQuery] OpcionesMenuN1QueryFilters filter)
        {
            var opcionesMenu = await _service.GetOpcionesMenuN1(filter);

            var opcionesMenuDto = _mapper.Map<IEnumerable<OpcionesMenuN1ResponseDto>>(opcionesMenu);

            var response = new AppResponse<IEnumerable<OpcionesMenuN1ResponseDto>>(opcionesMenuDto, opcionesMenu.metadata);

            return Ok(response);
        }
    }
}
