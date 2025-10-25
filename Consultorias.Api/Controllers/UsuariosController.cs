using AutoMapper;
using Consultorias.Api.Responses;
using Consultorias.Core.Dtos.Request;
using Consultorias.Core.Dtos.Responses;
using Consultorias.Core.Entities;
using Consultorias.Core.Interfaces.Services;
using Consultorias.Core.QueryFilters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Consultorias.Api.Controllers
{
    [Authorize]
    [Produces("application/json")]
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {

        private readonly IUsuariosService _usuariosService;
        private readonly IMapper _mapper;
        private readonly IPasswordService _passwordService;

        public UsuariosController(IUsuariosService usuariosService, IMapper mapper, IPasswordService passwordService)
        {
            _usuariosService = usuariosService;
            _mapper = mapper;
            _passwordService = passwordService;
        }

        /// <summary>
        /// Extraccion total de usuarios, enviar filter
        /// </summary>
        /// <param name="filter"></param>
        /// <returns>Lista de uruarios</returns>
        [HttpGet]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(AppResponse<IEnumerable<UsuariosResponseDto>>))]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetUsuarios([FromQuery] UsuariosQueryFilters filter)
        {
            var usuarios = await _usuariosService.GetUsuarios(filter);

            var usuariosDto = _mapper.Map<IEnumerable<UsuariosResponseDto>>(usuarios);

            var response = new AppResponse<IEnumerable<UsuariosResponseDto>>(usuariosDto, usuarios.metadata);

            return Ok(response);
        }


        /// <summary>
        /// Extraccion total de usuarios con rol=TECNICO, enviar filter
        /// </summary>
        /// <param name="filter"></param>
        /// <returns>Lista de uruarios</returns>
        [HttpGet("/api/Usuarios/Tecnicos")]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(AppResponse<IEnumerable<UsuariosResponseDto>>))]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetUsuariosTecnicos([FromQuery] UsuariosQueryFilters filter)
        {
            var usuarios = await _usuariosService.GetTecnicos(filter);

            var usuariosDto = _mapper.Map<IEnumerable<UsuariosResponseDto>>(usuarios);

            var response = new AppResponse<IEnumerable<UsuariosResponseDto>>(usuariosDto, usuarios.metadata);

            return Ok(response);
        }

        /// <summary>
        /// Optiene un usuario, mandar Id, enviar filter
        /// </summary>
        /// <param name="idUsuario"></param>
        /// <returns>Lista de uruarios</returns>
        [HttpGet("{idUsuario}")]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(AppResponse<UsuariosResponseDto>))]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetUsuario(int idUsuario)
        {
            var usuarios = await _usuariosService.GetUsuariosById(idUsuario);

            var usuariosDto = _mapper.Map<UsuariosResponseDto>(usuarios);

            var response = new AppResponse<UsuariosResponseDto>(usuariosDto);

            return Ok(response);
        }

        /// <summary>
        /// Crear Usuario Nuevo
        /// </summary>      
        /// <param name="usuarioDto"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(AppResponse<UsuariosRequestDto>))]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Post(UsuariosRequestDto usuarioDto)
        {
            var usuario = _mapper.Map<Usuarios>(usuarioDto);

            usuario.password = _passwordService.Hash(usuario.password);

            await _usuariosService.InsertUsuario(usuario);
         
            usuarioDto = _mapper.Map<UsuariosRequestDto>(usuario);

            var response = new AppResponse<UsuariosRequestDto>(usuarioDto);
            return Ok(response);
        }

    }
}
