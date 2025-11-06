using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CustomerSupport.Domain.Entities;
using CustommerSupportData.Context;
using CustommerSupportData.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CustommerSupportData.Repositories.Implementations
{
    internal class TicketRepository : GenericRepository<Ticket>, ITicketRepository
    {
        public TicketRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Ticket>> GetAllWithMessagesAsync()
        {
            return await _context.Tickets
                .Include(t => t.Messages!)
                    .ThenInclude(m => m.Sender)
                .Include(t => t.CreatedBy)
                .ToListAsync();
        }
    }
}
