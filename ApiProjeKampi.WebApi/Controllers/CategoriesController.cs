using ApiProjeKampi.WebApi.Context;
using ApiProjeKampi.WebApi.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiProjeKampi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {

        //bunu API Controller - Empty ile isim verdik ilerledik.
        private readonly ApiContext _context;

        //Constructor olşuturdurk / _context;hemen imleç yanında iken ctrl + . iken çıkar
        //Not eğer Constructor alındıysa Registration oda program.cs gelinir. builder.Services.AddDbContext<ApiContext>();
        public CategoriesController(ApiContext context)
        {
            _context = context;
        }

        //swagger ile görünteleme vs yapabiliriz.
        //ekleme için bu 
        [HttpPost]
        public IActionResult CreateCategory(Category category)
        {
            _context.Categories.Add(category);
            _context.SaveChanges();
            return Ok("Kategori Ekleme İşlemi Başarılı");
        }

        //listeleme
        [HttpGet]
        public IActionResult CategoryList()
        {
            var values = _context.Categories.ToList();
            return Ok(values);
        }

        //silme
        [HttpDelete]
        public IActionResult DeleteCategory(int id)
        {
            var valueId = _context.Categories.Find(id);
            _context.Categories.Remove(valueId);
            _context.SaveChanges();
            return Ok("Kategori silme işlemi başarılı");
        }

        //arama
        //[HttpGet] 1 kez kullanılsaydı direk [HttpGet] yterliydi 2 kez olduğu için  [HttpGet("GetCategory")] yazdık GetCategory = metot ismi olması zorunlu
        [HttpGet("GetCategory")]
        public IActionResult GetCategory(int id)
        {
            var value = _context.Categories.Find(id);
            return Ok(value);
        }

        //Güncelleem için
        [HttpPut]
        public IActionResult UpdateCategory(Category category)
        {
            _context.Categories.Update(category);
            _context.SaveChanges();
            return Ok("Kategori Günceleme İşlemi Başarılı");
        }

    }
}
