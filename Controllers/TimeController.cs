using Microsoft.AspNetCore.Mvc;
using TimeAssignmentAPI.Application;
using TimeAssignmentAPI.Domain;
using TimeAssignmentAPI.Services;

namespace TimeAssignmentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TimeController : ControllerBase
    {
        private readonly ITimeRepository _repo;
        private readonly EncryptionService _encryptionService;

        public TimeController(ITimeRepository repo,EncryptionService encryptionService)
        {
            _repo = repo;
            _encryptionService = encryptionService;
        }

        [HttpGet("Encode")]
        public IActionResult Encode(string text)
        {
            return Ok(_encryptionService.Encrypt(text));
        }

      
        [HttpPost("Decode")]
        public IActionResult DecodeList([FromBody] List<string> values)
        {
            var result = values.Select(v => _encryptionService.Decrypt(v)).ToList();
            return Ok(result);
        }

        [HttpPost("GetTimeA")]
        public async Task<IActionResult> GetTimeA(TimeRequest request)
        {
            var result = await _repo.GetTimePlain(request);
            return Ok(result);
        }

        [HttpPost("GetTimeB")]
        public async Task<IActionResult> GetTimeB(TimeRequest request)
        {
            var result = await _repo.GetTimeEncrypted(request);
            return Ok(result);
        }

        //[HttpPost("GetTime")]
        //public async Task<IActionResult> GetTime(TimeRequest request)
        //{
        //    //var data = await _repo.GetTime(request);
        //    //return Ok(data);

        //    try
        //    {
        //        var result = await _repo.GetTime(request);
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new { message = ex.Message });
        //    }

        //}
    }
}