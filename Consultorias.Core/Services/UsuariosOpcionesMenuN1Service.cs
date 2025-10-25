using Consultorias.Core.CustomEntities;
using Consultorias.Core.Entities;
using Consultorias.Core.Interfaces.Repositories;
using Consultorias.Core.Interfaces.Services;
using Consultorias.Core.QueryFilters;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Core.Services
{
    public class UsuariosOpcionesMenuN1Service: IUsuariosOpcionesMenuN1Service
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationOptions _paginationOptions;

        public UsuariosOpcionesMenuN1Service(IUnitOfWork unitOfWork, IOptions<PaginationOptions> options)
        {
            _unitOfWork = unitOfWork;
            _paginationOptions = options.Value;
        }

        public async Task<PagedList<UsuariosOpcionesMenuN1>> GetUsuariosOpcionesMenuN1(UsuariosOpcionesMenuN1QueryFilters filter)
        {
            filter.PageNumber = filter.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filter.PageNumber;
            filter.PageSize = filter.PageSize == 0 ? _paginationOptions.DefaultPageSize : filter.PageSize;

            var data = _unitOfWork.UsuariosOpcionesMenuN1Repository.GetAllIncludes();

            var pagedData = PagedList<UsuariosOpcionesMenuN1>.create(data, filter.PageNumber, filter.PageSize);
            return pagedData;
        }



        public async Task<IEnumerable<UsuariosOpcionesMenuN1>> GetUsuariosOpcionesMenuN1ByIdUsuario(int idUsuario)
        {
            var usuarioOpcionesMenuN1 =  _unitOfWork.UsuariosOpcionesMenuN1Repository.GetAllIncludesByIdUsuario(idUsuario);

            return usuarioOpcionesMenuN1;
        }
    }
}
