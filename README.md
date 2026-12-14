# FreelancerApp

[![CI](https://github.com/AlexGP32/FreelancerApp/actions/workflows/ci.yml/badge.svg)](https://github.com/AlexGP32/FreelancerApp/actions/workflows/ci.yml)

![FreelancerApp demo](demo.gif)

A freelancing marketplace web app where clients can post projects and hire freelancers, and freelancers can apply, work on projects and get paid through PayPal.
The frontend and backend are separate: React on the client side, ASP.NET Core on the server, with a PostgreSQL database.

## About

The app supports several user roles (client, freelancer, expert and admin), each with its own dashboard. A client can post a project, receive offers from
freelancers, hire someone and release the payment once the work is delivered. Freelancers can apply to projects, upload documents/certificates for validation,
and receive reviews after finishing a job. There is also a dispute system for cases where the client and the freelancer disagree, plus PDF invoice generation
for completed payments.

## Key Features

- Registration and login with multiple roles (client, freelancer, expert, admin), using JWT authentication and BCrypt password hashing
- Clients can post projects and tasks
- Freelancers send offers, which the client can accept or reject
- Hiring, work delivery, payment release and disputes
- Dispute resolution panel where an expert decides whether the client is refunded or the freelancer is paid
- Integrated PayPal payments
- PDF invoice generation (QuestPDF)
- Certificates uploaded by freelancers and validated by an expert/admin
- Reviews between client and freelancer
- Embedding-based project recommendations (EmbeddingService), powered by a local model served through Ollama, with vectors stored in PostgreSQL (pgvector)

## Tech Stack

**Backend**

- ASP.NET Core (.NET 9)
- PostgreSQL with pgvector, accessed with Npgsql and direct SQL (parameterized queries, transactions where needed)
- JWT authentication, BCrypt password hashing
- QuestPDF for invoice generation
- Ollama (local embedding model for project recommendations)
- Docker / Docker Compose, GitHub Actions CI

**Frontend**

- React 19
- Vite
- React Router
- SweetAlert2
- PayPal React SDK

## Project Structure

- `FreelancerApp.Client/` - React app (pages in `src/Pagini`, styles in `src/CSS`)
- `FreelancerApp.Server/` - ASP.NET Core API (`Controllers/`, `Models/`, `Uploads/` for uploaded files)
- `Licenta.sql` - SQL script that populates the database
- `docker-compose.yml` - runs the API and a pgvector PostgreSQL database
- `.github/workflows/ci.yml` - CI: builds the .NET API and the React client on every push / pull request

## Run with Docker (API + database)

Prerequisites: Docker Desktop.

1. Create a `.env` file in the repository root:

   ```env
   POSTGRES_PASSWORD=choose-a-local-password
   Jwt__Cheie=a-long-random-string-of-at-least-32-characters
   ```

   Optional values (`POSTGRES_DB`, `POSTGRES_USER`, `Ollama__BaseUrl`, `Ollama__Model`, `PayPal__ClientId`, `PayPal__Secret`, `PayPal__BaseUrl`)
   can be added to the same file; PayPal can stay empty if you are not testing payments. The `.env` file is ignored by Git.

2. Start everything:

   ```bash
   docker compose up --build
   ```

   This starts PostgreSQL (pgvector/pg16, port 5432, with a healthcheck) and the API on <http://localhost:8080>, once the database is healthy.

3. Load the schema if the database is empty: uncomment the `Licenta.sql` volume line in `docker-compose.yml` before the first start,
   or run the script manually against the database.

4. Start the frontend separately (see below), or point any HTTP client at the API.

> Note: the embedding recommendations call Ollama on the host machine (`http://host.docker.internal:11434` by default, model `bge-m3`).
> The rest of the API works without Ollama running.

## Run locally without Docker

Prerequisites:

- [.NET 9 SDK](https://dotnet.microsoft.com)
- [Node.js](https://nodejs.org) (LTS) and npm
- [PostgreSQL](https://www.postgresql.org) with the pgvector extension
- [Ollama](https://ollama.com) (only for the recommendation features)
- A PayPal developer (sandbox) account (only for testing payments)

1. Create an empty PostgreSQL database named `Licenta`.

2. Run the `Licenta.sql` script to populate it with the required data.

3. Install Ollama and pull the embedding model:

   ```bash
   ollama pull bge-m3
   ```

   Ollama runs on `http://localhost:11434` by default.

4. Configure the server. Copy `FreelancerApp.Server/.env.example` to `FreelancerApp.Server/.env` and fill in your values:

   | Variable | Description |
   | --- | --- |
   | `ConnectionStrings__LicentaBaza` | PostgreSQL connection string, e.g. `Host=localhost;Database=Licenta;Username=postgres;Password=...` |
   | `Jwt__Cheie` | Long random string used to sign tokens |
   | `PayPal__ClientId` | PayPal sandbox client ID |
   | `PayPal__Secret` | PayPal sandbox secret |
   | `PayPal__BaseUrl` | Defaults to `https://api-m.sandbox.paypal.com` |
   | `Ollama__BaseUrl` | Optional, defaults to `http://localhost:11434` |
   | `Ollama__Model` | Optional, defaults to `bge-m3` |

   The `.env` file is ignored by Git, so your secrets are never committed.

5. Start the backend:

   ```bash
   cd FreelancerApp.Server
   dotnet run
   ```

   In Development, Swagger UI is available at `/swagger` on the backend URL.

6. Start the frontend:

   ```bash
   cd FreelancerApp.Client
   npm install
   npm run dev
   ```

7. Open <http://localhost:5173> in your browser.

## Continuous Integration

Every push and pull request to `main` runs GitHub Actions (`.github/workflows/ci.yml`), which builds the ASP.NET Core API (.NET 9)
and the React/Vite client.
