using TrainBooking.Api.DTOs.Ticket;

namespace TrainBooking.Api.Data.Repositories.Interfaces;

public interface ITicketRepository
{
    public Task<TicketDetails> BookTicket(TicketDetails ticketDetails);

    public Task<List<TicketDetails>> GetTicketsByUserId(int userId);

    public Task<TicketDetails> GetTicketByPNR(string pnrNumber);

    public Task<TicketDetails> GetTicketById(int ticketId);

    public Task<TicketDetails> UpdateTicket(TicketDetails ticketDetails);

    public Task<bool> CancelTicket(string pnrNumber);
}