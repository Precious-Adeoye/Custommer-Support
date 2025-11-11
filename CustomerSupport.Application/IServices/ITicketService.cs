using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CustomerSupport.Application.DTOs;

namespace CustomerSupport.Application.Interfaces
{
    public interface ITicketService
    {
        Task<TicketDto> CreateAsync(CreateTicketDto dto, string createdById);
        Task<IEnumerable<TicketDto>> GetAllAsync();
        Task<TicketDto?> GetByIdAsync(int id);
        Task CreateTicketAsync(string title, string? description, string? createdById = null);

    }
}
