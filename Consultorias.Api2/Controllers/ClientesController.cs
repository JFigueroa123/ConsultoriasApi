using AutoMapper;
using Consultorias.Api2.Responses;
using Consultorias.Core.Dtos.Request;
using Consultorias.Core.Dtos.Responses;
using Consultorias.Core.Entities;
using Consultorias.Core.Interfaces.Services;
using Consultorias.Core.QueryFilters;
using Consultorias.Core.Services;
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
    public class ClientesController : ControllerBase
    {
        private readonly IClientesService _service;
        private readonly IMapper _mapper;
        private readonly IPasswordService _passwordService;

        public ClientesController(IClientesService Service, IMapper mapper, IPasswordService passwordService)
        {
            _service = Service;
            _mapper = mapper;
            _passwordService = passwordService;
        }


        /// <summary>
        /// Optiene todos los clientes, enviar filter
        /// </summary>
        /// <param name="filter"></param>
        /// <returns>Lista de clientes</returns>
        [HttpGet]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(AppResponse<IEnumerable<ClientesResponseDto>>))]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetClientes([FromQuery] ClientesQueryFilters filter)
        {
            var clientes = await _service.GetClientes(filter);

            var clientesDto= _mapper.Map<IEnumerable<ClientesResponseDto>>(clientes);

            var response = new AppResponse<IEnumerable<ClientesResponseDto>>(clientesDto, clientes.metadata);

            return Ok(response);
        }


        /// <summary>
        /// Crear Cliente Nuevo
        /// </summary>      
        /// <param name="clienteDto"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(AppResponse<ClientesRequestDto>))]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Post(ClientesRequestDto clienteDto)
        {
            var cliente = _mapper.Map<Clientes>(clienteDto);
            cliente.id = 0;

            await _service.InsertCliente(cliente);

            clienteDto = _mapper.Map<ClientesRequestDto>(cliente);

            var response = new AppResponse<ClientesRequestDto>(clienteDto);
            return Ok(response);
        }


        /// Actualiza cliente, envíamos id.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="clienteRequestDto"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        [ProducesResponseType((int)HttpStatusCode.OK,
            Type = typeof(AppResponse<IEnumerable<ClientesRequestDto>>))]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Put(long id, ClientesRequestDto clienteRequestDto)
        {
            var cliente = _mapper.Map<Clientes>(clienteRequestDto);

            cliente.id = id;

            var result = await _service.UpdateCliente(cliente);

            var response = new AppResponse<bool>(result);

            return Ok(response);
        }


        /// <summary>
        /// Elimina un cliente, envíamos id.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        [ProducesResponseType((int)HttpStatusCode.OK,
            Type = typeof(AppResponse<IEnumerable<ClientesRequestDto>>))]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await _service.DeleteCliente(id);
            var response = new AppResponse<bool>(result);

            return Ok(response);
        }

    }
}
