using ComputerManager.DTOs;
using ComputerManager.Services;
using Microsoft.AspNetCore.Mvc;

namespace ComputerManager.Controllers
{
    [ApiController]
    [Route("api/pcs")]
    public class PcsController : ControllerBase
    {
        private readonly PcService _service;

        public PcsController(PcService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var pcs = await _service.GetAllAsync();
            return Ok(pcs);
        }

        [HttpGet("{id}/components")]
        public async Task<IActionResult> GetComponents(int id)
        {
            var components = await _service.GetComponentsByPcIdAsync(id);
            if (components == null) return NotFound();
            return Ok(components);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PcCreateDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] PcUpdateDto dto)
        {
            var result = await _service.UpdateAsync(id, dto);
            if (result == null) return NotFound();
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
