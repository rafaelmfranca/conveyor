# Conveyor

A lightweight job scheduling system demonstrating queue-based processing with .NET 10, PostgreSQL, and
RabbitMQ.

## Tech Stack

- .NET 10 (Minimal APIs)
- PostgreSQL
- RabbitMQ (via MassTransit)
- Clean Architecture

## Quick Start

  ```bash
  # Start services
  docker-compose up -d

  # Run API
  dotnet run --project apps/Api/Api.csproj

  # Run Worker (separate terminal)
  dotnet run --project apps/Worker/Worker.csproj

  # Create a job
  curl -X POST http://localhost:5165/api/jobs \
    -H "Content-Type: application/json" \
    -d '{"name":"Test Job","type":"TestWork","payload":{},"maxAttempts":3}'