<h1><b>README – Event Management API</b></>
<h2><b>Overview</b></h2>
This API was designed based on the event management database structure and the assignment requirements. The endpoints were planned to cover authentication, user profiles, events, categories, enrollments, and results. Each endpoint follows a clear pattern: HTTP method, route, description, role required, request body, and expected response.

<h3>Roles</h3>
<p>Admin: Has full privileges, similar to a database owner. Admins can create, update, and delete across all entities (users, events, categories, enrollments, results). They can also delete organisers and participants.</p>

<p>Organiser: Can manage their own events, including creating, updating, and deleting them. Organisers can also record results for participants in their events. Their permissions are limited to the events they own.</p>

<h3>How Endpoints Were Planned</h3>
<p>The endpoints were mapped directly to the entities in the database (Users, Organisers, Participants, Events, Categories, Enrollments, Results). Each role’s permissions were considered to ensure security and proper access control. The 1:1 relationship between Enrollment and Result was chosen to keep results simple and tied directly to a participant’s enrollment in an event.</p>

YouTube Link : <a>https://youtu.be/BHKn9Q3o_eU</a>

<h1><b>Part 2 API Building</b></>
<h2><b>Overview</b></h2>
First of all I made certain changes to the endpoints as well as my ERD inorder to reflect the mistakes that I made in Part 1. I have also updated the RaceDay.sql file to construct the table the way I want before starting my API, changes include and are not limited to adding EventCategories table as abridge between the Event and Category table.

YOUTUBE LINK for part 2 : <a>https://youtu.be/WyVNiM75X2c</a>

<h2><b>Run locally</b></h2>
<p>The solution contains the API and MVC web application. Run them from the repository root with:</p>

```powershell
dotnet run --project RaceDayDBAPI/RaceDayDBAPI/RaceDayDBAPI.csproj
dotnet run --project RaceDayDBAPI/RaceDayWebApp/RaceDayWebApp.csproj
```

<p>The MVC application uses the API base URL configured by <code>RaceDayApi:BaseUrl</code>. The API uses the database connection and Azure Storage settings from configuration or environment variables.</p>

<h2><b>Run with Docker Compose</b></h2>
<p>Docker Compose starts both the API and MVC containers. Set the database and Azure Storage connection strings before starting:</p>

```powershell
$env:RACEDAY_DB_CONNECTION = "Server=host.docker.internal;Database=RaceDayDB;User Id=sa;Password=YourStrongPassword;TrustServerCertificate=True"
$env:AZURE_STORAGE_CONNECTION_STRING = "UseDevelopmentStorage=true"
docker compose -f RaceDayDBAPI/docker-compose.yml up --build
```

<p>Open the MVC application at <a href="http://localhost:8080">http://localhost:8080</a>. The API is available at <a href="http://localhost:8081">http://localhost:8081</a>.</p>

<p>The Compose file configures the MVC-to-API URL, shared authentication-cookie keys, and HTTP container behavior. Do not commit real database, Azure, or production secrets.</p>

<h2><b>Build Docker images manually</b></h2>

```powershell
docker build --file RaceDayDBAPI/RaceDayDBAPI/Dockerfile --tag raceday-api:local RaceDayDBAPI
docker build --file RaceDayDBAPI/RaceDayWebApp/Dockerfile --tag raceday-web:local RaceDayDBAPI
```

<h2><b>GitHub Actions</b></h2>
<p>The workflow at <code>.github/workflows/ci.yml</code> runs on pushes and pull requests targeting <code>main</code>. It restores the solution, builds both projects, runs the test suite, explicitly builds the MVC project, and builds both Docker images.</p>
