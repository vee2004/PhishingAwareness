using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using PhishingAwareness.Models;
using PhishingAwareness.Services;

namespace PhishingAwareness.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PhishingAwarenessController : ControllerBase
    {
        private readonly PhishingAwarenessService _service;

        public PhishingAwarenessController(PhishingAwarenessService service)
        {
            _service = service;
        }

        [HttpPost("save-user-input")]
        public IActionResult SaveUserInput([FromBody] UserInputModel input)
        {
            try
            {
                _service.SaveUserInput(input);
                return Ok(new { Message = "User input saved successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpGet("get-video-id/{instanceId}")]
        public IActionResult GetVideoID(int instanceId)
        {
            try
            {
                int videoId = _service.GetVideoID(instanceId);
                return Ok(new { VideoID = videoId });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpGet("get-video-details/{vid}/{masterId}")]
        public ActionResult<IEnumerable<VideoDetailsModel>> GetVideoDetails(int vid, int masterId)
        {
            try
            {
                var videoDetails = _service.GetVideoDetails(vid, masterId);
                return Ok(videoDetails);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
    }
}