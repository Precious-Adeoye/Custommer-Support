using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CustomerSupport.Application.DTOs;
using CustomerSupport.Application.Interfaces;
using CustomerSupport.Domain.Entities;
using CustomerSupport.Domain.Enums;
using CustommerSupportData;
using CustommerSupportData.Context;
using CustommerSupportData.Repositories.Interfaces;

namespace CustomerSupport.Application.Services
{
    public class TicketService : ITicketService
    {
        private readonly IUnitOfWork _uow;
        private readonly ITicketRepository _ticketRepo;
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;

        public TicketService(IUnitOfWork uow, ITicketRepository ticketRepo, IMapper mapper, AppDbContext context)
        {
            _uow = uow;
            _ticketRepo = ticketRepo;
            _mapper = mapper;
            _context = context;
        }

        public async Task<TicketDto> CreateAsync(CreateTicketDto dto, string createdById)
        {
            var ticket = new Ticket
            {
                Title = dto.Title,
                Description = dto.Description,
                CreatedAt = DateTime.UtcNow,
                CreatedById = createdById,
                Status = Domain.Enums.TicketStatus.Open
            };

            await _ticketRepo.AddAsync(ticket);
            await _uow.SaveChangesAsync();

            return _mapper.Map<TicketDto>(ticket);
        }

        public async Task<IEnumerable<TicketDto>> GetAllAsync()
        {
            var tickets = await _ticketRepo.GetAllWithMessagesAsync();
            return _mapper.Map<IEnumerable<TicketDto>>(tickets);
        }

        public async Task<TicketDto?> GetByIdAsync(int id)
        {
            var ticket = await _ticketRepo.GetByIdAsync(id);
            return ticket == null ? null : _mapper.Map<TicketDto>(ticket);
        }

        public async Task CreateTicketAsync(string title, string? description, string? createdById = null)
        {
            var ticket = new Ticket
            {
                Title = title,
                Description = description,
                CreatedById = createdById,
                Status = TicketStatus.Open,
                CreatedAt = DateTime.UtcNow
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();
        }
    }
}
