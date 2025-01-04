using AutoMapper;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Network.Application.Common.Dtos;
using Network.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Network.Infrastructure.Services
{
    public class NetworkService
    {
        private readonly IHubContext<NetworkHub> _networkHubContext;
        private readonly NetworkDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<ConnectService> _logger;

        public NetworkService(
            NetworkDbContext context, 
            IMapper mapper, 
            ILogger<ConnectService> logger,
            IHubContext<NetworkHub> networkHubContext)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
            _networkHubContext = networkHubContext;
        }

        public async Task SendMessageAsync(string userId, MessageDto message)
        {
            await _networkHubContext.Clients.User(userId).SendAsync("ReceiveMessage", message);
        }
    }
}
