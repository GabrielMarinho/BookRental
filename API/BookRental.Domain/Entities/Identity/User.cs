using System.ComponentModel.DataAnnotations;
using BookRental.Domain.Identity;
using BookRental.Domain.Interfaces.Entities;

namespace BookRental.Domain.Entities.Identity
{
    public class User : BaseIdentityUser<int>, IIdentifiable
    {
        [Required]
        public Guid Identifier { get; set; } = Guid.NewGuid();
    }
}
