# Assignment – Master Data Ingestion & Monitoring Dashboard

## Overview

This project is a .NET 8 Web API and React application that simulates a real-world Master Data Ingestion Platform. It provides REST APIs for Customer and Item master data ingestion, validates incoming requests, stores them in staging tables, processes them asynchronously using background workers, populates master tables, and provides a real-time monitoring dashboard.

The application demonstrates enterprise integration patterns such as asynchronous processing, staging, validation, background services, repository pattern, and dashboard monitoring.

---

# Technology Stack

## Backend

* ASP.NET Core 8 Web API
* C#
* Dapper
* SQL Server
* BackgroundService
* Swagger

## Frontend

* React
* Axios
* Bootstrap 5
* React Icons
* Recharts

## Database

SQL Server

---

# Solution Architecture

```
Client (React)
      │
      ▼
Customer API / Item API
      │
      ▼
Validation Layer
      │
      ▼
Staging Log Tables
(log_customer_ingestion)
(log_item_ingestion)
      │
      ▼
Background Worker
(Runs every 2 seconds)
      │
      ▼
Processor Service
      │
      ▼
Master Tables

T_REGION
T_CITY
T_PAYMENT_TERM
T_CHANNEL

T_BRAND
T_CATEGORY
T_UOM
T_ITEM
T_ITEM_UOM

T_CUSTOMER
```

---

# Project Structure

```
Assignment.Server

│
├── Controllers
│      CustomerController
│      ItemController
│      DashboardController
│
├── DTOs
│      Customer
│      Item
│      Dashboard
│      Common
│
├── Entities
│
├── Repositories
│      CustomerRepository
│      ItemRepository
│      DashboardRepository
│      MasterRepository
│
├── Services
│      CustomerIngestionService
│      ItemIngestionService
│      CustomerProcessorService
│      ItemProcessorService
│
├── Validators
│      CustomerValidator
│      ItemValidator
│
├── BackgroundWorkers
│      CustomerProcessorWorker
│      ItemProcessorWorker
│
└── Program.cs
```

---

# Functional Flow

## Customer Flow

```
POST Customer API

↓

Validate Request

↓

Insert into log_customer_ingestion

↓

Return Reference ID

↓

Background Worker

↓

Process Pending Records

↓

Insert Masters

↓

Insert / Update Customer

↓

Update Process Status
```

---

## Item Flow

```
POST Item API

↓

Validate Request

↓

Insert into log_item_ingestion

↓

Return Reference ID

↓

Background Worker

↓

Process Pending Records

↓

Insert Masters

↓

Insert Item

↓

Insert Item UOM

↓

Update Process Status
```

---

# Features

## Customer API

* Customer Validation
* Staging
* Async Processing
* Customer Upsert
* Region Upsert
* City Upsert
* Channel Upsert
* Payment Term Upsert

---

## Item API

* Item Validation
* Brand Upsert
* Category Upsert
* UOM Upsert
* Item Upsert
* Item UOM Mapping
* Background Processing

---

# Dashboard

The dashboard provides real-time monitoring of the ingestion pipeline.

## Summary Cards

Displays

* Total Requests
* Customer Requests
* Item Requests
* API Success Rate

---

## Domain Performance

Shows

Customer

* Total Requests
* API Success %
* Processing Success %

Item

* Total Requests
* API Success %
* Processing Success %

---

## API Status Chart

Displays

* Success (202)
* Failure (400)

using Pie Chart.

---

## Processing Status

Displays

* Processed
* Pending
* Error

using Bar Chart.

---

## Request Logs

Displays

* Reference ID
* Domain
* Request Time
* HTTP Status
* Validation Details
* Processing Status
* Raw JSON

Supports

* Search
* Filter
* View Request Payload

---

## JSON Viewer

Displays formatted JSON payload.

---

## JSON Request Editor

Allows manual API testing directly from the dashboard.

Supports

* New Customer Request
* New Item Request

Users can paste or type JSON and submit requests without Postman.

---

# Background Processing

Customer and Item requests are processed asynchronously.

Background workers execute every **2 seconds**.

Responsibilities

* Read pending staging records
* Deserialize payload
* Populate master tables
* Upsert transactional tables
* Update processing status

---

# Database Tables

## Staging

```
log_customer_ingestion

log_item_ingestion
```

---

## Customer Masters

```
T_REGION

T_CITY

T_PAYMENT_TERM

T_CHANNEL

T_CUSTOMER
```

---

## Item Masters

```
T_BRAND

T_CATEGORY

T_UOM

T_ITEM

T_ITEM_UOM
```

---

# API Endpoints

## Customer

```
POST /api/customers/ingest
```

---

## Item

```
POST /api/items/ingest
```

---

## Dashboard

```
GET /api/dashboard/summary

GET /api/dashboard/customers

GET /api/dashboard/items

GET /api/dashboard/details/{id}
```

---

# Design Patterns Used

* Repository Pattern
* Dependency Injection
* Service Layer
* Background Worker Pattern
* DTO Pattern
* Validation Pattern
* Repository + Dapper
* Async Programming

---

# Frontend Components

```
Dashboard

Header

SummaryCards

DomainBreakdown

ApiStatusChart

ProcessingChart

LogsTable

RequestModal

JsonEditorModal
```

---

# Dashboard Features

* Live monitoring
* Real-time statistics
* Modern responsive UI
* Search
* Filter
* JSON Viewer
* JSON Request Editor
* Responsive charts
* Progress indicators
* Status badges

---

# Error Handling

* Request validation
* Invalid JSON detection
* Processing exception handling
* Error logging
* Process status tracking

---

# How to Run

## Backend

```
1. Open Assignment.Server

2. Configure SQL Server connection string

3. Restore NuGet packages

4. Build solution

5. Run Web API
```

---

## Frontend

```
cd assignment.client

npm install

npm run dev
```

---

# Dashboard Workflow

```
Create Customer Request

↓

Validate

↓

Store in Staging

↓

Background Worker

↓

Master Tables Updated

↓

Dashboard Refresh

↓

Charts Updated

↓

Logs Updated
```

---

# Key Highlights

* Enterprise architecture
* Layered design
* Background processing
* Real-time monitoring
* Repository Pattern
* Dapper implementation
* SQL Server
* Responsive React Dashboard
* Modern UI
* JSON API testing interface
* Search and filtering
* Processing status monitoring

---

# Future Enhancements

* Authentication & Authorization (JWT)
* SignalR for real-time dashboard updates
* Export to Excel/PDF
* Dashboard auto-refresh timer
* Audit history
* Retry failed requests
* Pagination & sorting
* Role-based access control
* Email notifications
* Docker support
* Azure deployment
* Unit & Integration Tests

---

# Author

Assignment Project

Master Data Ingestion & Monitoring Dashboard

Developed using ASP.NET Core, SQL Server, React, Bootstrap, Dapper, and Recharts.

## Dashboard

Real-time monitoring dashboard.

<img width="959" height="445" alt="image" src="https://github.com/user-attachments/assets/9832d61d-44ce-452c-9cf5-e5f492f2aea5" />

<img width="954" height="354" alt="image" src="https://github.com/user-attachments/assets/46254438-6f3b-41b0-ad7d-db39757ae9cc" />
<img width="956" height="440" alt="image" src="https://github.com/user-attachments/assets/e3393212-c75d-4d49-b33b-cf7291e6c8ac" />
<img width="955" height="443" alt="image" src="https://github.com/user-attachments/assets/d393db8f-2e76-459f-97f4-dc45219528c8" />
<img width="953" height="437" alt="image" src="https://github.com/user-attachments/assets/b6d352c3-35f9-46df-8e3a-73f922639526" />






