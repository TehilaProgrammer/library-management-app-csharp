using AutoMapper;
using Library.Core.DTOs;
using Library.Core.Models;
using Library.Core.Service;
using LibraryAPI.Models.Order;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace LibraryAPI.Controllers
{

    public class OrderWithBooks
    {
        public OrderPostModel Order { get; set; }
        public List<BookDto> SelectedBooks { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {

        private readonly IOrderService _orderService;
        private readonly IMapper _mapper;

        public OrderController(IOrderService orderService, IMapper mapper)
        {
            _orderService = orderService;
            _mapper = mapper;
        }



        // GET: api/<OrderController>
        [HttpGet]
        //[Authorize]
        public ActionResult<IEnumerable<OrderDto>> Get()
        {
            var orders = _orderService.GetOrders();
            if (orders == null || !orders.Any())
            {
                return NotFound(); 
            }
            var ordersDTO = _mapper.Map<List<OrderDto>>(orders);
            return Ok(ordersDTO); 
        }


        // GET api/<OrderController>/5
        [HttpGet("{id}")]
        //[Authorize]
        public ActionResult<OrderDto> Get(int id)
        {
            var order = _orderService.GetOrderById(id);
            if (order == null)
            {
                return NotFound(); 
            }
            var orderDTO = _mapper.Map<OrderDto>(order);
            return Ok(orderDTO);
        }


        [HttpGet("byClientId/{id}")]
        //[Authorize]
        public ActionResult<List<OrderDto>> GetByClientId(int id)
        {
            var order = _orderService.GetOrdersByClientId(id);
            if (order == null)
            {
                return NotFound();
            }
            var orderDTO = _mapper.Map<List<OrderDto>>(order);
            return Ok(orderDTO);
        }


        // POST api/<OrderController>
        [HttpPost]
        //[Authorize]
        public ActionResult<OrderDto> Post([FromBody] OrderWithBooks orderWithBooks)
        {
            var order = orderWithBooks.Order;
            var selectedBooks =_mapper.Map<List<Book>>(orderWithBooks.SelectedBooks);
            var orderR = _mapper.Map<Order>(order);
            var o = _orderService.addOrder(orderR, selectedBooks);
            if(o == null)
            {
                return BadRequest();
            }
            var orderDto = _mapper.Map<OrderDto>(o);
            return CreatedAtAction(nameof(Get), orderDto);

        }


        // PUT api/<OrderController>/5
        [HttpPut("{id}")]
        //[Authorize(Roles = "Laibrarian")]

        public ActionResult<OrderDto> Put(int id, [FromBody] OrderPutModel order)
        {
            var orderR = _mapper.Map<Order>(order);
            var o = _orderService.updateOrder(orderR, id);
            if (o == null)
            {
                return BadRequest();
            }
            var orderDto = _mapper.Map<OrderDto>(o);
            return Ok(orderDto);
        }



        // DELETE api/<OrderController>/5
        [HttpDelete("{id}")]
        //[Authorize(Roles = "Laibrarian")]
        public IActionResult Delete(int id)
        {
            var order = _orderService.GetOrderById(id);
            if (order == null)
            {
                return NotFound(); 
            }
            _orderService.DeleteOrder(id);
            return NoContent(); 
        }

    }
}
