using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Services.AuditModule;
using WebAPI.Models.Common;

namespace WebAPI.Controllers.AuditModule
{
    [ApiController]
    [Route("api/question")]
    public class QuestionController : ControllerBase
    {
        private readonly IQuestionService _questionService;

        public QuestionController(IQuestionService questionService)
        {
            _questionService = questionService;
        }

        private long CurrentUserId =>
            long.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id) ? id : 1;

        [HttpPost("question")]
        public async Task<IActionResult> CreateQuestion([FromBody] AM_Question question)
        {
            var result = await _questionService.CreateQuestionAsync(question, CurrentUserId);
            return result.Status == Status.Success
                ? CreatedAtAction(nameof(GetQuestionById), new { id = question.Id }, result.Data)
                : BadRequest(result);
        }

        [HttpGet("question/{id}")]
        public async Task<IActionResult> GetQuestionById(int id)
        {
            var result = await _questionService.GetQuestionByIdAsync(id);
            return result.Status == Status.Success ? Ok(result.Data) : NotFound(result);
        }

        [HttpGet("section/{sectionId}/questions")]
        public async Task<IActionResult> GetQuestionsBySection(int sectionId)
        {
            var result = await _questionService.GetQuestionsBySectionAsync(sectionId);
            return Ok(result.Data);
        }

        [HttpGet("chapter/{chapterId}/questions")]
        public async Task<IActionResult> GetQuestionsByChapter(int chapterId)
        {
            var result = await _questionService.GetQuestionsByChapterAsync(chapterId);
            return Ok(result.Data);
        }

        [HttpGet("standard/{standardId}/questions")]
        public async Task<IActionResult> GetQuestionsByStandard(int standardId)
        {
            var result = await _questionService.GetQuestionsByStandardAsync(standardId);
            return Ok(result.Data);
        }

        [HttpPut("question/{id}")]
        public async Task<IActionResult> UpdateQuestion(int id, [FromBody] AM_Question question)
        {
            var result = await _questionService.UpdateQuestionAsync(id, question, CurrentUserId);
            return result.Status == Status.Success ? Ok(result.Data) : BadRequest(result);
        }

        [HttpDelete("question/{id}")]
        public async Task<IActionResult> DeleteQuestion(int id)
        {
            var result = await _questionService.DeleteQuestionAsync(id);
            return result.Status == Status.Success ? NoContent() : NotFound(result);
        }

        [HttpPost("section/{sectionId}/questions/reorder")]
public async Task<IActionResult> ReorderSectionQuestions(int sectionId, [FromBody] List<int> questionIds)
{
    var result = await _questionService.ReorderQuestionsBySectionAsync(sectionId, questionIds);
    return result.Status == Status.Success ? Ok(result.Message) : BadRequest(result.Message);
}

[HttpPost("chapter/{chapterId}/questions/reorder")]
public async Task<IActionResult> ReorderChapterQuestions(int chapterId, [FromBody] List<int> questionIds)
{
    var result = await _questionService.ReorderQuestionsByChapterAsync(chapterId, questionIds);
    return result.Status == Status.Success ? Ok(result.Message) : BadRequest(result.Message);
}

[HttpPost("standard/{standardId}/questions/reorder")]
public async Task<IActionResult> ReorderStandardQuestions(int standardId, [FromBody] List<int> questionIds)
{
    var result = await _questionService.ReorderQuestionsByStandardAsync(standardId, questionIds);
    return result.Status == Status.Success ? Ok(result.Message) : BadRequest(result.Message);
}

        [HttpGet("template/{templateId}/compliance-metrics")]
        public async Task<IActionResult> GetQuestionComplianceMetricData(int templateId)
        {
            var result = await _questionService.GetQuestionComplianceMetricDataAsync(templateId);
            return result.Status == Status.Success ? Ok(result.Data) : BadRequest(result.Message);
        }

        [HttpGet("question/{questionId}/with-compliance")]
        public async Task<IActionResult> GetQuestionWithCompliance(int questionId)
        {
            var result = await _questionService.GetQuestionWithCompliance(questionId);
            return result.Status == Status.Success ? Ok(result.Data) : NotFound(result);
        }
    }
}