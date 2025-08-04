using Library.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Core.Repository
{
    public interface IClientRepository
    {
        public List<Client> GetClients();

        public Client GetClientById(int id);

        public Client GetClientByEmail(string email);

        public void DeleteClient(int id);

        public Client updateClient(Client client, int id);

        public Client addClient(Client client);
    }
}
