using Microsoft.AspNetCore.Mvc;
using SmartBook.Application.DTOs.Lotes;
using SmartBook.Application.Interfaces.Services;

namespace SmartBook.Api.Controllers
{
    [Route("api/lotes")]
    [ApiController]
    public class LotesIngresoController : ControllerBase
    {
        private readonly ILoteService _service;

        public LotesIngresoController(ILoteService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpPost]
        public async Task<IActionResult> Create(LoteCreateDTO dto)
        {
            var result = await _service.CreateAsync(dto);
            return Ok(result);
        }
    }
}
