using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RaceDayWebApp.Models;
using System.Security.Claims;
using System.Net;

namespace RaceDayWebApp.Controllers
{
    [Route("[controller]")]
    public class OrganiserController : Controller
    {
        // I use this client to send requests to the RaceDay API.
        private readonly HttpClient _client;
        public OrganiserController(IHttpClientFactory httpClientFactory)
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

        [Authorize(Roles = "Organiser,Admin")]
        [HttpGet("ManageEvents")]
        public async Task<IActionResult> ManageEvents()
        {
            string? authCookie = Request.Cookies["RaceDayAuth"];
            if (string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login", "Auth");
            }

            List<DashboardEventResponse>? events =
                await GetApiListAsync<DashboardEventResponse>("api/Event", authCookie);
            if (events == null)
            {
                return StatusCode(500, "Events could not be loaded.");
            }

            string? userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAdmin = User.IsInRole("Admin");
            int organiserUserId = 0;
            if (!isAdmin && !int.TryParse(userIdClaim, out organiserUserId))
            {
                return RedirectToAction("Login", "Auth");
            }

            List<OrganiserManagedEvent> managedEvents = events
                .Where(item => isAdmin || item.OrganiserId == organiserUserId)
                .Select(item => new OrganiserManagedEvent
                {
                    EventId = item.EventId,
                    OrganiserId = item.OrganiserId,
                    EventName = item.EventName,
                    EventDate = item.EventDate,
                    BannerUrl = BuildApiImageUrl(item.BannerUrl)
                })
                .OrderBy(item => item.EventDate)
                .ToList();

            return View(new OrganiserEventsViewModel
            {
                Events = managedEvents,
                Message = TempData["EventManagementMessage"]?.ToString()
            });
        }

        [Authorize(Roles = "Organiser,Admin")]
        [HttpGet("EditEvent/{id:int}")]
        public async Task<IActionResult> EditEvent(int id)
        {
            string? authCookie = Request.Cookies["RaceDayAuth"];
            if (string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login", "Auth");
            }

            DashboardEventResponse? eventItem =
                await GetApiAsync<DashboardEventResponse>($"api/Event/{id}", authCookie);
            if (eventItem == null)
            {
                return NotFound();
            }

            List<OrganiserEventCategoryApiResponse>? eventCategories =
                await GetApiListAsync<OrganiserEventCategoryApiResponse>("api/EventCategories", authCookie);
            List<OrganiserCategoryApiResponse>? categories =
                await GetApiListAsync<OrganiserCategoryApiResponse>("api/Category", authCookie);
            if (eventCategories == null || categories == null)
            {
                return StatusCode(500, "Categories could not be loaded.");
            }

            return View(new EditEventViewModel
            {
                EventId = eventItem.EventId,
                EventName = eventItem.EventName,
                Description = eventItem.Description,
                EventDate = eventItem.EventDate,
                CategoryIds = eventCategories
                    .Where(eventCategory => eventCategory.EventId == id)
                    .Select(eventCategory => eventCategory.CategoryId)
                    .ToList(),
                Categories = categories
            });
        }

        [Authorize(Roles = "Organiser,Admin")]
        [HttpPost("EditEvent")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditEvent(EditEventViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string? authCookie = Request.Cookies["RaceDayAuth"];
            if (string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login", "Auth");
            }

            HttpRequestMessage request = new HttpRequestMessage(
                HttpMethod.Put,
                $"api/Event/{model.EventId}")
            {
                Content = JsonContent.Create(new EventCreateRequest
                {
                    EventId = model.EventId,
                    EventName = model.EventName,
                    Description = model.Description,
                    EventDate = model.EventDate,
                    CategoryIds = model.CategoryIds
                })
            };
            request.Headers.Add("Cookie", $"RaceDayAuth={authCookie}");
            HttpResponseMessage response = await _client.SendAsync(request);

            TempData["EventManagementMessage"] = response.IsSuccessStatusCode
                ? "The event was updated."
                : "The event could not be updated.";
            return RedirectToAction(nameof(ManageEvents));
        }

        private async Task<T?> GetApiAsync<T>(string route, string authCookie)
        {
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, route);
            request.Headers.Add("Cookie", $"RaceDayAuth={authCookie}");
            HttpResponseMessage response = await _client.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                return default;
            }

            return await response.Content.ReadFromJsonAsync<T>();
        }

        private async Task<List<T>?> GetApiListAsync<T>(string route, string authCookie)
        {
            return await GetApiAsync<List<T>>(route, authCookie);
        }

        [Authorize(Roles = "Organiser,Admin")]
        [HttpGet("Enrolments")]
        public async Task<IActionResult> Enrolments()
        {
            string? authCookie = Request.Cookies["RaceDayAuth"];
            if (string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login", "Auth");
            }

            List<DashboardEventResponse>? events = await GetApiListAsync<DashboardEventResponse>("api/Event", authCookie);
            List<OrganiserEventCategoryApiResponse>? eventCategories =
                await GetApiListAsync<OrganiserEventCategoryApiResponse>("api/EventCategories", authCookie);
            List<OrganiserEnrollmentApiResponse>? enrollments =
                await GetApiListAsync<OrganiserEnrollmentApiResponse>("api/Enrollment", authCookie);
            List<OrganiserParticipantApiResponse>? participants =
                await GetApiListAsync<OrganiserParticipantApiResponse>("api/Participant", authCookie);
            List<OrganiserResultApiResponse>? results =
                await GetApiListAsync<OrganiserResultApiResponse>("api/Result", authCookie);

            if (events == null || eventCategories == null || enrollments == null || participants == null || results == null)
            {
                return StatusCode(500, "Enrolment information could not be loaded.");
            }

            HashSet<int> ownedEventIds = await GetOwnedEventIdsAsync(events);
            Dictionary<int, int> categoryEventLookup = eventCategories
                .ToDictionary(item => item.EventCategoriesId, item => item.EventId);
            Dictionary<int, string> eventNames = events
                .ToDictionary(item => item.EventId, item => item.EventName);
            Dictionary<int, string> participantNames = participants
                .ToDictionary(item => item.ParticipantId, item => $"{item.FirstName} {item.Surname}");
            Dictionary<int, OrganiserResultApiResponse> resultLookup = results
                .ToDictionary(item => item.EnrollmentId, item => item);

            OrganiserEnrolmentsViewModel viewModel = new OrganiserEnrolmentsViewModel
            {
                Message = TempData["ResultMessage"]?.ToString()
            };

            foreach (OrganiserEnrollmentApiResponse enrollment in enrollments)
            {
                if (!categoryEventLookup.TryGetValue(enrollment.EventCategoriesId, out int eventId) ||
                    !ownedEventIds.Contains(eventId))
                {
                    continue;
                }

                resultLookup.TryGetValue(enrollment.EnrollmentId, out OrganiserResultApiResponse? result);
                participantNames.TryGetValue(enrollment.ParticipantId, out string? participantName);
                eventNames.TryGetValue(eventId, out string? eventName);

                viewModel.Enrolments.Add(new OrganiserEnrolmentRow
                {
                    EnrollmentId = enrollment.EnrollmentId,
                    EventId = eventId,
                    EventName = eventName ?? "Unknown event",
                    ParticipantName = participantName ?? "Unknown participant",
                    EventCategoriesId = enrollment.EventCategoriesId,
                    HasResult = result != null,
                    ResultId = result?.ResultId,
                    RaceTimeInMins = result?.RaceTimeInMins,
                    Position = result?.Position
                });
            }

            return View(viewModel);
        }

        [Authorize(Roles = "Organiser,Admin")]
        [HttpPost("SaveResult")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveResult(CreateResultViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ResultMessage"] = "Enter a valid race time and position.";
                return RedirectToAction(nameof(Enrolments));
            }

            string? authCookie = Request.Cookies["RaceDayAuth"];
            if (string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login", "Auth");
            }

            List<OrganiserResultApiResponse>? results =
                await GetApiListAsync<OrganiserResultApiResponse>("api/Result", authCookie);
            OrganiserResultApiResponse? existingResult =
                results?.FirstOrDefault(item => item.EnrollmentId == model.EnrollmentId);

            HttpMethod method = existingResult == null ? HttpMethod.Post : HttpMethod.Put;
            string route = existingResult == null
                ? "api/Result"
                : $"api/Result/{existingResult.ResultId}";
            HttpRequestMessage request = new HttpRequestMessage(method, route)
            {
                Content = JsonContent.Create(new OrganiserResultRequest
                {
                    EnrollmentId = model.EnrollmentId,
                    RaceTimeInMins = model.RaceTimeInMins,
                    Position = model.Position
                })
            };
            request.Headers.Add("Cookie", $"RaceDayAuth={authCookie}");
            HttpResponseMessage response = await _client.SendAsync(request);

            TempData["ResultMessage"] = response.IsSuccessStatusCode
                ? "The result was saved."
                : "The result could not be saved.";
            return RedirectToAction(nameof(Enrolments));
        }

        private async Task<HashSet<int>> GetOwnedEventIdsAsync(List<DashboardEventResponse> events)
        {
            string? userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAdmin = User.IsInRole("Admin");
            int organiserUserId = 0;
            if (!isAdmin && !int.TryParse(userIdClaim, out organiserUserId))
            {
                return new HashSet<int>();
            }

            return events
                .Where(item => isAdmin || item.OrganiserId == organiserUserId)
                .Select(item => item.EventId)
                .ToHashSet();
        }

        [Authorize(Roles = "Organiser,Admin")]
        [HttpPost("DeleteEvent/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteEvent(int id)
        {
            string? authCookie = Request.Cookies["RaceDayAuth"];
            if (string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login", "Auth");
            }

            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Delete, $"api/Event/{id}");
            request.Headers.Add("Cookie", $"RaceDayAuth={authCookie}");
            HttpResponseMessage response = await _client.SendAsync(request);

            TempData["EventManagementMessage"] = response.IsSuccessStatusCode
                ? "The event was deleted."
                : "The event could not be deleted.";
            return RedirectToAction(nameof(ManageEvents));
        }

        [Authorize(Roles = "Organiser,Admin")]
        [HttpGet("CreateEvent")]
        public IActionResult CreateEvent()
        {
            return View(new CreateEventViewModel());
        }

        [Authorize(Roles = "Organiser,Admin")]
        [HttpPost("CreateEvent")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateEvent(CreateEventViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string? authCookie = Request.Cookies["RaceDayAuth"];
            string? userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(authCookie) ||
                !int.TryParse(userIdClaim, out int userId))
            {
                return RedirectToAction("Login", "Auth");
            }

            HttpRequestMessage organisersRequest = new HttpRequestMessage(
                HttpMethod.Get,
                "api/Organiser");
            organisersRequest.Headers.Add("Cookie", $"RaceDayAuth={authCookie}");
            HttpResponseMessage organisersResponse = await _client.SendAsync(organisersRequest);

            if (organisersResponse.StatusCode == HttpStatusCode.Unauthorized)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (!organisersResponse.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, "The organiser profile could not be loaded.");
                return View(model);
            }

            List<OrganiserApiResponse>? organisers =
                await organisersResponse.Content.ReadFromJsonAsync<List<OrganiserApiResponse>>();
            OrganiserApiResponse? currentOrganiser =
                organisers?.FirstOrDefault(organiser => organiser.UserId == userId);

            if (currentOrganiser == null)
            {
                ModelState.AddModelError(string.Empty, "No organiser profile was found for this account.");
                return View(model);
            }

            EventCreateRequest eventRequest = new EventCreateRequest
            {
                OrganiserId = currentOrganiser.OrganiserId,
                EventName = model.EventName,
                Description = model.Description,
                EventDate = model.EventDate
            };

            HttpRequestMessage createEventRequest = new HttpRequestMessage(
                HttpMethod.Post,
                "api/Event")
            {
                Content = JsonContent.Create(eventRequest)
            };
            createEventRequest.Headers.Add("Cookie", $"RaceDayAuth={authCookie}");
            HttpResponseMessage createEventResponse = await _client.SendAsync(createEventRequest);

            if (createEventResponse.StatusCode == HttpStatusCode.Unauthorized)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (!createEventResponse.IsSuccessStatusCode)
            {
                string errorMessage = await createEventResponse.Content.ReadAsStringAsync();
                ModelState.AddModelError(
                    string.Empty,
                    string.IsNullOrWhiteSpace(errorMessage)
                        ? "The event could not be created."
                        : $"The event could not be created: {errorMessage}");
                return View(model);
            }

            DashboardEventResponse? createdEvent =
                await createEventResponse.Content.ReadFromJsonAsync<DashboardEventResponse>();

            if (createdEvent == null)
            {
                ModelState.AddModelError(string.Empty, "The API returned an invalid event response.");
                return View(model);
            }

            if (model.BannerImage != null && model.BannerImage.Length > 0)
            {
                using MultipartFormDataContent bannerContent = new MultipartFormDataContent();
                StreamContent imageContent = new StreamContent(model.BannerImage.OpenReadStream());
                imageContent.Headers.ContentType =
                    new System.Net.Http.Headers.MediaTypeHeaderValue(model.BannerImage.ContentType);
                bannerContent.Add(imageContent, "bannerImage", model.BannerImage.FileName);

                HttpRequestMessage bannerRequest = new HttpRequestMessage(
                    HttpMethod.Post,
                    $"api/Event/{createdEvent.EventId}/banner")
                {
                    Content = bannerContent
                };
                bannerRequest.Headers.Add("Cookie", $"RaceDayAuth={authCookie}");
                HttpResponseMessage bannerResponse = await _client.SendAsync(bannerRequest);

                if (!bannerResponse.IsSuccessStatusCode)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "The event was created, but the banner upload failed.");
                    return View(model);
                }
            }

            return RedirectToAction(nameof(Profile));
        }

        [Authorize(Roles = "Organiser,Admin")]
        [HttpGet("Profile")]
        public async Task<IActionResult> Profile()
        {
            // I read the logged-in user's ID so I can show only their events.
            string? userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // I allow administrators to see all events.
            bool isAdmin = User.IsInRole("Admin");
            int organiserUserId = 0;

            if (!isAdmin && !int.TryParse(userIdClaim, out organiserUserId))
            {
                return RedirectToAction("Login", "Auth");
            }

            // I read the shared login cookie before calling protected API endpoints.
            string? authCookie = Request.Cookies["RaceDayAuth"];
            if (string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login", "Auth");
            }

            // I forward the cookie because the API call is made by this server, not directly by the browser.
            HttpRequestMessage eventsRequest = new HttpRequestMessage(HttpMethod.Get, "api/Event");
            eventsRequest.Headers.Add("Cookie", $"RaceDayAuth={authCookie}");
            HttpResponseMessage eventsResponse = await _client.SendAsync(eventsRequest);

            if (eventsResponse.StatusCode == HttpStatusCode.Unauthorized)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (eventsResponse.StatusCode == HttpStatusCode.Forbidden)
            {
                return RedirectToAction("Denied", "Auth");
            }

            if (!eventsResponse.IsSuccessStatusCode)
            {
                return StatusCode((int)eventsResponse.StatusCode);
            }

            List<DashboardEventResponse>? allEvents =
                await eventsResponse.Content.ReadFromJsonAsync<List<DashboardEventResponse>>();

            // I filter the API results so organisers see only events that belong to them.
            List<DashboardEventResponse> organiserEvents = new List<DashboardEventResponse>();
            if (allEvents != null)
            {
                foreach (DashboardEventResponse eventItem in allEvents)
                {
                    if (isAdmin || eventItem.OrganiserId == organiserUserId)
                    {
                        organiserEvents.Add(eventItem);
                    }

                }
            }

            HttpRequestMessage categoriesRequest = new HttpRequestMessage(HttpMethod.Get, "api/EventCategories");
            categoriesRequest.Headers.Add("Cookie", $"RaceDayAuth={authCookie}");
            HttpResponseMessage categoriesResponse = await _client.SendAsync(categoriesRequest);
            if (categoriesResponse.StatusCode == HttpStatusCode.Unauthorized)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (categoriesResponse.StatusCode == HttpStatusCode.Forbidden)
            {
                return RedirectToAction("Denied", "Auth");
            }

            List<DashboardEventCategoryResponse>? categories = categoriesResponse.IsSuccessStatusCode
                ? await categoriesResponse.Content.ReadFromJsonAsync<List<DashboardEventCategoryResponse>>()
                : new List<DashboardEventCategoryResponse>();

            HttpRequestMessage enrollmentsRequest = new HttpRequestMessage(HttpMethod.Get, "api/Enrollment");
            enrollmentsRequest.Headers.Add("Cookie", $"RaceDayAuth={authCookie}");
            HttpResponseMessage enrollmentsResponse = await _client.SendAsync(enrollmentsRequest);
            if (enrollmentsResponse.StatusCode == HttpStatusCode.Unauthorized)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (enrollmentsResponse.StatusCode == HttpStatusCode.Forbidden)
            {
                return RedirectToAction("Denied", "Auth");
            }

            List<DashboardEnrollmentResponse>? enrollments = enrollmentsResponse.IsSuccessStatusCode
                ? await enrollmentsResponse.Content.ReadFromJsonAsync<List<DashboardEnrollmentResponse>>()
                : new List<DashboardEnrollmentResponse>();

            HttpRequestMessage resultsRequest = new HttpRequestMessage(HttpMethod.Get, "api/Result");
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

            List<DashboardResultResponse>? results = resultsResponse.IsSuccessStatusCode
                ? await resultsResponse.Content.ReadFromJsonAsync<List<DashboardResultResponse>>()
                : new List<DashboardResultResponse>();

            // I use this dictionary to connect an event category to its event.
            Dictionary<int, int> categoryToEvent = new Dictionary<int, int>();
            if (categories != null)
            {
                foreach (DashboardEventCategoryResponse category in categories)
                {
                    categoryToEvent[category.EventCategoriesId] = category.EventId;
                }
            }

            // I count enrolments per event for the dashboard summary and table.
            Dictionary<int, int> enrolmentCounts = new Dictionary<int, int>();
            HashSet<int> organiserEnrolmentIds = new HashSet<int>();
            if (enrollments != null)
            {
                foreach (DashboardEnrollmentResponse enrollment in enrollments)
                {
                    if (categoryToEvent.TryGetValue(enrollment.EventCategoriesId, out int eventId) &&
                        organiserEvents.Any(eventItem => eventItem.EventId == eventId))
                    {
                        if (!enrolmentCounts.ContainsKey(eventId))
                        {
                            enrolmentCounts[eventId] = 0;
                        }

                        enrolmentCounts[eventId]++;
                        organiserEnrolmentIds.Add(enrollment.EnrollmentId);
                    }
                }

            }

            int publishedResults = 0;
            if (results != null)
            {
                publishedResults = results.Count(result => organiserEnrolmentIds.Contains(result.EnrollmentId));
            }

            // I combine the API data into one model for the dashboard view.
            OrganiserDashboardViewModel dashboard = new OrganiserDashboardViewModel
            {
                OrganiserName = User.Identity?.Name ?? "Organiser",
                TotalEvents = organiserEvents.Count,
                TotalEnrolments = enrolmentCounts.Values.Sum(),
                UpcomingEvents = organiserEvents.Count(eventItem => eventItem.EventDate >= DateTime.Today),
                PublishedResults = publishedResults
            };

            foreach (DashboardEventResponse eventItem in organiserEvents.OrderBy(eventItem => eventItem.EventDate))
            {
                int enrolmentCount = 0;
                enrolmentCounts.TryGetValue(eventItem.EventId, out enrolmentCount);

                dashboard.Events.Add(new OrganiserDashboardEvent
                {
                    EventId = eventItem.EventId,
                    Name = eventItem.EventName,
                    Date = eventItem.EventDate,
                    BannerUrl = BuildApiImageUrl(eventItem.BannerUrl),
                    Enrolments = enrolmentCount,
                    Status = eventItem.EventDate < DateTime.Today ? "Event completed" : "Open for enrolment"
                });
            }

            return View(dashboard);
        }
    }

    public class OrganiserApiResponse
    {
        public int OrganiserId { get; set; }
        public int UserId { get; set; }
    }

    public class EventCreateRequest
    {
        public int EventId { get; set; }
        public int OrganiserId { get; set; }
        public string EventName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public List<int> CategoryIds { get; set; } = new List<int>();
    }
}
