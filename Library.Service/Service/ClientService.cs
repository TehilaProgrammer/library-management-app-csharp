using Library.Core.Models;
using Library.Core.Repository;
using Library.Core.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Service.Service
{
    public class ClientService:IClientService
    {
        private readonly IClientRepository _clientRepository;

        public ClientService(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }   

        public List<Client> GetClients()
        {
            return _clientRepository.GetClients();
        }

        public Client GetClientById(int id)
        {
            return  _clientRepository.GetClientById(id);
        }

        public Client GetClientByEmail(string email)
        {
            return _clientRepository.GetClientByEmail(email);
        }

        public void DeleteClient(int id)
        {
            _clientRepository.DeleteClient(id);
        }

        public Client updateClient(Client client, int id)
        {
            return _clientRepository.updateClient(client, id);
        }

        public Client addClient(Client client)
        {
            return _clientRepository.addClient(client);
        }
    }

}
