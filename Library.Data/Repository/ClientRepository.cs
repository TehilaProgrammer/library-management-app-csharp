using Library.Core.Models;
using Library.Core.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Data.Repository
{
    public class ClientRepository:IClientRepository
    {
        private readonly DataContext _context;
        public ClientRepository (DataContext context)
        {
            _context = context;
        }

        public List<Client> GetClients()
        {
            return _context.Clients.ToList();
        }

        public Client GetClientById(int id)
        {
            return _context.Clients.FirstOrDefault(c => c.Id == id);
                
        }

        public Client GetClientByEmail(string email)
        {
            var client= _context.Clients.FirstOrDefault(c => c.Email.Equals(email));
            return client;

        }

        public void DeleteClient(int id)
        {
            Client client = GetClientById(id);
            _context.Clients.Remove(client);
            _context.SaveChanges();
        }

        public Client updateClient(Client client, int id)
        {
            Client c = GetClientById(id);
            c.Email = client.Email;
            c.NumOfChildren = client.NumOfChildren;
            c.FullName = client.FullName;
            c.Password = client.Password;
            c.UserType = client.UserType;
            _context.Clients.Update(c);
            _context.SaveChanges();
            return c;
        }

        public Client addClient(Client client)
        {
            _context.Clients.Add(client);
            _context.SaveChanges();
            return client;
        }
    }
}
