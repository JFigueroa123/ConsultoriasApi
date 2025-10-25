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
    public class ClientesService: IClientesService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationOptions _paginationOptions;

        public ClientesService(IUnitOfWork unitOfWork, IOptions<PaginationOptions> options)
        {
            _unitOfWork = unitOfWork;
            _paginationOptions = options.Value;
        }

        public async Task<PagedList<Clientes>> GetClientes(ClientesQueryFilters filter)
        {
            filter.PageNumber = filter.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filter.PageNumber;
            filter.PageSize = filter.PageSize == 0 ? _paginationOptions.DefaultPageSize : filter.PageSize;

            var data = _unitOfWork.ClientesRepository.GetAllIncludes();

           

            var pagedData = PagedList<Clientes>.create(data, filter.PageNumber, filter.PageSize);
            return pagedData;
        }


        public async Task<Clientes> GetCliente(long id)
        {
            var data = await _unitOfWork.ClientesRepository.GetByIdIncludes(id);
            return data;
        }


        public async Task InsertCliente(Clientes cliente)
        {
            cliente.fechaCreacion = DateTime.Now;

            try
            {
                _unitOfWork.BeginTransaction();
                    await _unitOfWork.ClientesRepository.Add(cliente);
                    await _unitOfWork.SaveChangeAsync();
                _unitOfWork.CommitTransaction();

            }
            catch (Exception ex) {
                throw new AppException("Ocurrio un error. No fue posible guardar el registro" + ex.Message);
            }
        }


        public async Task<bool> UpdateCliente(Clientes cliente)
        {
            var current = await _unitOfWork.ClientesRepository.GetByID(cliente.id);

            if (current == null)
                throw new AppException("Cliente No Encontrado. Verifique Id", 404);

            current.nombres = cliente.nombres;
            current.apellidos = cliente.apellidos;
            current.telefono = cliente.telefono;
            current.direccion = cliente.direccion;
            current.fechaCreacion = cliente.fechaCreacion;
            current.longitud = cliente.longitud;
            current.latitud = cliente.latitud;
            current.activo = cliente.activo;

            try
            {
                _unitOfWork.BeginTransaction();
                    _unitOfWork.ClientesRepository.Update(current);
                    await _unitOfWork.SaveChangeAsync();
                _unitOfWork.CommitTransaction();
            }
            catch (Exception ex) {
                _unitOfWork.RollbackTransaction();
                throw new AppException("Ocurrio un error. No fue posible modificar el registro" + ex.Message);
            }

            

            return true;
        }

        public async Task<bool> DeleteCliente(long id)
        {
            var cliente = await _unitOfWork.ClientesRepository.GetByID(id);

            if (cliente == null)
                throw new AppException("Cliente No Encontrado. Verifique Id");


            try
            {
                _unitOfWork.BeginTransaction();
                    await _unitOfWork.UsuariosRepository.Delete(id);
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
