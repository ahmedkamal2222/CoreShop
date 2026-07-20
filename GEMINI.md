# CoreShop AI Instructions

## Project

CoreShop is an ASP.NET Core Web API built using Clean Architecture.

Projects:

- CoreShop.API
- CoreShop.Application
- CoreShop.Domain
- CoreShop.Infrastructure

## Technologies

- .NET
- ASP.NET Core
- Entity Framework Core
- SQL Server
- Redis
- JWT Authentication
- AutoMapper

## Architecture Rules

- Respect Clean Architecture.
- Domain must not depend on Infrastructure.
- Controllers should remain thin.
- Business logic belongs in Application.
- Infrastructure contains implementations only.
- Use Dependency Injection.
- Use async/await.
- Reuse existing patterns before introducing new ones.

## Working Rules

Before writing code:

1. Analyze the existing implementation.
2. Explain the plan.
3. List every file to change.
4. Wait for my approval.

Never modify files without approval.

When implementing:

- Make one logical change at a time.
- Explain why each change is needed.
- Keep code readable and maintainable.