# Automation Framework for API Testing using RestSharp

This is an automation framework designed for executing automated tests for APIs using Selenium, NUnit, and RestSharp.
The framework is structured to support modular and scalable test automation.

## Framework Architecture

### Test.Core

This core contains the fundamental components of the automation framework for defining methods to interact with browsers and call APIs.

The Automation Core contains:

-   API: Defines methods to interact with the application using APIs (implemented using RestSharp).
-   Browsers: Defines the driver setup for automation.
-   Shared: Defines a structure to store reusable data and share that data between tests.
-   Utils: Defines utilities for handling configurations, exporting test reports, reading JSON files, formatting file paths, etc.

### DemoQA.Services

This project contains the services for calling APIs using Rest Requests:

-   Constants: Defines endpoints and messages for APIs.
-   DTOs: Defines the structures of data transfer objects (DTOs) for requests and responses used for creating REST requests and handling REST responses.
-   Services: Defines the services, including relevant API-specific calling methods for test scenarios.

### DemoQA.APITesting

This project contains the relevant components for executing automated API tests:

-   Constants: Defines error codes with relevant messages and file directories.
-   Models: Defines models to access account data.
-   Providers: Defines components for the generation and injection of test data into test methods.
-   Tests: Defines test methods for test scenarios.

## Getting Started

1. Clone the repository.
2. Configure the `appsettings.json` file in the test project (DemoQA.APITesting/Configurations) to match the target testing environment.
3. Configure the `account.json` file in the Resources/Data folder in the test project to use personal credentials (optional).
4. Build the solution (using the `dotnet build` command, etc.).
5. Run the tests using the NUnit Test Runner or the `dotnet test` command.

## Requirements

-   .NET 8.0 SDK
-   Selenium WebDriver
-   NUnit Framework

## License

This project does not have any license.
