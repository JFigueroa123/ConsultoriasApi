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
    public class OpcionesMenuN1Service: IOpcionesMenuN1Service
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationOptions _paginationOptions;

        public OpcionesMenuN1Service(IUnitOfWork unitOfWork, IOptions<PaginationOptions> options)
        {
            _unitOfWork = unitOfWork;
            _paginationOptions = options.Value;
        }

        public async Task<PagedList<OpcionesMenuN1>> GetOpcionesMenuN1(OpcionesMenuN1QueryFilters filter)
        {
            filter.PageNumber = filter.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filter.PageNumber;
            filter.PageSize = filter.PageSize == 0 ? _paginationOptions.DefaultPageSize : filter.PageSize;

            var data = _unitOfWork.OpcionesMenuN1Respository.GetAllIncludes();

            var pagedData = PagedList<OpcionesMenuN1>.create(data, filter.PageNumber, filter.PageSize);
            return pagedData;
        }
    }
}
