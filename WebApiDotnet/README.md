# WebApiDotnet

A polished Web API demonstrating JWT authentication, EF Core, DTOs, and Swagger documentation. Suitable as a portfolio backend project.

Quick start

1. Update connection string in appsettings.json (ConnectionStrings:cs).
2. Update Jwt:Key in appsettings.json to a strong secret or use user-secrets / environment variables.
3. Create database migrations and apply:
   - dotnet ef migrations add Init
   - dotnet ef database update
4. Run the API:
   - dotnet run
5. Open Swagger UI: https://localhost:5001/swagger (or /swagger depending on launch settings)

Docker

Build and run with Docker:

  docker build -t webapidotnet:dev .
  docker run -e "ASPNETCORE_ENVIRONMENT=Development" -p 5000:80 webapidotnet:dev

Features added

- JWT authentication (register/login)
- DTOs and PasswordHasher use
- Swagger/OpenAPI documentation
- Dockerfile for containerization

Next improvements you can ask me to implement:
- Role-based authorization and Admin seed user
- Refresh tokens and token revocation
- Unit and integration tests (xUnit)
- CI pipeline (GitHub Actions) and Docker publish
