using Consultorias.Core.CustomEntities;
using Consultorias.Core.Entities;
using Consultorias.Core.Exceptions;
using Consultorias.Core.Interfaces.Repositories;
using Consultorias.Core.Interfaces.Services;
using Consultorias.Core.QueryFilters;
using Microsoft.Extensions.Options;

namespace Consultorias.Core.Services
{
    public class UsuariosService: IUsuariosService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationOptions _paginationOptions;

        public UsuariosService(IUnitOfWork unitOfWork, IOptions<PaginationOptions> options)
        {
            _unitOfWork = unitOfWork;
            _paginationOptions = options.Value;
        }

        public async Task<PagedList<Usuarios>> GetUsuarios(UsuariosQueryFilters filter)
        {
            filter.PageNumber = filter.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filter.PageNumber;
            filter.PageSize = filter.PageSize == 0 ? _paginationOptions.DefaultPageSize : filter.PageSize;

            var usuarios = _unitOfWork.UsuariosRepository.GetAllIncludes();

            var pagedUsuarios = PagedList<Usuarios>.create(usuarios, filter.PageNumber, filter.PageSize);
            return pagedUsuarios;
        }

        public async Task<PagedList<Usuarios>> GetTecnicos(UsuariosQueryFilters filter)
        {
            filter.PageNumber = filter.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filter.PageNumber;
            filter.PageSize = filter.PageSize == 0 ? _paginationOptions.DefaultPageSize : filter.PageSize;

            var rolName = "Tecnico";
            var rol = await _unitOfWork.RolesRepository.GetByRolName(rolName);

            if (rol == null)
                throw new AppException($"No se encongtrol El Rol: {rolName}. Verifique");

            var usuarios = _unitOfWork.UsuariosRepository.GetAllIncludesTecnicos(rol.id);

            var pagedUsuarios = PagedList<Usuarios>.create(usuarios, filter.PageNumber, filter.PageSize);
            return pagedUsuarios;
        }


        public async Task<Usuarios> GetUsuariosById(int id)
        {
            var usuario = await _unitOfWork.UsuariosRepository.GetByIdIncludes(id);          
            return usuario;
        }


     
        public async Task InsertUsuario(Usuarios usuario)
        {          
            await _unitOfWork.UsuariosRepository.Add(usuario);
            await _unitOfWork.SaveChangeAsync();
        }


        public async Task<bool> UpdateUsuario(Usuarios usuario)
        {
            var currentUsuario = await _unitOfWork.UsuariosRepository.GetByID(usuario.id);

            if (currentUsuario == null)
                throw new AppException("Usuario No Existente!....", 404);          

            currentUsuario.nombreCompleto = usuario.nombreCompleto;
            currentUsuario.email = usuario.email;
            currentUsuario.telefono = usuario.telefono;

            _unitOfWork.UsuariosRepository.Update(currentUsuario);
            await _unitOfWork.SaveChangeAsync();

            return true;
        }

        public async Task<bool> DeleteUsuario(int id)
        {
            var usuario = await _unitOfWork.UsuariosRepository.GetByID(id);
       
            await _unitOfWork.UsuariosRepository.Delete(id);
            await _unitOfWork.SaveChangeAsync();
            return true;
        }

        public async Task<Usuarios> GetUsuarioByUserName(string username)
        {
            return await _unitOfWork.UsuariosRepository.GetUsuarioByUserName(username);
        }


    }
}
