using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RaceDayWebApp.Models;
using System.Net;
using System.Security.Claims;

namespace RaceDayWebApp.Controllers
{
    [Route("[controller]")]
    public class ParticipantController : Controller
    {
        // I use this client to communicate with the RaceDay API.
        private readonly HttpClient _client;

        public ParticipantController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("RaceDayDBAPI");
        }

        private string? BuildApiImageUrl(string? imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
            {
                return null;
            }

            return new Uri(_client.BaseAddress!, imageUrl).ToString();
        }

        [Authorize(Roles = "Participant")]
        [HttpGet]
        public async Task<IActionResult> Events()
        {
            string? authCookie = Request.Cookies["RaceDayAuth"];
            string? userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(authCookie) ||
                !int.TryParse(userIdClaim, out int userId))
            {
                return RedirectToAction("Login", "Auth");
            }

            ParticipantApiResponse? participant = await GetCurrentParticipantAsync(authCookie, userId);
            if (participant == null)
            {
                return NotFound("A participant profile could not be found for this account.");
            }

            List<ParticipantEventResponse>? events =
                await GetApiListAsync<ParticipantEventResponse>("api/Event", authCookie);
            List<ParticipantEventCategoryApiResponse>? eventCategories =
                await GetApiListAsync<ParticipantEventCategoryApiResponse>("api/EventCategories", authCookie);
            List<ParticipantCategoryApiResponse>? categories =
                await GetApiListAsync<ParticipantCategoryApiResponse>("api/Category", authCookie);
            List<ParticipantEnrollmentResponse>? enrollments =
                await GetApiListAsync<ParticipantEnrollmentResponse>("api/Enrollment", authCookie);

            if (events == null || eventCategories == null || categories == null || enrollments == null)
            {
                return StatusCode(500, "The event information could not be loaded.");
            }

            HashSet<int> enrolledCategoryIds = enrollments
                .Where(item => item.ParticipantId == participant.ParticipantId)
                .Select(item => item.EventCategoriesId)
                .ToHashSet();
            Dictionary<int, string> categoryNames = categories
                .ToDictionary(item => item.CategoryId, item => item.CategoryName);

            ParticipantEventsViewModel viewModel = new ParticipantEventsViewModel();
            foreach (ParticipantEventResponse eventItem in events.OrderBy(item => item.EventDate))
            {
                ParticipantAvailableEvent availableEvent = new ParticipantAvailableEvent
                {
                    EventId = eventItem.EventId,
                    EventName = eventItem.EventName,
                    Description = eventItem.Description,
                    EventDate = eventItem.EventDate,
                    BannerUrl = BuildApiImageUrl(eventItem.BannerUrl)
                };

                foreach (ParticipantEventCategoryApiResponse eventCategory in eventCategories
                    .Where(item => item.EventId == eventItem.EventId))
                {
                    categoryNames.TryGetValue(eventCategory.CategoryId, out string? categoryName);
                    availableEvent.Categories.Add(new ParticipantEventCategoryOption
                    {
                        EventCategoriesId = eventCategory.EventCategoriesId,
                        CategoryId = eventCategory.CategoryId,
                        CategoryName = categoryName ?? $"Category {eventCategory.CategoryId}",
                        IsEnrolled = enrolledCategoryIds.Contains(eventCategory.EventCategoriesId)
                    });
                }

                viewModel.Events.Add(availableEvent);
            }

            viewModel.Message = TempData["EnrollmentMessage"]?.ToString();
            return View(viewModel);
        }

        [Authorize(Roles = "Participant")]
        [HttpPost("Enrol")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enrol(int eventCategoriesId)
        {
            string? authCookie = Request.Cookies["RaceDayAuth"];
            string? userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(authCookie) ||
                !int.TryParse(userIdClaim, out int userId))
            {
                return RedirectToAction("Login", "Auth");
            }

            ParticipantApiResponse? participant = await GetCurrentParticipantAsync(authCookie, userId);
            if (participant == null)
            {
                return NotFound();
            }

            List<ParticipantEnrollmentResponse>? enrollments =
                await GetApiListAsync<ParticipantEnrollmentResponse>("api/Enrollment", authCookie);
            if (enrollments?.Any(item => item.ParticipantId == participant.ParticipantId &&
                                         item.EventCategoriesId == eventCategoriesId) == true)
            {
                TempData["EnrollmentMessage"] = "You are already enrolled in this category.";
                return RedirectToAction(nameof(Events));
            }

            ParticipantEnrollmentRequest request = new ParticipantEnrollmentRequest
            {
                ParticipantId = participant.ParticipantId,
                EventCategoriesId = eventCategoriesId,
                EnrollmentDate = DateTime.Now
            };

            HttpRequestMessage enrollmentRequest = new HttpRequestMessage(HttpMethod.Post, "api/Enrollment")
            {
                Content = JsonContent.Create(request)
            };
            enrollmentRequest.Headers.Add("Cookie", $"RaceDayAuth={authCookie}");
            HttpResponseMessage response = await _client.SendAsync(enrollmentRequest);

            TempData["EnrollmentMessage"] = response.IsSuccessStatusCode
                ? "You have been enrolled successfully."
                : "The enrolment could not be completed.";

            return RedirectToAction(nameof(Events));
        }

        private async Task<ParticipantApiResponse?> GetCurrentParticipantAsync(string authCookie, int userId)
        {
            List<ParticipantApiResponse>? participants =
                await GetApiListAsync<ParticipantApiResponse>("api/Participant", authCookie);
            return participants?.FirstOrDefault(item => item.UserId == userId);
        }

        private async Task<List<T>?> GetApiListAsync<T>(string route, string authCookie)
        {
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, route);
            request.Headers.Add("Cookie", $"RaceDayAuth={authCookie}");
            HttpResponseMessage response = await _client.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<List<T>>();
        }

        [Authorize(Roles = "Participant")]
        [HttpPost("UploadProfilePicture")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadProfilePicture(IFormFile? picture)
        {
            string? authCookie = Request.Cookies["RaceDayAuth"];
            string? userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(authCookie) ||
                !int.TryParse(userIdClaim, out int userId))
            {
                return RedirectToAction("Login", "Auth");
            }

            if (picture == null || picture.Length == 0)
            {
                TempData["ProfilePictureError"] = "Please select a profile picture.";
                return RedirectToAction(nameof(Profile));
            }

            HttpRequestMessage participantRequest = new HttpRequestMessage(
                HttpMethod.Get,
                "api/Participant");
            participantRequest.Headers.Add("Cookie", $"RaceDayAuth={authCookie}");
            HttpResponseMessage participantResponse = await _client.SendAsync(participantRequest);
            if (!participantResponse.IsSuccessStatusCode)
            {
                return StatusCode((int)participantResponse.StatusCode);
            }

            List<ParticipantApiResponse>? participants =
                await participantResponse.Content.ReadFromJsonAsync<List<ParticipantApiResponse>>();
            ParticipantApiResponse? participant = participants?
                .FirstOrDefault(item => item.UserId == userId);
            if (participant == null)
            {
                return NotFound();
            }

            using MultipartFormDataContent pictureContent = new MultipartFormDataContent();
            StreamContent imageContent = new StreamContent(picture.OpenReadStream());
            imageContent.Headers.ContentType =
                new System.Net.Http.Headers.MediaTypeHeaderValue(picture.ContentType);
            pictureContent.Add(imageContent, "picture", picture.FileName);

            HttpRequestMessage uploadRequest = new HttpRequestMessage(
                HttpMethod.Post,
                $"api/Participant/{participant.ParticipantId}/profile-picture")
            {
                Content = pictureContent
            };
            uploadRequest.Headers.Add("Cookie", $"RaceDayAuth={authCookie}");
            HttpResponseMessage uploadResponse = await _client.SendAsync(uploadRequest);

            if (!uploadResponse.IsSuccessStatusCode)
            {
                TempData["ProfilePictureError"] = "The profile picture could not be uploaded.";
            }
            else
            {
                TempData["ProfilePictureSuccess"] = "Profile picture updated.";
            }

            return RedirectToAction(nameof(Profile));
        }

        [Authorize(Roles = "Participant")]
        [HttpGet("Profile")]
        public async Task<IActionResult> Profile()
        {
            // I read the logged-in user's ID so I can find their participant profile.
            string? userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out int userId))
            {
                return Forbid();
            }

            // I read the shared cookie before calling the API.
            string? authCookie = Request.Cookies["RaceDayAuth"];
            if (string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login", "Auth");
            }

            HttpRequestMessage participantRequest =
                new HttpRequestMessage(HttpMethod.Get, "api/Participant");
            participantRequest.Headers.Add("Cookie", $"RaceDayAuth={authCookie}");
            HttpResponseMessage participantResponse =
                await _client.SendAsync(participantRequest);

            if (participantResponse.StatusCode == HttpStatusCode.Unauthorized)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (!participantResponse.IsSuccessStatusCode)
            {
                return StatusCode((int)participantResponse.StatusCode);
            }

            List<ParticipantApiResponse>? allParticipants =
                await participantResponse.Content.ReadFromJsonAsync<List<ParticipantApiResponse>>();

            ParticipantApiResponse? participant = allParticipants?
                .FirstOrDefault(item => item.UserId == userId);

            if (participant == null)
            {
                return NotFound("A participant profile could not be found for this account.");
            }

            HttpRequestMessage eventsRequest =
                new HttpRequestMessage(HttpMethod.Get, "api/Event");
            eventsRequest.Headers.Add("Cookie", $"RaceDayAuth={authCookie}");
            HttpResponseMessage eventsResponse = await _client.SendAsync(eventsRequest);
            if (!eventsResponse.IsSuccessStatusCode)
            {
                return StatusCode((int)eventsResponse.StatusCode);
            }

            List<ParticipantEventResponse>? events =
                await eventsResponse.Content.ReadFromJsonAsync<List<ParticipantEventResponse>>();

            HttpRequestMessage categoriesRequest =
                new HttpRequestMessage(HttpMethod.Get, "api/EventCategories");
            categoriesRequest.Headers.Add("Cookie", $"RaceDayAuth={authCookie}");
            HttpResponseMessage categoriesResponse = await _client.SendAsync(categoriesRequest);
            if (!categoriesResponse.IsSuccessStatusCode)
            {
                return StatusCode((int)categoriesResponse.StatusCode);
            }

            List<ParticipantEventCategoryResponse>? categories =
                await categoriesResponse.Content.ReadFromJsonAsync<List<ParticipantEventCategoryResponse>>();

            HttpRequestMessage enrollmentsRequest =
                new HttpRequestMessage(HttpMethod.Get, "api/Enrollment");
            enrollmentsRequest.Headers.Add("Cookie", $"RaceDayAuth={authCookie}");
            HttpResponseMessage enrollmentsResponse = await _client.SendAsync(enrollmentsRequest);
            if (!enrollmentsResponse.IsSuccessStatusCode)
            {
                return StatusCode((int)enrollmentsResponse.StatusCode);
            }

            List<ParticipantEnrollmentResponse>? allEnrollments =
                await enrollmentsResponse.Content.ReadFromJsonAsync<List<ParticipantEnrollmentResponse>>();

            HttpRequestMessage resultsRequest =
                new HttpRequestMessage(HttpMethod.Get, "api/Result");
            resultsRequest.Headers.Add("Cookie", $"RaceDayAuth={authCookie}");
            HttpResponseMessage resultsResponse = await _client.SendAsync(resultsRequest);
            if (resultsResponse.StatusCode == HttpStatusCode.Unauthorized)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (resultsResponse.StatusCode == HttpStatusCode.Forbidden)
            {
                return RedirectToAction("Denied", "Auth");
            }

            if (!resultsResponse.IsSuccessStatusCode)
            {
                return StatusCode((int)resultsResponse.StatusCode);
            }

            List<ParticipantResultResponse>? allResults =
                await resultsResponse.Content.ReadFromJsonAsync<List<ParticipantResultResponse>>();

            Dictionary<int, int> categoryToEvent = new Dictionary<int, int>();
            if (categories != null)
            {
                foreach (ParticipantEventCategoryResponse category in categories)
                {
                    categoryToEvent[category.EventCategoriesId] = category.EventId;
                }
            }

            Dictionary<int, ParticipantEventResponse> eventLookup =
                new Dictionary<int, ParticipantEventResponse>();
            if (events != null)
            {
                foreach (ParticipantEventResponse eventItem in events)
                {
                    eventLookup[eventItem.EventId] = eventItem;
                }
            }

            List<ParticipantEnrollmentResponse> participantEnrollments =
                new List<ParticipantEnrollmentResponse>();
            if (allEnrollments != null)
            {
                participantEnrollments = allEnrollments
                    .Where(item => item.ParticipantId == participant.ParticipantId)
                    .ToList();
            }

            Dictionary<int, ParticipantResultResponse> resultLookup =
                new Dictionary<int, ParticipantResultResponse>();
            if (allResults != null)
            {
                foreach (ParticipantResultResponse result in allResults)
                {
                    resultLookup[result.EnrollmentId] = result;
                }
            }

            ParticipantDashboardViewModel dashboard = new ParticipantDashboardViewModel
            {
                Profile = new ParticipantProfileDisplay
                {
                    ParticipantId = participant.ParticipantId,
                    FirstName = participant.FirstName,
                    Surname = participant.Surname,
                    PhoneNumber = participant.PhoneNumber,
                    Email = participant.Email,
                    Gender = participant.Gender
                    ,ProfilePictureUrl = BuildApiImageUrl(participant.ProfilePictureUrl)
                },
                TotalEnrolments = participantEnrollments.Count
            };

            HashSet<int> completedEventIds = new HashSet<int>();
            foreach (ParticipantEnrollmentResponse enrollment in participantEnrollments)
            {
                if (!categoryToEvent.TryGetValue(enrollment.EventCategoriesId, out int eventId))
                {
                    continue;
                }

                if (!eventLookup.TryGetValue(eventId, out ParticipantEventResponse? eventItem))
                {
                    continue;
                }

                bool hasResult = resultLookup.ContainsKey(enrollment.EnrollmentId);
                string status = hasResult ? "Result available" : "Enrolled";

                dashboard.Enrolments.Add(new ParticipantEnrolmentDisplay
                {
                    EnrollmentId = enrollment.EnrollmentId,
                    EventName = eventItem.EventName,
                    EventDate = eventItem.EventDate,
                    BannerUrl = BuildApiImageUrl(eventItem.BannerUrl),
                    Status = status
                });

                if (eventItem.EventDate < DateTime.Today && hasResult)
                {
                    completedEventIds.Add(eventItem.EventId);
                }

                if (hasResult)
                {
                    ParticipantResultResponse result = resultLookup[enrollment.EnrollmentId];
                    dashboard.Results.Add(new ParticipantResultDisplay
                    {
                        EventName = eventItem.EventName,
                        EventDate = eventItem.EventDate,
                        RaceTimeInMins = result.RaceTimeInMins,
                        Position = result.Position
                    });
                }
            }

            dashboard.CompletedEvents = completedEventIds.Count;
            dashboard.Enrolments = dashboard.Enrolments
                .OrderBy(item => item.EventDate)
                .ToList();
            dashboard.Results = dashboard.Results
                .OrderByDescending(item => item.EventDate)
                .ToList();

            return View(dashboard);
        }
    }
}
