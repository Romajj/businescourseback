// using System.Net.Http.Headers;
// using System.Text;
// using System.Text.Json;
// using businessKyrsBack.Database;
// using businessKyrsBack.Endpoints;
// using businessKyrsBack.Extensions;
// using businessKyrsBack.Courses.Entities;
// using MediatR;
// using Microsoft.EntityFrameworkCore;
//
// namespace businessKyrsBack.AI.Queries.GetCourseAiAnalysis
// {
//     public record GetCourseAiAnalysis(string CourseId, string UserId)
//         : IHttpRequestInterface<FrontCourseResponse>;
//
//     public class Handler : IRequestHandler<GetCourseAiAnalysis, Response<FrontCourseResponse>>
//     {
//         private readonly ApplicationDbContext _context;
//         private readonly HttpClient _httpClient;
//         private readonly IConfiguration _config;
//
//         public Handler(ApplicationDbContext context, IHttpClientFactory httpClientFactory, IConfiguration config)
//         {
//             _context = context;
//             _httpClient = httpClientFactory.CreateClient();
//             _config = config;
//         }
//
//         public async Task<Response<FrontCourseResponse>> Handle(GetCourseAiAnalysis request, CancellationToken cancellationToken)
//         {
//             var course = await _context.Courses
//                 .Include(c => c.Modules)
//                 .Include(c => c.Answers)
//                 .FirstOrDefaultAsync(c => c.Id == request.CourseId, cancellationToken);
//
//             var user = await _context.Users
//                 .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);
//
//             if (course == null || user == null)
//                 return ErrorResponses.NotFound<FrontCourseResponse>("Курс або користувач не знайдені.");
//
//             var courseSummary = ExtractCourseSummary(course, user);
//
//             var frontSchema = new
//             {
//                 id = "string",
//                 title = "string",
//                 badge = "string",
//                 resultPercent = 0,
//                 passPercent = 0,
//                 formedConcepts = "string",
//                 completedAt = "ISO Date",
//                 modules = new[]
//                 {
//                     new { title = "string", desc = "string", level = "string", progress = 0 }
//                 },
//                 answers = new[]
//                 {
//                     new { q = "string", topic = "string", status = "ok|wrong" }
//                 },
//                 recommendations = new[] { "string" }
//             };
//
//             string systemPrompt = @"
//                 Ви — аналітик навчальної платформи. 
//                 Ваше завдання — проаналізувати дані курсу та відповіді користувача,
//                 і повернути результат у форматі, який очікує інтерфейс користувача.
//                 Поверніть лише валідний JSON без коментарів або пояснень.
//             ";
//
//             string userPrompt = $@"
//                 Ось дані користувача і курсу:
//                 {JsonSerializer.Serialize(courseSummary, new JsonSerializerOptions { WriteIndented = true })}
//
//                 Формат відповіді (schema), який потрібно використати:
//                 {JsonSerializer.Serialize(frontSchema, new JsonSerializerOptions { WriteIndented = true })}
//                 ";
//
//             var payload = new
//             {
//                 model = "gpt-4o-mini",
//                 temperature = 0.2,
//                 response_format = new { type = "json_object" },
//                 messages = new[]
//                 {
//                     new { role = "system", content = systemPrompt },
//                     new { role = "user", content = userPrompt }
//                 }
//             };
//
//             var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
//             _httpClient.DefaultRequestHeaders.Authorization =
//                 new AuthenticationHeaderValue("Bearer", _config["OpenAI:ApiKey"]);
//
//             var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content, cancellationToken);
//             string rawResult = await response.Content.ReadAsStringAsync(cancellationToken);
//
//             if (!response.IsSuccessStatusCode)
//                 return ErrorResponses.ServerError<FrontCourseResponse>($"Помилка OpenAI: {rawResult}");
//
//             using var jsonDoc = JsonDocument.Parse(rawResult);
//             var messageContent = jsonDoc.RootElement
//                 .GetProperty("choices")[0]
//                 .GetProperty("message")
//                 .GetProperty("content")
//                 .GetString();
//
//             if (string.IsNullOrWhiteSpace(messageContent))
//                 return ErrorResponses.ServerError<FrontCourseResponse>("Порожня відповідь від OpenAI.");
//
//             FrontCourseResponse? aiCourse;
//             try
//             {
//                 aiCourse = JsonSerializer.Deserialize<FrontCourseResponse>(messageContent);
//             }
//             catch
//             {
//                 return ErrorResponses.ServerError<FrontCourseResponse>("Помилка парсингу JSON-відповіді від OpenAI.");
//             }
//
//             // 8. Повернення даних для фронтенду
//             return SuccessResponses.Ok(aiCourse);
//         }
//
//         private object ExtractCourseSummary(Course course, User user)
//         {
//             return new
//             {
//                 courseId = course.Id,
//                 courseTitle = course.Title,
//                 userName = user.FullName,
//                 userEmail = user.Email,
//                 progress = course.ResultPercent,
//                 passPercent = course.PassPercent,
//                 completedAt = course.CompletedAt,
//                 summary = new
//                 {
//                     modules = course.Modules.Select(m => new
//                     {
//                         title = m.Title,
//                         desc = m.Description,
//                         progress = m.Progress,
//                         level = m.Level
//                     }),
//                     answers = course.Answers.Select(a => new
//                     {
//                         question = a.Question,
//                         topic = a.Topic,
//                         status = a.Status
//                     }),
//                     formedConcepts = course.FormedConcepts
//                 }
//             };
//         }
//     }
//
//     public class FrontCourseResponse
//     {
//         public string Id { get; set; }
//         public string Title { get; set; }
//         public string Badge { get; set; }
//         public int ResultPercent { get; set; }
//         public int PassPercent { get; set; }
//         public string FormedConcepts { get; set; }
//         public DateTime CompletedAt { get; set; }
//         public List<FrontModule> Modules { get; set; }
//         public List<FrontAnswer> Answers { get; set; }
//         public List<string> Recommendations { get; set; }
//     }
//
//     public class FrontModule
//     {
//         public string Title { get; set; }
//         public string Desc { get; set; }
//         public string Level { get; set; }
//         public int Progress { get; set; }
//     }
//
//     public class FrontAnswer
//     {
//         public string Q { get; set; }
//         public string Topic { get; set; }
//         public string Status { get; set; } // ok | wrong
//     }
// }
