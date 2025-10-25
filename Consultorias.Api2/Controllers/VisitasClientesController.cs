using AutoMapper;
using Consultorias.Api2.Responses;
using Consultorias.Core.Dtos.Request;
using Consultorias.Core.Dtos.Responses;
using Consultorias.Core.Entities;
using Consultorias.Core.Exceptions;
using Consultorias.Core.Interfaces.Services;
using Consultorias.Core.QueryFilters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.Net;

namespace Consultorias.Api2.Controllers
{
    [Authorize]
    [Produces("application/json")]
    [Route("api/[controller]")]
    [ApiController]
    public class VisitasClientesController : ControllerBase
    {
        private readonly IVisitasClientesService _service;
        private readonly IMapper _mapper;

        public VisitasClientesController(IVisitasClientesService Service, IMapper mapper)
        {
            _service = Service;
            _mapper = mapper;
        }


        /// <summary>
        /// Optiene todos los registros de visita clientes, enviar filter
        /// </summary>
        /// <param name="filter"></param>
        /// <returns>Lista de clientes</returns>
        [HttpGet]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(AppResponse<IEnumerable<VisitasClientesResponseDto>>))]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Get([FromQuery] VisitasClientesQueryFilters filter)
        {
            var visitasClientes = await _service.GetVisitasCliente(filter);

            var visitasClientesDto = _mapper.Map<IEnumerable<VisitasClientesResponseDto>>(visitasClientes);

            var response = new AppResponse<IEnumerable<VisitasClientesResponseDto>>(visitasClientesDto, visitasClientes.metadata);

            return Ok(response);
        }

        /// <summary>
        /// Optiene un registro, enviar Id
        /// </summary>
        /// <param name="idVisitaCliente"></param>
        /// <returns>Lista de clientes</returns>
        [HttpGet("{id}")]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(AppResponse<VisitasClientesResponseDto>))]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetById(long id)
        {

            if (id == 0)
                throw new AppException("idVisitaCliente es requerido. Verifique");

            var visitaCliente = await _service.GetVisitasClienteById(id);

            var visitaClienteDto = _mapper.Map<VisitasClientesResponseDto>(visitaCliente);

            var response = new AppResponse<VisitasClientesResponseDto>(visitaClienteDto);

            return Ok(response);
        }

        /// <summary>
        /// Crear registro Nuevo
        /// </summary>      
        /// <param name="visitaDto"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(AppResponse<VisitasClientesRequestDto>))]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Post(VisitasClientesRequestDto visitaDto)
        {
            var visita = _mapper.Map<VisitasClientes>(visitaDto);
            visita.id = 0;

            await _service.InsertVisitaCliente(visita);

            visitaDto = _mapper.Map<VisitasClientesRequestDto>(visita);

            var response = new AppResponse<VisitasClientesRequestDto>(visitaDto);
            return Ok(response);
        }

        /// <param name="id"></param>
        /// <param name="visitaClienteRequest"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        [ProducesResponseType((int)HttpStatusCode.OK,
            Type = typeof(AppResponse<IEnumerable<VisitasClientesRequestDto>>))]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Put(long id, VisitasClientesRequestDto visitaClienteRequest)
        {
            var visita = _mapper.Map<VisitasClientes>(visitaClienteRequest);

            visita.id = id;

            var result = await _service.UpdateVisitaCliente(visita);

            var response = new AppResponse<bool>(result);

            return Ok(response);
        }


        /// <summary>
        /// Elimina una visita a cliente, envíamos id.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        [ProducesResponseType((int)HttpStatusCode.OK,
            Type = typeof(AppResponse<IEnumerable<VisitasClientesRequestDto>>))]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await _service.DeleteVisitaCliente(id);
            var response = new AppResponse<bool>(result);

            return Ok(response);
        }



    }
}
