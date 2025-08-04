using Library.Core.Models;
using Microsoft.AspNetCore.Mvc;
using Library.Core.DTOs;
using LibraryAPI.Models.Client;
using AutoMapper;
using Library.Core.Service;
using Library.Service.Service;
using Microsoft.AspNetCore.Authorization;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace LibraryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientController : ControllerBase
    {
        private readonly IClientService _clientService;
        private readonly IMapper _mapper;

        public ClientController(IClientService clientService, IMapper mapper)
        {
            _clientService = clientService;
            _mapper = mapper;
        }


        // GET: api/<ClientController>
        [HttpGet]
        //[Authorize]
        public ActionResult<IEnumerable<ClientDto>> Get()
        {
            var clients = _clientService.GetClients();
            if (clients == null)
            {
                return NotFound();
            }
            var clientsDto = _mapper.Map<List<ClientDto>>(clients);
            return Ok(clientsDto);
        }


        // GET api/<ClientController>/5
        [HttpGet("{id}")]
        //[Authorize]
        public ActionResult<ClientDto> GetClientByEmail([FromBody] LoginModel login)
        {
            var client = _clientService.GetClientByEmail(login.Email);
            if (client == null)
            {
                return NotFound();
            }
            var clientsDto = _mapper.Map<ClientDto>(client);
            return Ok(clientsDto);
        }


        // POST api/<ClientController>
        [HttpPost]
        //[Authorize]
        public ActionResult<ClientDto> Post([FromBody] ClientPostModel client)
        {
            var clientR = _mapper.Map<Client>(client);
            var c = _clientService.addClient(clientR);
            if(c== null)
            {
                return BadRequest();
            }
            var clientDto = _mapper.Map<ClientDto>(c);
            return CreatedAtAction(nameof(Get),clientDto);
        }


        // PUT api/<ClientController>/5
        [HttpPut("{id}")]
        //[Authorize]
        public ActionResult<ClientDto> Put(int id, [FromBody] ClientPutModel client)
        {

            var clientR = _mapper.Map<Client>(client);
            var c = _clientService.updateClient(clientR, id);
            if (c== null)
            {
                return BadRequest();
            }
            var clientDto = _mapper.Map<ClientDto>(c);
            return Ok(clientDto);
        }



        // DELETE api/<ClientController>/5
        [HttpDelete("{id}")]
        //[Authorize(Roles = "Laibrarian")]
        public IActionResult Delete(int id)
        {
            var client = _clientService.GetClientById(id);
            if (client == null)
            {
                return NotFound();
            }
            _clientService.DeleteClient(id);
            return NoContent();
        }
    }
}
