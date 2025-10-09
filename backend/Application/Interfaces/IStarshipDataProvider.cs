using Domain.DTOs;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IStarshipDataProvider
    {
        Task<IEnumerable<StarshipRequestDto>> GetStarshipsAsync(string? search = null, CancellationToken ct = default);
        Task<StarshipRequestDto> GetStarshipByIdAsync(int id, CancellationToken ct = default);
        Task<Person> GetPersonByIdAsync(int id, CancellationToken ct = default);
        Task<Film> GetFilmByIdAsync(int id, CancellationToken ct = default);
    }
}
