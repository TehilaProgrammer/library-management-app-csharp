using AutoMapper;
using Library.Core.DTOs;
using Library.Core.Models;
using Library.Core.Service;
using Library.Service.Service.TrackBooks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace LibraryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NodeController : ControllerBase
    {
        private readonly INodeService _nodeService;
        private readonly IBookService _bookService;
        private readonly IMapper _mapper;


        public NodeController(INodeService nodeService,IBookService bookService, IMapper mapper)
        {
            _nodeService = nodeService;
            _bookService = bookService;
            _mapper = mapper;
        }


        // GET: api/<NodeController>
        [HttpPost]
        //[Authorize(Roles = "Laibrarian")]
        public ActionResult<Queue<Track>> GetByOrder(OrderDto order)
        {
            var orderR=_mapper.Map<Order>(order);
            //בשביל לדעת את הצומת דלפק שלי איפה היא ממוקמת
            Book source = _bookService.GetBookById(10);
            if (source == null)
            {
                return BadRequest("not faund source");
            }
            return Ok(_nodeService.FindTrackByOrder(orderR, source));
        }


        // GET: api/<NodeController>
        [HttpPost("{id}")]
        //[Authorize(Roles = "Laibrarian")]
        public ActionResult<Queue<Track>> GetByListBook(List<Book> books)
        {
            
            //בשביל לדעת את הצומת דלפק שלי איפה היא ממוקמת
            Book source = _bookService.GetBookById(1);
            if (source == null)
            {
                return BadRequest("not faund source");
            }
            return _nodeService.FindTrackByBooks(books, source);
        }


        [HttpGet("schema/{id}")]
        //[Authorize]
        public ActionResult<NodeSummaryDto> Get(int id)
        {
            var node = _nodeService.GetNodeById(id);
            if (node == null)
            {
                return NotFound();
            }
            var nodeDTO = _mapper.Map<NodeSummaryDto>(node);
            return Ok(nodeDTO);
        }


        [HttpGet]
        public ActionResult<IEnumerable<NodeSummaryDto>> GetAllNodes()
        {
            var nodeList = _nodeService.GetAllNodes();
            if (nodeList == null)
            {
                return BadRequest();
            }

            var nodeDTOs = _mapper.Map<List<NodeSummaryDto>>(nodeList);
            return Ok(nodeDTOs);
        }


    }
}
