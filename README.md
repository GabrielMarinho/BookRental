# Book Rental Project

Simple way to rent books.

<!-- TOC -->
* [Book Rental Project](#book-rental-project)
  * [Technologies](#technologies)
  * [FastEnpoints](#fastenpoints)
    * [Why FastEndpoints?](#why-fastendpoints)
  * [How to use?](#how-to-use)
  * [UML Diagrams](#uml-diagrams)
<!-- TOC -->

## Technologies

- .NET 9
- ASP.NET MVC
- Entity Framework Core
- FastEndpoints
- Swagger
- JWT
- MySQL

## Before start
Configure the connection string in `appsettings.json`

## FastEnpoints

FastEndpoints is a developer friendly alternative to Minimal APIs & MVC

Project site: https://fast-endpoints.com/

### Why FastEndpoints?
To be fast and easy to use. For little project like this, it's perfect. Easy to understand and use. Easy to test. Easy to debug.

## How to use?

### To create a user
Open `Program.cs` and comment the line 50.

`c.Endpoints.Filter = ep => !ep.Verbs.Contains("POST") || !ep.Routes.Contains("/user");`

Commenting this line, a new endpoint will be created to create a new user. This endpoint is `/user`. Just inform the user and password.
Follow the rules to create a password.

- Minimum 6 characters
- At least one digit
- At least one lowercase letter
- At least one uppercase letter
- At least one non-alphanumeric character


## UML Diagrams

The docs\uml folder contains PlantUML diagrams describing the API architecture and each endpoint’s flow.

How to view/render:
- Use a PlantUML plugin (e.g., in Rider or VS Code) and open the .puml files.
- Or paste the contents into https://www.plantuml.com/plantuml/.

Diagrams:
- Overall architecture: docs\uml\overview-architecture.puml
- Endpoints (sequence diagrams):
  - GET /books: docs\uml\seq-books-list.puml
  - GET /book/{Identifier}: docs\uml\seq-book-detail.puml
  - PUT /book/{Identifier}/rent: docs\uml\seq-book-rent.puml
  - POST /book/{Identifier}/return: docs\uml\seq-book-return.puml
  - POST /user: docs\uml\seq-user-create.puml
  - POST /login: docs\uml\seq-user-login.puml

Notes:
- Authentication: All endpoints require JWT auth, except POST /user and POST /login which are marked AllowAnonymous().
- Program.cs contains an endpoint filter that disables POST /user by default. Comment that filter to enable user creation as described earlier.
