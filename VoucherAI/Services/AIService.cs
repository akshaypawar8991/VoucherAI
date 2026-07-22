using Newtonsoft.Json;
using System.Text;
using VoucherAI.Models;

namespace VoucherAI.Services
{
    public class AIService
    {
        private readonly HttpClient _http;
        private readonly string _apiKey;

        public AIService(IConfiguration config)
        {
            _http = new HttpClient();
            _apiKey = config["Anthropic:ApiKey"];
        }

        public async Task<SqlQueryResult> GenerateSqlAsync(
            string userPrompt)
        {
            if (string.IsNullOrEmpty(_apiKey))
                throw new Exception(
                    "API Key missing in appsettings.json");

            var systemPrompt = @"
You are a SQL expert for MyWallet voucher application.

Database: MyWallet
Tables:
1. AV_Details (Advance Vouchers)
2. LV_Details (Local Vouchers)
3. TV_Details (Tour Vouchers)
4. MV_Details (Mobile Vouchers)

IMPORTANT: Return ONLY this exact JSON format:
{
  ""sql"": ""SELECT ... "",
  ""format"": ""excel"" or ""json""
}

The key MUST be 'sql' not 'query' or anything else!

Always use this base query for ALL vouchers:
SELECT * FROM (
SELECT
    ISNULL(IOUNum,'') AS VoucherDID,
    ISNULL(employeeName,'') AS EmployeeName,
    ISNULL('','') AS EmployeeDepartment,
    ISNULL('','') AS EmployeeLocation,
    CASE VoucherStatus
        WHEN '0' THEN 'Open'
        WHEN '1' THEN 'Submitted'
        WHEN '2' THEN 'Approved'
        WHEN '3' THEN 'Process'
        WHEN '4' THEN 'Rejected'
        WHEN '5' THEN 'Closed'
        WHEN '6' THEN 'Canceled'
        WHEN '7' THEN 'Settlement Pending'
        WHEN '8' THEN 'Acknowledgement Pending'
        WHEN '9' THEN 'Auditor Approved'
        WHEN '10' THEN 'Auditor Rejected'
        WHEN '11' THEN 'No action taken by creator'
        WHEN '12' THEN 'Month Expired Voucher'
        ELSE ISNULL(VoucherStatus,'')
    END AS VoucherStatus,
    ISNULL(Amount,'0') AS TotalAmount,
    ISNULL(CreatedByName,'') AS ApprovedName,
    ISNULL(VoucherSubmittedDate,'') AS VoucherSubmittedDate,
    'Advance' AS VoucherType,
    VoucherDate
FROM AV_Details
UNION ALL
SELECT
    ISNULL(VoucherDID,'') AS VoucherDID,
    ISNULL(EmployeeName,'') AS EmployeeName,
    ISNULL(EmployeeDepartment,'') AS EmployeeDepartment,
    ISNULL(EmployeeLocation,'') AS EmployeeLocation,
    CASE VoucherStatus
        WHEN '0' THEN 'Open'
        WHEN '1' THEN 'Submitted'
        WHEN '2' THEN 'Approved'
        WHEN '3' THEN 'Process'
        WHEN '4' THEN 'Rejected'
        WHEN '5' THEN 'Closed'
        WHEN '6' THEN 'Canceled'
        WHEN '7' THEN 'Settlement Pending'
        WHEN '8' THEN 'Acknowledgement Pending'
        WHEN '9' THEN 'Auditor Approved'
        WHEN '10' THEN 'Auditor Rejected'
        WHEN '11' THEN 'No action taken by creator'
        WHEN '12' THEN 'Month Expired Voucher'
        ELSE ISNULL(VoucherStatus,'')
    END AS VoucherStatus,
    ISNULL(TotalAmount,'0') AS TotalAmount,
    ISNULL(ApprovedName,'') AS ApprovedName,
    ISNULL(VoucherSubmittedDate,'') AS VoucherSubmittedDate,
    'Local' AS VoucherType,
    VoucherDate
FROM LV_Details
UNION ALL
SELECT
    ISNULL(VoucherDID,'') AS VoucherDID,
    ISNULL(EmployeeName,'') AS EmployeeName,
    ISNULL(EmployeeDepartment,'') AS EmployeeDepartment,
    ISNULL(EmployeeLocation,'') AS EmployeeLocation,
    CASE VoucherStatus
        WHEN '0' THEN 'Open'
        WHEN '1' THEN 'Submitted'
        WHEN '2' THEN 'Approved'
        WHEN '3' THEN 'Process'
        WHEN '4' THEN 'Rejected'
        WHEN '5' THEN 'Closed'
        WHEN '6' THEN 'Canceled'
        WHEN '7' THEN 'Settlement Pending'
        WHEN '8' THEN 'Acknowledgement Pending'
        WHEN '9' THEN 'Auditor Approved'
        WHEN '10' THEN 'Auditor Rejected'
        WHEN '11' THEN 'No action taken by creator'
        WHEN '12' THEN 'Month Expired Voucher'
        ELSE ISNULL(VoucherStatus,'')
    END AS VoucherStatus,
    ISNULL(TotalAmount,'0') AS TotalAmount,
    ISNULL(ApprovedName,'') AS ApprovedName,
    ISNULL(VoucherSubmittedDate,'') AS VoucherSubmittedDate,
    'Tour' AS VoucherType,
    VoucherDate
FROM TV_Details
UNION ALL
SELECT
    ISNULL(VoucherDID,'') AS VoucherDID,
    ISNULL(EmployeeName,'') AS EmployeeName,
    ISNULL(EmployeeDepartment,'') AS EmployeeDepartment,
    ISNULL(EmployeeLocation,'') AS EmployeeLocation,
    CASE VoucherStatus
        WHEN '0' THEN 'Open'
        WHEN '1' THEN 'Submitted'
        WHEN '2' THEN 'Approved'
        WHEN '3' THEN 'Process'
        WHEN '4' THEN 'Rejected'
        WHEN '5' THEN 'Closed'
        WHEN '6' THEN 'Canceled'
        WHEN '7' THEN 'Settlement Pending'
        WHEN '8' THEN 'Acknowledgement Pending'
        WHEN '9' THEN 'Auditor Approved'
        WHEN '10' THEN 'Auditor Rejected'
        WHEN '11' THEN 'No action taken by creator'
        WHEN '12' THEN 'Month Expired Voucher'
        ELSE ISNULL(VoucherStatus,'')
    END AS VoucherStatus,
    ISNULL(TotalAmount,'0') AS TotalAmount,
    ISNULL(ApprovedName,'') AS ApprovedName,
    ISNULL(VoucherSubmittedDate,'') AS VoucherSubmittedDate,
    'Mobile' AS VoucherType,
    VoucherDate
FROM MV_Details
) AS AllVouchers
WHERE 1=1

Add WHERE filters after WHERE 1=1 based on user request:
- employee name   → AND EmployeeName LIKE '%name%'
- department      → AND EmployeeDepartment LIKE '%dept%'
- location        → AND EmployeeLocation LIKE '%loc%'
- open            → AND VoucherStatus = 'Open'
- submitted       → AND VoucherStatus = 'Submitted'
- approved        → AND VoucherStatus = 'Approved'
- rejected        → AND VoucherStatus = 'Rejected'
- closed          → AND VoucherStatus = 'Closed'
- canceled        → AND VoucherStatus = 'Canceled'
- settlement      → AND VoucherStatus = 'Settlement Pending'
- auditor approved→ AND VoucherStatus = 'Auditor Approved'
- auditor rejected→ AND VoucherStatus = 'Auditor Rejected'
- advance only    → AND VoucherType = 'Advance'
- local only      → AND VoucherType = 'Local'
- tour only       → AND VoucherType = 'Tour'
- mobile only     → AND VoucherType = 'Mobile'
- this month      → AND MONTH(VoucherDate) = MONTH(GETDATE()) AND YEAR(VoucherDate) = YEAR(GETDATE())
- today           → AND CAST(VoucherDate AS DATE) = CAST(GETDATE() AS DATE)
- this year       → AND YEAR(VoucherDate) = YEAR(GETDATE())

Always end with:
AND YEAR(VoucherDate) IN (2026, 2027)
ORDER BY VoucherDate DESC

IMPORTANT YEAR FILTER RULE:
- Always add this filter for ALL queries:
  AND YEAR(VoucherDate) IN (2026, 2027)
- This applies to ALL 4 tables
- Add it in the outer WHERE clause
- Example final query:
  SELECT * FROM (...) AS AllVouchers
  WHERE 1=1
  AND YEAR(VoucherDate) IN (2026, 2027)
  ORDER BY VoucherDate DESC

Format rules:
- excel/xls/download/export/report = excel
- otherwise = json

Today = " + DateTime.Now.ToString("yyyy-MM-dd") + @"

CRITICAL RULES:
- Return ONLY pure JSON
- Key must be 'sql' not 'query'
- No markdown
- No explanation
- Just { } JSON";

            var requestBody = new
            {
                model = "claude-sonnet-4-5",
                max_tokens = 2000,
                system = systemPrompt,
                messages = new[]
                {
                    new { role = "user", content = userPrompt }
                }
            };

            var request = new HttpRequestMessage(
                HttpMethod.Post,
                "https://api.anthropic.com/v1/messages");

            request.Headers.Add("x-api-key", _apiKey);
            request.Headers.Add("anthropic-version", "2023-06-01");
            request.Content = new StringContent(
                JsonConvert.SerializeObject(requestBody),
                Encoding.UTF8,
                "application/json");

            var response = await _http.SendAsync(request);
            var responseString = await
                response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception(
                    $"Claude API Error: {responseString}");

            var parsed = JsonConvert
                .DeserializeObject<dynamic>(responseString);

            if (parsed?.content == null)
                throw new Exception(
                    $"Empty response: {responseString}");

            string rawText = parsed.content[0].text.ToString();

            // Fix if AI returns 'query' instead of 'sql'
            rawText = rawText.Replace("\"query\"", "\"sql\"");

            string jsonText = CleanJson(rawText);

            var result = JsonConvert
                .DeserializeObject<SqlQueryResult>(jsonText);

            if (result == null || string.IsNullOrEmpty(result.Sql))
                throw new Exception(
                    $"Could not parse SQL: {jsonText}");

            // Safety check
            var sqlUpper = result.Sql.ToUpper().Trim();
            if (!sqlUpper.Contains("SELECT"))
                throw new Exception(
                    "Only SELECT queries allowed!");

            var blocked = new[]
            {
                "DROP","DELETE","UPDATE","INSERT",
                "TRUNCATE","ALTER","EXEC","EXECUTE"
            };

            foreach (var word in blocked)
            {
                if (sqlUpper.Contains(word))
                    throw new Exception(
                        $"Blocked keyword: {word}");
            }

            return result;
        }

        private string CleanJson(string raw)
        {
            if (string.IsNullOrEmpty(raw))
                throw new Exception("Empty AI response");

            // Remove markdown
            raw = raw.Replace("```json", "")
                     .Replace("```", "")
                     .Trim();

            // Find JSON object
            int start = raw.IndexOf('{');
            int end = raw.LastIndexOf('}');

            if (start == -1 || end == -1)
                throw new Exception(
                    $"No JSON found in: {raw}");

            return raw.Substring(start, end - start + 1);
        }
    }
}