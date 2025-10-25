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
    public class EstadosController : ControllerBase
    {

        private readonly IEstadosService _service;
        private readonly IMapper _mapper;
        private readonly IPasswordService _passwordService;

        public EstadosController(IEstadosService Service, IMapper mapper, IPasswordService passwordService)
        {
            _service = Service;
            _mapper = mapper;
            _passwordService = passwordService;
        }


        /// <summary>
        /// Optiene todos los estados, enviar filter
        /// </summary>
        /// <param name="filter"></param>
        /// <returns>Lista de clientes</returns>
        [HttpGet]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(AppResponse<IEnumerable<EstadosResponseDto>>))]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetClientes([FromQuery] EstadosQueryFilters filter)
        {
            var clientes = await _service.GetEstados(filter);

            var clientesDto = _mapper.Map<IEnumerable<EstadosResponseDto>>(clientes);

            var response = new AppResponse<IEnumerable<EstadosResponseDto>>(clientesDto, clientes.metadata);

            return Ok(response);
        }

    }
}
