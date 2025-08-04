using AutoMapper;
using Library.Core.DTOs;
using Library.Core.Models;
using Library.Core.Repository;
using Library.Core.Service;
using LibraryAPI.Models.Category;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace LibraryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        private readonly IMapper _mapper;
        public CategoryController(ICategoryService categoryService, IMapper mapper)
        {
            _categoryService = categoryService;
            _mapper = mapper;
        }

        // GET: api/<CategoryController>
        [HttpGet]
       //[Authorize]

        public ActionResult<IEnumerable<CategoryDto>> Get()
        {
            var Category=_categoryService.GetCategories();
            if(Category == null)
            {
                return NotFound();
            }
            var CetegoryDto = _mapper.Map<List<CategoryDto>>(Category);
            return Ok(CetegoryDto);
        }

        // GET api/<CategoryController>/5
        [HttpGet("{id}")]
        //[Authorize]

        public ActionResult<CategoryDto> Get(int id)
        {
            var Category = _categoryService.GetCategoryById(id);
            if(Category == null)
            {
                return NotFound();
            }
            var CetegoryDto = _mapper.Map<CategoryDto>(Category);
            return Ok(CetegoryDto);
        }

        // POST api/<CategoryController>
        [HttpPost]
        //[Authorize(Roles = "Laibrarian")]

        public ActionResult<CategoryDto> Post([FromBody] CategoryPostModel category)
        {
            var categoryEntity = _mapper.Map<Category>(category);
            var result = _categoryService.addCategory(categoryEntity);
            if (result == null)
            {
                return BadRequest("Failed to add the category"); 
            }
            var categoryDto = _mapper.Map<CategoryDto>(result);
            return CreatedAtAction(nameof(Get), categoryDto); 
        }


        // PUT api/<CategoryController>/5
        [HttpPut("{id}")]
        //[Authorize(Roles = "Laibrarian")]

        public ActionResult<CategoryDto> Put(int id, [FromBody] CategoryPostModel category)
        {
            var categoryEntity = _mapper.Map<Category>(category);
            var updatedCategory = _categoryService.updateCategory(categoryEntity, id);
            if (updatedCategory == null)
            {
                return BadRequest();
            }
            var categoryDto = _mapper.Map<CategoryDto>(updatedCategory);
            return Ok(categoryDto);
        }


        // DELETE api/<CategoryController>/5
        [HttpDelete("{id}")]
        //[Authorize(Roles = "Laibrarian")]

        public IActionResult Delete(int id)
        {
            var category = _categoryService.GetCategoryById(id);
            if (category == null)
            {
                return NotFound(); 
            }
            _categoryService.DeleteCategory(id);
            return NoContent();
        }

    }
}
