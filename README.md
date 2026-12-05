# StudyMind AI

**An AI-powered learning assistant using RAG, LLMs, semantic search, and vector databases to transform course materials into interactive learning experiences.**

StudyMind AI is a personal software engineering project focused on building an intelligent learning platform that helps students understand, organize, and interact with their educational materials.

The long-term goal is to allow students to upload lecture notes, PDFs, and presentations, ask questions about their materials, generate summaries and quizzes, and receive context-aware explanations powered by AI.

> **Project status:** Backend foundation and initial document upload workflow implemented. AI and RAG capabilities are planned.

## Project Goals

- Upload and organize educational materials.
- Extract and process content from documents.
- Search educational materials using semantic search.
- Ask questions and receive context-aware AI answers.
- Generate summaries, quizzes, and study materials.
- Provide references to the original learning materials.
- Support multilingual learning experiences.

## Current Implementation

### Backend

- .NET 10 Web API.
- Clean Architecture with four projects.
- Document domain entity and lifecycle management.
- Document upload endpoint.
- PDF, PPT, and PPTX extension and content-type validation.
- SHA-256 file hashing for duplicate-content detection.
- Local document storage.
- PostgreSQL database integration.
- Entity Framework Core migrations.
- Unique database index on document SHA-256 hashes.
- Compensating file cleanup when metadata persistence fails.
- Swagger UI for interactive API documentation.

### Current API Endpoint

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/documents` | Upload a document |
| GET | `/api/health` | Health check |

Additional document management endpoints are planned.

## Architecture

The backend follows Clean Architecture principles and uses a modular monolith approach.

```text
studymind-ai/
│
├── frontend/
│   └── StudyMind.Web/
│
├── backend/
│   ├── StudyMind.Api/
│   ├── StudyMind.Application/
│   ├── StudyMind.Domain/
│   ├── StudyMind.Infrastructure/
│   └── StudyMind.sln
│
├── ai-service/
│   ├── document_processing/
│   ├── embeddings/
│   ├── retrieval/
│   └── main.py
│
├── infrastructure/
│   └── docker-compose.yml
│
├── docs/
│   └── architecture.md
│
└── README.md
```

### Backend Layer Responsibilities

| Project | Responsibility |
|---|---|
| StudyMind.Api | HTTP endpoints and application entry point |
| StudyMind.Application | Use cases, commands, and abstractions |
| StudyMind.Domain | Core business entities and rules |
| StudyMind.Infrastructure | Database, storage, and external implementations |

The Python AI service will be developed separately from the .NET backend.

## Technology Stack

| Component | Technology |
|---|---|
| Backend | C#, ASP.NET Core 10 |
| Architecture | Clean Architecture, Modular Monolith |
| ORM | Entity Framework Core 10 |
| Database | PostgreSQL 17 |
| API Documentation | OpenAPI, Swagger UI |
| File Hashing | SHA-256 |
| Frontend (planned) | Angular |
| AI Service (planned) | Python, FastAPI |
| Embeddings (planned) | Sentence Transformers |
| Vector Database (planned) | Qdrant |
| LLM Integration (planned) | OpenAI API / local LLM |
| Containerization (planned) | Docker |

## Getting Started

### Prerequisites

- .NET 10 SDK
- PostgreSQL 17 or compatible PostgreSQL version
- Entity Framework Core CLI
- Git

### 1. Clone the Repository

```bash
git clone https://github.com/ulasfe/studymind-ai.git

cd studymind-ai/backend
```

### 2. Configure PostgreSQL

Create a PostgreSQL database and dedicated application user.

Example:

```sql
CREATE USER studymind_user WITH PASSWORD 'YOUR_PASSWORD';

CREATE DATABASE studymind OWNER studymind_user;
```

### 3. Configure .NET User Secrets

Initialize User Secrets:

```bash
dotnet user-secrets init --project StudyMind.Api
```

Configure the database connection:

```bash
dotnet user-secrets set \
  "ConnectionStrings:DefaultConnection" \
  "Host=localhost;Port=5432;Database=studymind;Username=studymind_user;Password=YOUR_PASSWORD" \
  --project StudyMind.Api
```

Never commit database credentials to source control.

### 4. Install Entity Framework Core CLI

```bash
dotnet tool install --global dotnet-ef --version 10.0.15
```

### 5. Apply Database Migrations

```bash
dotnet ef database update \
  --project StudyMind.Infrastructure \
  --startup-project StudyMind.Api
```

### 6. Build the Solution

```bash
dotnet build StudyMind.sln
```

### 7. Run the API

```bash
dotnet run --project StudyMind.Api
```

The API will be available at the local address displayed in the terminal.

### 8. Open Swagger UI

When running in the Development environment, open:

```text
http://localhost:5105/swagger
```

Adjust the port if your application uses a different address.

## Document Upload Example

Upload a PDF using cURL:

```bash
curl -X POST http://localhost:5105/api/documents \
  -F "file=@/path/to/your/document.pdf"
```

The API validates the uploaded file, calculates its SHA-256 hash, checks for duplicate content, stores the file, and persists its metadata in PostgreSQL.

## Development Roadmap

### Backend Development
- [x] Establish .NET Clean Architecture structure.
- [x] Implement Document domain entity.
- [x] Implement SHA-256 file hashing.
- [x] Implement local document storage.
- [x] Implement document upload handler.
- [x] Integrate PostgreSQL and Entity Framework Core.
- [x] Create initial database migration.
- [x] Implement document upload API.
- [x] Integrate Swagger UI.
- [ ] Implement document listing.
- [ ] Implement document details retrieval.
- [ ] Implement document deletion.
- [ ] Improve duplicate-upload handling.
- [ ] Add automated unit and integration tests.

### AI Service
- [ ] Establish Python FastAPI service.
- [ ] Implement PDF and PowerPoint text extraction.
- [ ] Implement document chunking.
- [ ] Generate embeddings.
- [ ] Integrate Qdrant.
- [ ] Implement semantic retrieval.
- [ ] Integrate an LLM.
- [ ] Implement RAG-based question answering.

### Frontend
- [ ] Build Angular application.
- [ ] Implement dashboard.
- [ ] Implement course and document management.
- [ ] Build AI chat interface.
- [ ] Display source references.
- [ ] Implement quiz and study tools.

### Infrastructure and Deployment
- [ ] Docker Compose configuration.
- [ ] Authentication and authorization.
- [ ] CI/CD pipeline.
- [ ] Automated testing.
- [ ] Cloud deployment.

## Project Philosophy

StudyMind AI is being developed incrementally, with an emphasis on understanding architectural decisions, maintainability, separation of concerns, and practical AI integration.

The goal is not simply to integrate an LLM into an application, but to build a complete learning platform around reliable document processing, retrieval, and intelligent learning workflows.

## Author

**Ulaş Demir**

Full-Stack .NET Developer | AI Applications Master's Student

GitHub: [@ulasfe](https://github.com/ulasfe)

---

*StudyMind AI — Turning learning materials into interactive learning experiences.*