using BookRental.Domain.Interfaces.Repository;
using BookRental.Infrastructure.Context;

namespace BookRental.Infrastructure.Repositories;

public class BaseRepository(BookRentalContext context) : IBaseRepository
{
    protected BookRentalContext Context => context;
    
}