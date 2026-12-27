using FeedbackHub.Domain.Dto;
using FeedbackHub.Domain.Exceptions;
using FeedbackHub.Domain.Repositories.Interface;
using FeedbackHub.Domain.Services.Interface;
using Microsoft.EntityFrameworkCore;
using System.Transactions;

namespace FeedbackHub.Domain.Services.Implementations
{
    public class ClientService : IClientService
    {
        private readonly IBaseRepository<Domain.Entities.Client> _clientRepo;
        public ClientService(IBaseRepository<Domain.Entities.Client> feedbackTypeRepo)
        {
            _clientRepo = feedbackTypeRepo;
        }

        public async Task<List<ClientDto>> GetAllClientsAsync()
        {
            var clients = await _clientRepo.GetQueryableWithNoTracking().Where(a => a.IsEnabled).ToListAsync();

            return clients.Select(a => new ClientDto
            {
                Id = a.Id,
                Name = a.Name,
                Code = a.Code,
                SubscribedApplications = a.AppSubscriptions.Select(b => new ApplicationDto
                {
                    Id = b.ApplicationId,
                    Name = b.Application.Name,
                    ShortName = b.Application.ShortName,
                    Logo = b.Application.Logo
                }).ToList()
            }).ToList();
        }

        public async Task<List<ApplicationDto>> GetSubscribedApplicationsByClientIdAsync(int clientId)
        {
            var client = await _clientRepo.GetByIdAsync(clientId) ?? throw new ItemNotFoundException("Client not found");

            return client.AppSubscriptions.Select(a => new ApplicationDto
            {
                Id = a.ApplicationId,
                Name = a.Application.Name,
                ShortName = a.Application.ShortName,
                Logo = a.Application.Logo
            }).ToList();
        }

        public async Task SaveAsync(ClientSaveDto request)
        {
            using (TransactionScope tx = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await EnsureCodeIsFreeAsync(request);
                var client = new Domain.Entities.Client(request.Name, request.Code, request.ApplicationIds);
                await _clientRepo.InsertAsync(client);
                tx.Complete();
            }
        }

        public async Task UpdateAsync(ClientSaveDto request)
        {
            using (TransactionScope tx = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await EnsureCodeIsFreeAsync(request);

                var client = await _clientRepo.GetByIdAsync(request.Id) ?? throw new ItemNotFoundException("Client not found.");
                client.Update(request.Name, request.Code, request.ApplicationIds);

                await _clientRepo.UpdateAsync(client,request.Id);

                tx.Complete();
            }
        }

        /// <summary>Codes identify clients on the board and in lists, so a disabled client keeps its code too.</summary>
        private async Task EnsureCodeIsFreeAsync(ClientSaveDto request)
        {
            request.Code = request.Code?.Trim() ?? string.Empty;

            var other = await _clientRepo.GetQueryableWithNoTracking()
                .Where(a => a.Id != request.Id && a.Code == request.Code)
                .Select(a => new { a.Name, a.IsEnabled }).FirstOrDefaultAsync();
            if (other != null)
                throw new DuplicateItemException($"The code '{request.Code}' is already used by {other.Name}{(other.IsEnabled ? "" : ", which is disabled")}. Please choose another code.");
        }
    }
}
