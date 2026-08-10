# Core Angular CRUD

.NET Core and Angular CRUD Operations

This repository contains a sample application that demonstrates Create, Read, Update, and Delete (CRUD) operations using an ASP.NET Core backend and an Angular frontend.

## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Prerequisites](#prerequisites)
- [Setup](#setup)
- [Running the application](#running-the-application)
- [API](#api)
- [Project structure](#project-structure)
- [Contributing](#contributing)
- [License](#license)

## Overview

This project shows a typical full-stack CRUD application using:

- ASP.NET Core Web API (C#)
- Angular (TypeScript)
- A relational database (SQL Server by default, but can be swapped)

The app includes a simple data model and demonstrates how to scaffold controllers, services, and Angular components for CRUD operations.

## Features

- RESTful API with CRUD endpoints
- Angular frontend with list, create, edit, and delete views
- Server-side validation and basic error handling
- Sample data seeding (if provided)

## Prerequisites

- .NET 6.0 SDK or later (adjust to the version used in this repo)
- Node.js 16+ and npm
- Angular CLI (optional, for frontend development):

```bash
npm install -g @angular/cli
```

- A relational database (SQL Server, or SQLite for local development)

## Setup

1. Clone the repository:

```bash
git clone https://github.com/syfur-rahaman-shohag/core-anguler-crud.git
cd core-anguler-crud
```

2. Backend (ASP.NET Core):

- Navigate to the backend project folder (e.g., `Server` or `Backend` — update path if different).
- Restore dependencies and run migrations (if using EF Core):

```bash
cd Server
dotnet restore
# If using EF Core migrations:
# dotnet ef database update
```

3. Frontend (Angular):

- Navigate to the Angular project folder (e.g., `ClientApp` or `Client`).

```bash
cd ClientApp
npm install
```

## Running the application

- From the backend folder:

```bash
dotnet run
```

- From the frontend folder (if served separately):

```bash
ng serve
```

- If the solution is configured to run both projects together, use the solution run configuration in your IDE or check the README for scripts.

## API

The API exposes standard CRUD endpoints for the sample entity (adjust names to match your code):

- GET /api/items
- GET /api/items/{id}
- POST /api/items
- PUT /api/items/{id}
- DELETE /api/items/{id}

Replace `items` with the actual controller route in your project.

## Project structure

Update this section to reflect the actual folders in this repository, for example:

- /Server - ASP.NET Core Web API project
- /ClientApp - Angular application
- /README.md - this file

## Contributing

Contributions are welcome. Please follow these steps:

1. Fork the repository.
2. Create a new branch: `git checkout -b feature/YourFeature`.
3. Commit your changes and push the branch.
4. Open a pull request describing your changes.

## License

This project is licensed under the MIT License — see the [LICENSE](./LICENSE) file for details.

## Contact

Maintained by syfur-rahaman-shohag. Open an issue or discussion in the repository for questions or suggestions.
