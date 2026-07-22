using Microsoft.AspNetCore.Mvc;
using VoucherAI.Models;
using VoucherAI.Services;

namespace VoucherAI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportController : ControllerBase
    {
        private readonly AIService _aiService;
        private readonly ReportService _reportService;
        private readonly DatabaseService _databaseService;

        public ReportController(
            AIService aiService,
            ReportService reportService,
            DatabaseService databaseService)
        {
            _aiService = aiService;
            _reportService = reportService;
            _databaseService = databaseService;
        }

        [HttpPost("generate")]
        public async Task<IActionResult> GenerateReport(
            [FromBody] PromptRequest request)
        {
            try
            {
                // STEP 1 - AI generates SQL
                var queryResult = await _aiService
                    .GenerateSqlAsync(request.Prompt);

                // STEP 2 - Run SQL on database
                var data = await _databaseService
                    .RunQueryAsync(queryResult.Sql);

                // STEP 3 - Return excel or json
                if (queryResult.Format?.ToLower() == "excel")
                {
                    var excelBytes = _reportService
                        .GenerateExcel(data);

                    return File(
                        excelBytes,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "VoucherReport.xlsx");
                }

                return Ok(new
                {
                    success = true,
                    prompt = request.Prompt,
                    generatedSql = queryResult.Sql,
                    totalRecords = data.Count,
                    data = data
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
    }
}