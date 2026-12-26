# RestSharpPaymentsProject
Created to store RestSharp project.
REPOSITORY NAME

CSharp-RestSharp-API-Automation

DESCRIPTION
# C# API Automation Framework – RestSharp | NUnit | GitHub Actions

## Project Overview

This repository contains an end-to-end API Automation Framework developed using **C#, RestSharp, NUnit and ASP.NET Core**.

The project focuses on automating REST API validation through a reusable framework architecture, covering authentication, positive and negative test scenarios, data-driven testing, API chaining, response validation, logging and reporting.

It also demonstrates CI/CD integration using GitHub Actions to automate application build, API startup, test execution and report generation.

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Programming language |
| .NET 10 | Application and test framework |
| ASP.NET Core | Payment REST API |
| RestSharp | API automation |
| NUnit | Test execution and assertions |
| System.Text.Json | JSON serialization and deserialization |
| NLog | Execution logging |
| Allure Reports | Test reporting |
| GitHub Actions | CI/CD pipeline |
| JSON | Configuration and external test data |

## Framework Architecture

The framework follows a reusable and modular structure to improve maintainability and scalability.

```text
MicroserviceProject
│
├── PaymentService
│   └── Program.cs
│
├── PaymentService.Tests
│   │
│   ├── Base
│   │   └── BaseTest.cs
│   │
│   ├── Helpers
│   │   ├── ApiClient.cs
│   │   ├── LoggerHelper.cs
│   │   └── TestDataReader.cs
│   │
│   ├── Tests
│   │   └── PaymentsTests.cs
│   │
│   ├── TestData
│   │   ├── PaymentTestData.json
│   │   ├── PaymentTestData.cs
│   │   └── PaymentDataSource.cs
│   │
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   ├── appsettings.QA.json
│   ├── NLog.config
│   └── allureConfig.json
│
├── .github
│   └── workflows
│       └── api-automation.yml
│
└── README.md
```

## Key Features Implemented

### 1. Authentication and Authorization
- Login API automation.
- Dynamic access token extraction from login response.
- Bearer token authentication through request headers.
- Reusable authentication across API requests.
- Unauthorized access validation (HTTP 401).

### 2. API Automation
- GET and POST request automation using RestSharp.
- HTTP status code validation.
- JSON response validation.
- Dynamic response data extraction.
- API chaining (POST → GET).
- Positive and negative test scenarios.

### 3. Data-Driven Testing
- External test data maintained in JSON files.
- NUnit TestCase and TestCaseSource implementation.
- Multiple positive and negative payment scenarios.
- Reusable test data reading mechanism.

### 4. Framework Design
- Reusable API client implementation.
- Common test initialization and cleanup.
- Centralized configuration management.
- Environment-specific configuration.
- Exception handling and execution logging.

### 5. Logging and Reporting
- NLog integration for execution logs.
- Allure integration for interactive HTML test reports.
- Test execution status and result visibility.

### 6. CI/CD Integration – GitHub Actions

GitHub Actions is configured to automate the API automation execution pipeline.

**Pipeline workflow:**

1. Checkout source code.
2. Set up .NET environment.
3. Restore NuGet dependencies.
4. Build the Payment API.
5. Start the Payment API.
6. Verify API availability.
7. Execute NUnit automation tests.
8. Generate Allure HTML reports.
9. Publish test results and reports as GitHub Actions artifacts.

The workflow supports:
- Automatic execution on push.
- Pull request validation.
- Manual workflow execution through GitHub Actions.
- Development and QA environment selection (QA requires a configured QA endpoint).

## Test Coverage

The framework currently contains **19 passing test cases**.

| Test Scenario | Validation |
|---|---|
| Login API | Successful
