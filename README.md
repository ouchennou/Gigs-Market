# GigsMarket Project

A marketplace platform for gigs and events management.

## Prerequisites

- Node.js (v16 or higher)
- Docker and Docker Compose
- Git

## Quick Start with Docker

1. Clone the repository:
```bash
git clone git@github.com:ouchennou/GigsMarket.git
cd GigsMarket
```

2. Create a `.env` file in the root directory:
```bash
POSTGRES_DB=gigsmarket
POSTGRES_USER=admin
POSTGRES_PASSWORD=your_secure_password
```

3. Start the application:
```bash
docker-compose up -d
```

4. Access the applications:
- Frontend: http://localhost:4300
- Backend API: http://localhost:5211
- Database: localhost:5432

## Manual Setup

### Frontend (Angular)
```bash
cd angular-client
npm install
ng serve
```
The frontend will be available at `http://localhost:4200`

### Backend (.NET)
```bash
cd GigsMarket.API
dotnet restore
dotnet run
```
The API will be available at `http://localhost:5211`

## Development

- Frontend code is in the `angular-client` directory
- Backend code is in the `GigsMarket.API` directory
- Database migrations are in `GigsMarket.Infrastructure`

## Docker Commands

- Start services: `docker-compose up -d`
- Stop services: `docker-compose down`
- View logs: `docker-compose logs -f`
- Rebuild services: `docker-compose up -d --build`


## License

This project is licensed under the MIT License.