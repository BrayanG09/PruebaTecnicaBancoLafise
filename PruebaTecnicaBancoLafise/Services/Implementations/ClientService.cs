using Microsoft.EntityFrameworkCore;
using PruebaTecnicaBancoLafise.Catalogs;
using PruebaTecnicaBancoLafise.Data;
using PruebaTecnicaBancoLafise.DTOs.Requests;
using PruebaTecnicaBancoLafise.DTOs.Responses;
using PruebaTecnicaBancoLafise.Entities;
using PruebaTecnicaBancoLafise.Exceptions;
using PruebaTecnicaBancoLafise.Services.Interfaces;

namespace PruebaTecnicaBancoLafise.Services.Implementations;

public class ClientService : IClientService
{
    private readonly BankingDbContext _context;

    public ClientService(BankingDbContext context)
    {
        _context = context;
    }

    public async Task<ClientResponse> CreateClientAsync(CreateClientRequest request)
    {
        if (request.FechaNacimiento.Date > DateTime.UtcNow.Date)
        {
            throw new CustomException(
                ResponseCode.Api400,
                "La fecha de nacimiento no puede ser una fecha futura.");
        }

        var identidad = request.Identidad.Trim();
        var identityExists = await _context.Clients
            .AnyAsync(c => c.Identidad == identidad);

        if (identityExists)
        {
            throw new CustomException(ResponseCode.Api409ClientIdentityExists);
        }

        var client = new Client
        {
            Identidad = identidad,
            Nombre = request.Nombre.Trim(),
            FechaNacimiento = request.FechaNacimiento.Date,
            Genero = request.Sexo.Trim(),
            Ingresos = request.Ingresos,
            CreadoPor = identidad
        };

        _context.Clients.Add(client);
        await _context.SaveChangesAsync();

        return new ClientResponse
        {
            ClientId = client.Id,
            Identidad = client.Identidad,
            Name = client.Nombre,
            Birthdate = client.FechaNacimiento,
            Gender = client.Genero,
            Income = client.Ingresos
        };
    }

    public async Task<IReadOnlyList<ClientResponse>> GetClientsAsync()
    {
        return await _context.Clients
            .AsNoTracking()
            .Where(c => c.Estado)
            .OrderBy(c => c.Nombre)
            .ThenBy(c => c.Id)
            .Select(c => new ClientResponse
            {
                ClientId = c.Id,
                Identidad = c.Identidad,
                Name = c.Nombre,
                Birthdate = c.FechaNacimiento,
                Gender = c.Genero,
                Income = c.Ingresos
            })
            .ToListAsync();
    }
}
