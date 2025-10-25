using AIDatabaseAssistant.Models;
using AIDatabaseAssistant.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.Contracts;

namespace AIDatabaseAssistant.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AIAssistantController : ControllerBase
    {
        private readonly LlmService _llmService;
        private readonly QueryService _queryService;
        public AIAssistantController(LlmService llmService, QueryService queryService)
        {
            _llmService = llmService;
            _queryService = queryService;
        }

        [HttpPost]
        public async Task<IActionResult> Ask([FromBody] QueryRequest request)
        {
            var schema = "Products([Name],ProductId,ProductName)";
            var sql = await _llmService.GenerateSqlAsync(request.Question, schema);
            var result = await _queryService.ExecuteQueryAsync(sql);
            return Ok(new
            {
                question = request.Question,
                generatedSql = sql,
                result = result
            });
        }
    }
}
