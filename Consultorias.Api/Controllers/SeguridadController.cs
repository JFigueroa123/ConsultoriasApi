using Consultorias.Api.Request;
using Consultorias.Core.Entities;
using Consultorias.Core.Exceptions;
using Consultorias.Core.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Consultorias.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SeguridadController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IUsuariosService _usuariosService;
        private readonly IPasswordService _passwordService;

        public SeguridadController(IConfiguration configuration, IUsuariosService securityService, IPasswordService passwordService)
        {
            _configuration = configuration;
            _usuariosService = securityService;
            _passwordService = passwordService;
        }

        /// <summary>
        /// Autenticacion de Usuario, enviar login.
        /// </summary>
        /// <param name="login"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Authentication(UsuarioLogin login)
        {
            var usuario = await _usuariosService.GetUsuarioByUserName(login.Username);

            // No se encontro el usurio
            if (usuario == null)
                throw new AppException("Usuario o password incorrectos!....", StatusCodes.Status404NotFound);

            var pass = login.Password;

            var passwordValid = _passwordService.Check(usuario.password, pass);

            // Password Invalido
            if (!passwordValid)
                throw new AppException("Usuario y password incorrectos", StatusCodes.Status406NotAcceptable);

            // Usuario Bloqueado
            if (!usuario.activo)
                throw new AppException("Usuario Bloqueado!....", StatusCodes.Status423Locked);

            // se envia como parameto a la funcion , el usuario autenticado
            var token = GenerateToken(usuario);

            return Ok(new { token });
        }


        // **Tupla una funcion puede regresar 2 valores
        private async Task<(bool, Usuarios)> IsValidUser(UsuarioLogin login)
        {
            // De esta manera capturamos los 2 valores devueltos por la funcion
            // validation.item1 tendra el valor booleano devuelto por la funcion
            // validation.item2 tendra el usuario tambien devuelto por la funcion

            var usuario = await _usuariosService.GetUsuarioByUserName(login.Username);

            // Validamos que exista el usuario
            if (usuario == null)
                return (false, null);

            // El usuario no esta activo
            if (!usuario.activo)
                return (false, usuario);
        
            // Validamos si el password es correcto si existe el usuario, notar que el primer parameto ya esta encriptado el 2do no
            var isValid = _passwordService.Check(usuario.password, login.Password);

            // Aca retornamos los 2 valores de la funcion
            return (isValid, usuario);
        }


        private string GenerateToken(Usuarios usuario)
        {
            // Header   //OJO el secret key debe ser strong sino no funciona y da un error
            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Authentication:Secretkey"]));
            var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);
            var header = new JwtHeader(signingCredentials);

            // TODO : tomar los roles de la tabla UsuarioRoles

            // Claims   informacion adicional
            var claims = new[]
            {
                new Claim("UsuarioId", usuario.id.ToString().Trim()),
                new Claim("UserName", usuario.userName),
                new Claim(ClaimTypes.Name, usuario.userName),
                new Claim(ClaimTypes.Role, "Administrador")
            };

            // Payload   , utilizamos el constructor de la clase
            var payload = new JwtPayload
            (
              _configuration["Authentication:Issuer"],
              _configuration["Authentication:Audience"],
              claims,
              DateTime.Now,
              DateTime.UtcNow.AddHours(3)
            );

            var token = new JwtSecurityToken(header, payload);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
}
