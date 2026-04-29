#  Package Tracker

![.NET](https://img.shields.io/badge/.NET-10-512bd4?style=for-the-badge&logo=dotnet)
![Docker](https://img.shields.io/badge/Docker-Enabled-2496ed?style=for-the-badge&logo=docker)
![MSSQL](https://img.shields.io/badge/MSSQL-Server-cc2927?style=for-the-badge&logo=microsoft-sql-server)
![ELK Stack](https://img.shields.io/badge/ELK-Stack-005571?style=for-the-badge&logo=elastic-stack)

An enterprise-grade package tracking system built with **.NET 10**, leveraging the **ELK Stack (Elasticsearch, Logstash, Kibana)** for high-performance logging and search capabilities.

---

##  Tech Stack

| Component | Technology |
| :--- | :--- |
| **Backend Framework** | .NET 10 (C#) |
| **Primary Database** | Microsoft SQL Server 2022 |
| **Search Engine** | Elasticsearch 8.11.0 |
| **Data Visualization** | Kibana 8.11.0 |
| **Logging Library** | Serilog |
| **Authentication** | JWT (JSON Web Tokens) |
| **ORM** | Entity Framework Core |

---

##  Quick Start

The project is fully containerized. Docker Compose handles database creation and automatic data seeding using pre-defined SQL scripts.


### 1. Clone the repository 
```bash
git clone https://github.com/ddygas/shadows-trainee-04.2026.git
cd PackageTracker
```

### 2. Run infrastructure via Docker Desktop
```bash
docker-compose up -d
```
### 3. Verify services
* Web API: ```http://localhost:5111/swagger```
* Kibana: ```http://localhost:5601```
* Elasticsearch: ```http://localhost:9200```




> **Note:** Docker is primarily intended for Linux. macOS and Windows require additional XServer configuration.

## Service Endpoints

| Service             | URL                    |
|:--------------------|:-----------------------|
| **Web API**         | https://localhost:5111 |
| **Kibana**          | http://localhost:5601  |
| **Elasticsearch**   | http://localhost:9200  |
| **MSSQL**           | localhost,1433         |

## Development Guide

### Local Configuration
To run the API loccaly outside of Docker, ensure your **appsettings.json** points to your SQL 
### Server instance 
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=PackageTrackerDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```
### Logging & Monitoring
This project uses **Serilog** with custom Enrichers. Every log enty automatically contains:
* ```MachineName```: The host where the API is running.
* ```ThreadId```: ID of the thread processing the request.
* ```Application```: Application name for easy filtering.

### To view logs in Kibana:
1. Go to **Stack Management > Data Views.**.
2. Create a new Data View with index pattern: ```package-tracker-logs-*```.
3. Discover your logs in the **Analytics > Discover** tab.


### Project Structure
* ```/PackageTracker.Api/Controllers```: API Endpoints (Carriers, Packages, Users).
* ```/PackageTracker.Api/Middleware```: Custom request/response logging.
* ```/PackageTracker.Core/Entities```: Database models.
* ```/PackageTracker.Core/DTOs```: Data Transfer Objects for API contracts.
* ```/PackageTracker.Core/Mappings```: AutoMapper profiles.
* ```/Data/Scripts```: SQL initialization and seed data (01-create-database.sql, 02-seed-data.sql).

### Database Management

Using **Entity Framework Core** with the SQL Server provider.

* **Add a new migration:**
```bash
dotnet ef migrations add <MigrationName>
```
* **Update local database:**
```bash
dotnet ef database update 
```



### Contribution Workflow
1. **Bramching Strategy:** Always create a feature branch ```git checkout -b feat/your-feat-name```.
2. **Coding Standars:** Ensure all logs use the established **Serilog** patterns.
3. **Environment:** Set ```ASPNETCORE_ENVIRONMENT=Development``` for detailed error pages.
4. **Pull Request:** Submit your PR with a clear desciption of changes