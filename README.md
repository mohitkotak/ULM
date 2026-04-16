License Management Portal - scaffold

This workspace contains a scaffold for a License Management Portal using .NET 8, EF Core, Identity, JWT, and an AdminLTE-inspired Bootstrap UI.

Projects:
- LM.Core - Entities, DTOs
- LM.Infrastructure - DbContext, Repositories
- LM.Services - Business logic, AutoMapper
- LM.Web - MVC admin portal
- LM.Api - JWT-secured REST API

Notes:
- Configure AWS Secrets Manager for production secrets.
- Run migrations and update database.
- Seed roles and an initial SuperAdmin user.
