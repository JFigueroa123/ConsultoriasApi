using Consultorias.Core.CustomEntities;
using Consultorias.Core.Entities;
using Consultorias.Core.Exceptions;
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
    public class VisitasClientesService: IVisitasClientesService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationOptions _paginationOptions;

        public VisitasClientesService(IUnitOfWork unitOfWork, IOptions<PaginationOptions> options)
        {
            _unitOfWork = unitOfWork;
            _paginationOptions = options.Value;
        }

        public async Task<PagedList<VisitasClientes>> GetVisitasCliente(VisitasClientesQueryFilters filter)
        {
            filter.PageNumber = filter.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filter.PageNumber;
            filter.PageSize = filter.PageSize == 0 ? _paginationOptions.DefaultPageSize : filter.PageSize;

            var data = _unitOfWork.VisitasClientesRepository.GetAllIncludes();

            if (filter.idUsuario != null)
                data = data.Where(e => e.idTecnico == filter.idUsuario);

            data = data.OrderBy(e => e.fechaVisita);

            var pagedData = PagedList<VisitasClientes>.create(data, filter.PageNumber, filter.PageSize);
            return pagedData;
        }


        public async Task<VisitasClientes> GetVisitasClienteById(long id)
        {
            var data = await _unitOfWork.VisitasClientesRepository.GetByIdIncludes(id);
            return data;
        }


        public async Task InsertVisitaCliente(VisitasClientes visita)
        {
            var stateName = "PENDIENTE";
            var estado = await _unitOfWork.EstadosRepository.GetEstadoByName(stateName);

            if (estado == null)
                throw new AppException("No se encontro el Estado: " + stateName + " .Verifique");

            visita.idEstado = estado.id;

            try
            {
                _unitOfWork.BeginTransaction();
                await _unitOfWork.VisitasClientesRepository.Add(visita);
                await _unitOfWork.SaveChangeAsync();
                _unitOfWork.CommitTransaction();

            }
            catch (Exception ex)
            {
                throw new AppException("Ocurrio un error. No fue posible guardar el registro" + ex.Message);
            }
        }


        public async Task<bool> UpdateVisitaCliente(VisitasClientes visita)
        {
            var current = await _unitOfWork.VisitasClientesRepository.GetByID(visita.id);

            if (current == null)
                throw new AppException("Cliente No Encontrado. Verifique Id", 404);

            current.idCliente = visita.idCliente;
            current.idTecnico = visita.idTecnico;
            current.fechaVisita = visita.fechaVisita;
            current.fechaHoraLlegada = visita.fechaHoraLlegada;
            current.fechaHoraSalida = visita.fechaHoraSalida;
            current.idEstado = visita.idEstado;

            try
            {
                _unitOfWork.BeginTransaction();
                _unitOfWork.VisitasClientesRepository.Update(current);
                await _unitOfWork.SaveChangeAsync();
                _unitOfWork.CommitTransaction();
            }
            catch (Exception ex)
            {
                _unitOfWork.RollbackTransaction();
                throw new AppException("Ocurrio un error. No fue posible modificar el registro" + ex.Message);
            }



            return true;
        }

        public async Task<bool> DeleteVisitaCliente(long id)
        {
            var cliente = await _unitOfWork.VisitasClientesRepository.GetByID(id);

            if (cliente == null)
                throw new AppException("Cliente No Encontrado. Verifique Id");


            try
            {
                _unitOfWork.BeginTransaction();
                await _unitOfWork.VisitasClientesRepository.Delete(id);
                await _unitOfWork.SaveChangeAsync();
                _unitOfWork.CommitTransaction();
            }
            catch (Exception ex)
            {
                _unitOfWork.RollbackTransaction();
                throw new AppException("Ocurrio un error. No fue posible eliminar el registro" + ex.Message);
            }
            return true;
        }

    }
}
