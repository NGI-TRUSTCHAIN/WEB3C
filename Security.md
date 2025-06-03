**WB3C Project 23/05/2025**
#
#
# ![](Aspose.Words.7889f825-a622-4b52-a979-89501ebef6ac.001.png)
# **Technical  Analisys**



## **1. Introduction**
### **Project Overview**
WB3C is a modular and scalable solution designed to manage blockchain operations, asset migration, and digital payment workflows. The system is composed of integrated client-server components, built on a modern architecture enabling interoperability across multiple blockchain networks.
### **Main Objectives**
- Provide an intuitive user interface to enable NFT transfers across heterogeneous blockchains.
- Ensure data security, integrity, and traceability during transactions.
- Integrate third-party services such as Stripe for payments and AWS Secrets Manager for credential management.
- Support scalability, maintainability, and automation of operations.
### **Business Context and Requirements**
- Core Requirements: Blockchain transaction management, QR code generation, payment processing, and data migration.
- Target Users: System administrators and end users interacting with NFTs, blockchains, and digital payment systems.
-----
## **2. System Architecture**
### **Architectural Overview**
- The WB3C solution is structured around three core components:
- Frontend: Blazor WebAssembly application providing the user interface.
- Backend: RESTful services developed with ASP.NET Core.
- Database: Microsoft SQL Server for persistent data storage.
- **Frontend**: Blazor WebAssembly
- **Backend**: ASP.NET Core 9.0
- **Database**: SQL Server 2024
- **Communication**: RESTful API over HTTP/HTTPS using JSON
- **Design Patterns**: Dependency Injection, Repository Pattern
-----
### **Architectural schema**

2\.1 High level schema 
## ![](Aspose.Words.7889f825-a622-4b52-a979-89501ebef6ac.002.png)

2\.2 High level schema 
## ![](Aspose.Words.7889f825-a622-4b52-a979-89501ebef6ac.003.png)
##
##
##
##
##


## **3. Backend (Server)**
### **Technologies and Languages**
- **Languages**: C#
- **Frameworks**: ASP.NET Core 9.0, Entity Framework Core
- **Utilities**: Hangfire (background job scheduler), PuppeteerSharp (PDF rendering)
### **Project Structure**
- Layers**: Controllers, Services, Repositories**
- Authentication and Authorization**: JWT-based**
- Logging and Monitoring**: ILogger, OpenTelemetry**
- Configuration**: appsettings.json**
### **External Service Integrations**
- Stripe **– Payment processing**
- AWS Secrets Manager **– Secure credential storage**
-----
## **4. Frontend (Client)**
### **Framework and Structure**
- **Framework**: Blazor WebAssembly
- **Structure**: Pages, Components, Services
- **State Management**: Handled via Dependency Injection
### **Communication and Security**
- Client-Server Communication**: HttpClient over REST**
- Authentication**: JWT**
- Error Handling & Notifications**: Visual feedback through Blazor components**


-----
## **5. API**
### **Specifications and Security**
- **Type**: RESTful
- **Format**: JSON
- **HTTP Status Codes**: 200 (OK), 400 (Bad Request), 500 (Internal Server Error)
- **Security Mechanisms**: CORS, JWT
### **Documentation**
- Tool**: Swagger / OpenAPI**
-----
## **6. Database & Persistence**
### **Schema and Management**
- **ER Schema**: Includes tables for users, transactions, logs, and system configurations
- **Migrations**: Managed via Entity Framework Core
- **Backup/Restore**: Automated SQL Server procedures
-----
## **7. Security**
### **Protection Mechanisms**
- Credential Management**: AWS Secrets Manager**
- Authentication/Authorization**: JWT**
- Threat Protection**: XSS, CSRF, SQL Injection**
- Encryption**: Enforced in transit (HTTPS) and at rest**
-----
## **8. DevOps & Deployment**
### **Environments**
- Supported environments: Development, Staging, Production
### **CI/CD Pipeline**
- **Tooling**: Azure DevOps
- **Containers**: Docker
- **Monitoring**: Application Insights
-----
## **9. Testing**
### **Strategies and Tools**
- Testing Types**: Unit Testing, Integration Testing**
- Frameworks**: xUnit, NUnit, Moq**
- Coverage Reporting**: coverlet.collector**
-----
## **10. Operational Manual**
### **Local Setup**
- Clone the repository
- Configure appsettings.json
- Run the application using dotnet run
### **Common Commands**
- dotnet build
- dotnet test
-----
## **11. Maintenance and Evolution**
### **Roadmap**
- API enhancements
- Support for additional blockchain networks
### **Versioning**
- Follows Semantic Versioning
###
### **Critical Dependencies**
- Entity Framework Core
- Stripe.net
- Nethereum
- Algorand SDK
-----
## **12. NuGet Packages Summary**

|**Project**|**Key Packages**|
| :-: | :-: |
|**PaymentLibrary**|EF Core 9.0.4, Stripe.net 47.4.0|
|**PaymentLibrary.Model**|Newtonsoft.Json 13.0.3|
|**UtilsLibrary**|Microsoft.AspNetCore.Http.Abstractions 2.3.0|
|**WB3C.BridgeChain**|Algorand2, Nethereum.Web3, Pinata.Client, ImageSharp|
|**WB3C.Common**|QRCoder, ImageSharp|
|**WB3C.DataAccess**|EF Core, RestSharp|
|**WB3C.MigrationToolApp**|Blazor WebAssembly, HtmlRenderer.PdfSharp|
|**WB3C.MigrationToolOracleWebServer**|AWS SDK, Hangfire, PuppeteerSharp|
|**WB3C.UnitTest**|coverlet.collector, xUnit, NUnit, Moq|
#

##
## **12. Rest API** 

**Endpoint:** https://<base\_uri>/v1/oracleactions/ 

**Headers:**

Authentication: “Bearer <Token>” 

|**HTTP method**|**URI**|**Arguments**|**Return value**|**Description**|
| :- | :- | :- | :- | :- |
|**GET**|/oracleactions/status|None|ApiResponse<string>|Returns the status of the Oracle Actions service|
|**POST**|/oracleactions/sourceblockchainverification|RequestSourceBlockchainVerificationDTO requestSourceBlockchainVerificationDTO|ApiResponse<SourceBlockchainTransactionDetailsDTO>|Verifies the source blockchain transaction and return source blockchain information to display to user|
|**POST**|/oracleactions/payment|RequestPaymentDTO requestPaymentDTO|ApiResponse<ResponsePaymentDTO>|Processes a payment request|
|**POST**|/oracleactions/exporttoblockchain|Guid duplicationRequestId|ApiResponse<string>|Exports data to the destination blockchain|
|**POST**|/oracleactions/StripeWebHookAsync|object body|IResult|Handles Stripe webhook events|

**

**Endpoint:** https://<base\_uri>/v1/chains/ 

**Headers:**

Authentication: “Bearer <Token>” 

|**HTTP method**|**URI**|**Arguments**|**Return value**|**Description**|
| :- | :- | :- | :- | :- |
|**GET**|/chains|None|ActionResult<IEnumerable<ChainDTO>>|Returns a list of chains|
|**GET**|/chains/{id}|Guid id|ActionResult<ChainDTO>|Returns a specific chain by ID|
|**POST**|/chains|ChainDTO chainDTO|ActionResult<ChainDTO>|Creates a new chain|
|**PUT**|/chains/{id}|Guid id|` `ChainDTO chainDTO|IActionResult|
|**DELETE**|/chains/{id}|Guid id|IActionResult|Deletes a chain by ID|



![](Aspose.Words.7889f825-a622-4b52-a979-89501ebef6ac.004.png)


**Endpoint:** https://<base\_uri>/v1/payment/ 

**Headers:**

Authentication: “Bearer <Token>” 

|**HTTP method**|**URI**|**Arguments**|**Return value**|**Description**|
| :- | :- | :- | :- | :- |
|**GET**|/payment|None|ActionResult<IEnumerable<PaymentDTO>>|Returns a list of payment|
|**GET**|/payment/{id}|Guid id|ActionResult<PaymentDTO>|Returns a specific payment by ID|
|**POST**|/ payment|PaymentDTO paymentDTO|ActionResult<PaymentDTO>|Creates a new payment|
|**PUT**|/payment/{id}|Guid id|` `PaymentDTO paymentDTO|IActionResult|
|**DELETE**|/payment/{id}|Guid id|IActionResult|Deletes a payment by ID|



![](Aspose.Words.7889f825-a622-4b52-a979-89501ebef6ac.005.png)
## **13. Git Repository**
Releasing the project on Git requires a thorough analysis to ensure that the code is managed securely, in an organized manner, and in compliance with best practices. Below is a detailed analysis for the release of the WB3C.MigrationToolOracleWebServer project on Git, addressing technical, security, and management aspects.
## Repository Structure
To publish the project on Git, it is important to organize the repository in a clear and structured way. The project structure should include:

- src/: Contains the project source code.
- tests/: Contains unit and integration tests.
- docs/: Technical and functional documentation.
- .gitignore: To exclude sensitive or unnecessary files from the repository.
- README.md: To provide an overview of the project.
- LICENSE: To specify the project’s license (if applicable).
## **Git Workflow**
Implement a Git workflow to manage development and release processes. A commonly used example is GitFlow, which includes:

- - main: Contains stable, production-ready code.
- - develop: Contains code under active development.
- - feature/\*: For developing new features.
- - hotfix/\*: For quick fixes on the main branch.
# **14. LOGGING** 
Log management is crucial for application monitoring, diagnostics, and debugging. The project uses the .NET ILogger framework, with custom configurations and implementations tailored to each module's needs. Additionally, the PaymentLibrary project includes functionality to write logs to dedicated database tables.The project leverages **ILogger** in compliance with **OpenTelemetry** standards, ensuring compatibility with distributed tracing and monitoring tools, thereby enhancing observability in complex environments.
## **Technologies Used**
The project is developed using .NET 9.0 with the **Microsoft.Extensions.Logging** namespace for flexible log outputs.
# NuGet Packages Used
- Microsoft.Extensions.Logging: Provides the ILogger interface and base implementations for logging.
- Microsoft.Extensions.Logging.Console: Enables writing logs to the console during local development or execution.
- Microsoft.EntityFrameworkCore.SqlServer: Used in PaymentLibrary for interaction with SQL Server.
- Hangfire (only in WB3C.MigrationToolOracleWebServer): Used for scheduled job management.
## **Logging Implementation**
- The ILogger framework is used across controllers and services to log requests, responses, and key events.
## **Log Destinations**
- - Console
- - File or other providers
- - payment.log table in the database (via PaymentLibrary)
## **Summary**
- The system uses ILogger for application-level logging with OpenTelemetry standards to ensure effective monitoring and diagnostics.
## **15. UNIT TEST**
The **WB3C.UnitTest** project verifies WB3C system functionalities. It ensures code correctness, error handling, and robustness.
## **Technologies Used**
- .NET 9.0
- C# (LangVersion: latest)
- Test Frameworks (xUnit, NUnit, etc.)
## **NuGet Packages Used**
- Coverlet.collector (v6.0.4): Code coverage collection.
- Microsoft.NET.Test.Sdk (v17.13.0): Test execution support.
- Moq (v4.20.72): Dependency mocking.
- NUnit (v4.3.2): Testing framework.
- xUnit (v2.9.3): Lightweight testing framework.
- xunit.runner.visualstudio (v3.1.0): Visual Studio integration.
## **Project Structure**
Includes tests for controllers, services, DTOs, and models.
## **Key Configurations**
- - Nullable: enable
- - ImplicitUsings: enable
- - IsPackable: false
## **Unit Test Objectives**
- Validate core functionality behavior.
- Ensure proper error and exception handling.
- Correctly simulate external dependencies via mocking.
- Provide sufficient code coverage to detect regressions.
# **Test Report**
- Test results for OracleActionsControllerTests and EncryptionControllerTests are fully documented.
# **Final Remarks**
- - OracleActionsControllerTests: Covers successful and exceptional flows.\
- - EncryptionControllerTests: Covers valid input, invalid cases, and exception handling.
##
**
## **Test Report (**Unit Test: OracleActionsControllerTests)
**Total Tests: 12**

|Test Name|Description|Expected Result|
| :-: | :-: | :-: |
|**GetStatusAsync\_ReturnsOkResult**|Verifies that GetStatusAsync returns an Ok result.|OkObjectResult with value "Oracle Actions is running".|
|**CredentialDetailAsync\_ReturnsOkResult\_WhenServiceReturnsData**|Verifies that CredentialDetailAsync returns an Ok result with valid data.|OkObjectResult with expected data.|
|**CredentialDetailAsync\_ReturnsBadRequest\_WhenExceptionIsThrown**|Verifies that CredentialDetailAsync returns a BadRequest result on exception.|BadRequestObjectResult with error message.|
|**GetUserDuplicationRequestAsync\_ReturnsOkResult\_WhenServiceReturnsData**|Verifies that GetUserDuplicationRequestAsync returns an Ok result with valid data.|OkObjectResult with expected data.|
|**GetUserDuplicationRequestAsync\_ReturnsBadRequest\_WhenExceptionIsThrown**|Verifies that GetUserDuplicationRequestAsync returns a BadRequest result on exception.|BadRequestObjectResult with error message.|
|**GetDestinationChainAsync\_ReturnsOkResult\_WhenServiceReturnsData**|Verifies that GetDestinationChainAsync returns an Ok result with valid data.|OkObjectResult with expected data.|
|**GetDestinationChainAsync\_ReturnsBadRequest\_WhenExceptionIsThrown**|Verifies that GetDestinationChainAsync returns a BadRequest result on exception.|BadRequestObjectResult with error message.|


|**GetCheckoutUrlAsync\_ReturnsOkResult\_WhenServiceReturnsData**|**Verifies that GetCheckoutUrlAsync returns an Ok result with a valid URL.**|**OkObjectResult with expected URL.**||||
| :- | :- | :- | :- | :- | :- |
|**GetCheckoutUrlAsync\_ReturnsBadRequest\_WhenExceptionIsThrown**|Verifies that GetCheckoutUrlAsync returns a BadRequest result on exception.|BadRequestObjectResult with error message.||||
|**HandlePaymentAsync\_ReturnsOkResult\_WhenServiceReturnsData**|Verifies that HandlePaymentAsync returns an Ok result with valid data.|OkObjectResult with expected data.||||
|||||||
|**HandlePaymentAsync\_ReturnsBadRequest\_WhenExceptionIsThrown**|Verifies that HandlePaymentAsync returns a BadRequest result on exception.|BadRequestObjectResult with error message.||||
|**PostExportToBlockchainAsync\_ReturnsOkResult\_WhenServiceReturnsData**|Verifies that PostExportToBlockchainAsync returns an Ok result with valid data.|OkObjectResult with expected data.||||
### -----
## **Unit Test: EncryptionControllerTests**
## Total Tests: 6

|Description|Expected Result|
| :-: | :-: |
|**Encrypt\_ReturnsOkResult\_WhenPlainTextIsValid**|Verifies that Encrypt returns an Ok result with valid encrypted text.|
|**Encrypt\_ReturnsBadRequest\_WhenPlainTextIsNullOrEmpty**|Verifies that Encrypt returns a BadRequest if plaintext is null or empty.|
|**Encrypt\_ReturnsBadRequest\_WhenExceptionIsThrown**|Verifies that Encrypt returns a BadRequest on exception.|
|**Decrypt\_ReturnsOkResult\_WhenCipherTextIsValid**|Verifies that Decrypt returns an Ok result with valid decrypted text.|
|**Decrypt\_ReturnsBadRequest\_WhenCipherTextIsNullOrEmpty**|Verifies that Decrypt returns a BadRequest if ciphertext is null or empty.|
|**Decrypt\_ReturnsBadRequest\_WhenExceptionIsThrown**|Verifies that Decrypt returns a BadRequest on exception.|

-----
## **16. DataBase Sructure**
This section provides a technical overview of the current data model of the system, as defined in the relational database layer. It details the schema organization, listing each table along with its associated **schema owner (dbowner)**, **table name**, and **field-level definitions**. For every field, the key structural attributes are reported, including **maximum length**, **numeric precision**, and **scale**, where applicable.

The purpose of this documentation is to support architectural analysis, facilitate system maintenance, and provide a reliable reference for software development, data integration, and migration processes. The structure reflects the current state of the database and has been organized to promote clarity, consistency, and alignment with the overall system architecture.

|**Chains**||||||
| :-: | :- | :- | :- | :- | :- |
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|dbo|Id|uniqueidentifier|NULL|NULL|NULL|
|dbo|Name|nvarchar|MAX|NULL|NULL|
|dbo|Name|sysname|NULL|NULL|NULL|
|dbo|Description|nvarchar|MAX|NULL|NULL|
|dbo|Description|sysname|NULL|NULL|NULL|
|dbo|UrlExplorer|nvarchar|MAX|NULL|NULL|
|dbo|UrlExplorer|sysname|NULL|NULL|NULL|
|dbo|ContractAddress|nvarchar|MAX|NULL|NULL|
|dbo|ContractAddress|sysname|NULL|NULL|NULL|
|dbo|AdminAddress|nvarchar|MAX|NULL|NULL|
|dbo|AdminAddress|sysname|NULL|NULL|NULL|
|dbo|RPCUrl|nvarchar|MAX|NULL|NULL|
|dbo|RPCUrl|sysname|NULL|NULL|NULL|
|dbo|Logo|nvarchar|MAX|NULL|NULL|
|dbo|Logo|sysname|NULL|NULL|NULL|
|dbo|KeyVaultSecretRPCApiKey|nvarchar|MAX|NULL|NULL|
|dbo|KeyVaultSecretRPCApiKey|sysname|NULL|NULL|NULL|
|dbo|KeyVaultSecretAdminAddressPrivateKey|nvarchar|MAX|NULL|NULL|
|dbo|KeyVaultSecretAdminAddressPrivateKey|sysname|NULL|NULL|NULL|
|dbo|KeyVaultSecretIPFSApiKey|nvarchar|MAX|NULL|NULL|
|dbo|KeyVaultSecretIPFSApiKey|sysname|NULL|NULL|NULL|
|dbo|KeyVaultSecretIPFSApiSecret|nvarchar|MAX|NULL|NULL|
|dbo|KeyVaultSecretIPFSApiSecret|sysname|NULL|NULL|NULL|
|dbo|CreatedAt|datetime2|NULL|NULL|7|
|dbo|UpdatedAt|datetime2|NULL|NULL|7|
|dbo|IsDeleted|bit|NULL|NULL|NULL|
|dbo|DeletedAt|datetime2|NULL|NULL|7|
|dbo|User|nvarchar|MAX|NULL|NULL|
|dbo|User|sysname|NULL|NULL|NULL|
|dbo|ExplorerName|nvarchar|MAX|NULL|NULL|
|dbo|ExplorerName|sysname|NULL|NULL|NULL|
|dbo|OpenSeaBaseUrl|nvarchar|MAX|NULL|NULL|
|dbo|OpenSeaBaseUrl|sysname|NULL|NULL|NULL|
| ||||||
|**DuplicationRequests**||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|dbo|Id|uniqueidentifier|NULL|NULL|NULL|
|dbo|PaymentId|uniqueidentifier|NULL|NULL|NULL|
|dbo|PaymentState|int|NULL|NULL|NULL|
|dbo|DestinationChainId|uniqueidentifier|NULL|NULL|NULL|
|dbo|UserNameCompany|nvarchar|MAX|NULL|NULL|
|dbo|UserNameCompany|sysname|NULL|NULL|NULL|
|dbo|UserEmail|nvarchar|MAX|NULL|NULL|
|dbo|UserEmail|sysname|NULL|NULL|NULL|
|dbo|DestinationNFTName|nvarchar|MAX|NULL|NULL|
|dbo|DestinationNFTName|sysname|NULL|NULL|NULL|
|dbo|DestinationNFTTransaction|nvarchar|MAX|NULL|NULL|
|dbo|DestinationNFTTransaction|sysname|NULL|NULL|NULL|
|dbo|DestinationNFTState|int|NULL|NULL|NULL|
|dbo|DestinationNFTError|nvarchar|MAX|NULL|NULL|
|dbo|DestinationNFTError|sysname|NULL|NULL|NULL|
|dbo|SourceNFTName|nvarchar|MAX|NULL|NULL|
|dbo|SourceNFTName|sysname|NULL|NULL|NULL|
|dbo|SourceNFTAssetId|nvarchar|MAX|NULL|NULL|
|dbo|SourceNFTAssetId|sysname|NULL|NULL|NULL|
|dbo|SourceNFTUnitName|nvarchar|MAX|NULL|NULL|
|dbo|SourceNFTUnitName|sysname|NULL|NULL|NULL|
|dbo|SourceNFTSender|nvarchar|MAX|NULL|NULL|
|dbo|SourceNFTSender|sysname|NULL|NULL|NULL|
|dbo|SourceNFTReceiver|nvarchar|MAX|NULL|NULL|
|dbo|SourceNFTReceiver|sysname|NULL|NULL|NULL|
|dbo|SourceNFTTransaction|nvarchar|MAX|NULL|NULL|
|dbo|SourceNFTTransaction|sysname|NULL|NULL|NULL|
|dbo|SourceNFTTransactionUrl|nvarchar|MAX|NULL|NULL|
|dbo|SourceNFTTransactionUrl|sysname|NULL|NULL|NULL|
|dbo|CreatedAt|datetime2|NULL|NULL|7|
|dbo|UpdatedAt|datetime2|NULL|NULL|7|
|dbo|IsDeleted|bit|NULL|NULL|NULL|
|dbo|DeletedAt|datetime2|NULL|NULL|7|
|dbo|User|nvarchar|MAX|NULL|NULL|
|dbo|User|sysname|NULL|NULL|NULL|
|dbo|DestinationNFTId|int|NULL|NULL|NULL|
|dbo|DestinationNFTUrl|nvarchar|MAX|NULL|NULL|
|dbo|DestinationNFTUrl|sysname|NULL|NULL|NULL|
|dbo|UrlMetadata|nvarchar|MAX|NULL|NULL|
|dbo|UrlMetadata|sysname|NULL|NULL|NULL|
|dbo|DestinationNFTUrl2|nvarchar|MAX|NULL|NULL|
|dbo|DestinationNFTUrl2|sysname|NULL|NULL|NULL|
| ||||||
|Migrations||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|dbo|MigrationId|nvarchar|150|NULL|NULL|
|dbo|MigrationId|sysname|NULL|NULL|NULL|
|dbo|ProductVersion|nvarchar|32|NULL|NULL|
|dbo|ProductVersion|sysname|NULL|NULL|NULL|
| ||||||
|SendEmails||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|dbo|Id|uniqueidentifier|NULL|NULL|NULL|
|dbo|UserId|uniqueidentifier|NULL|NULL|NULL|
|dbo|TemplateEmail|int|NULL|NULL|NULL|
|dbo|Send|bit|NULL|NULL|NULL|
|dbo|SentTime|datetime2|NULL|NULL|7|
|dbo|DataInserimento|datetime2|NULL|NULL|7|
|dbo|SendError|nvarchar|MAX|NULL|NULL|
|dbo|SendError|sysname|NULL|NULL|NULL|
| ||||||
|AggregatedCounter||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|HangFire|Key|nvarchar|100|NULL|NULL|
|HangFire|Key|sysname|NULL|NULL|NULL|
|HangFire|Value|bigint|NULL|NULL|NULL|
|HangFire|ExpireAt|datetime|NULL|NULL|NULL|
| ||||||
|Counter||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|HangFire|Key|nvarchar|100|NULL|NULL|
|HangFire|Key|sysname|NULL|NULL|NULL|
|HangFire|Value|int|NULL|NULL|NULL|
|HangFire|ExpireAt|datetime|NULL|NULL|NULL|
|HangFire|Id|bigint|NULL|NULL|NULL|
| ||||||
|Hash||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|HangFire|Key|nvarchar|100|NULL|NULL|
|HangFire|Key|sysname|NULL|NULL|NULL|
|HangFire|Field|nvarchar|100|NULL|NULL|
|HangFire|Field|sysname|NULL|NULL|NULL|
|HangFire|Value|nvarchar|MAX|NULL|NULL|
|HangFire|Value|sysname|NULL|NULL|NULL|
|HangFire|ExpireAt|datetime2|NULL|NULL|7|
| ||||||
|Job||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|HangFire|Id|bigint|NULL|NULL|NULL|
|HangFire|StateId|bigint|NULL|NULL|NULL|
|HangFire|StateName|nvarchar|20|NULL|NULL|
|HangFire|StateName|sysname|NULL|NULL|NULL|
|HangFire|InvocationData|nvarchar|MAX|NULL|NULL|
|HangFire|InvocationData|sysname|NULL|NULL|NULL|
|HangFire|Arguments|nvarchar|MAX|NULL|NULL|
|HangFire|Arguments|sysname|NULL|NULL|NULL|
|HangFire|CreatedAt|datetime|NULL|NULL|NULL|
|HangFire|ExpireAt|datetime|NULL|NULL|NULL|
| ||||||
|JobParameter||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|HangFire|JobId|bigint|NULL|NULL|NULL|
|HangFire|Name|nvarchar|40|NULL|NULL|
|HangFire|Name|sysname|NULL|NULL|NULL|
|HangFire|Value|nvarchar|MAX|NULL|NULL|
|HangFire|Value|sysname|NULL|NULL|NULL|
| ||||||
|JobQueue||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|HangFire|Id|bigint|NULL|NULL|NULL|
|HangFire|JobId|bigint|NULL|NULL|NULL|
|HangFire|Queue|nvarchar|50|NULL|NULL|
|HangFire|Queue|sysname|NULL|NULL|NULL|
|HangFire|FetchedAt|datetime|NULL|NULL|NULL|
| ||||||
|List||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|HangFire|Id|bigint|NULL|NULL|NULL|
|HangFire|Key|nvarchar|100|NULL|NULL|
|HangFire|Key|sysname|NULL|NULL|NULL|
|HangFire|Value|nvarchar|MAX|NULL|NULL|
|HangFire|Value|sysname|NULL|NULL|NULL|
|HangFire|ExpireAt|datetime|NULL|NULL|NULL|
| ||||||
|Schema||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|HangFire|Version|int|NULL|NULL|NULL|
| ||||||
|Server||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|HangFire|Id|nvarchar|200|NULL|NULL|
|HangFire|Id|sysname|NULL|NULL|NULL|
|HangFire|Data|nvarchar|MAX|NULL|NULL|
|HangFire|Data|sysname|NULL|NULL|NULL|
|HangFire|LastHeartbeat|datetime|NULL|NULL|NULL|
| ||||||
|Set||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|HangFire|Key|nvarchar|100|NULL|NULL|
|HangFire|Key|sysname|NULL|NULL|NULL|
|HangFire|Score|float|NULL|NULL|NULL|
|HangFire|Value|nvarchar|256|NULL|NULL|
|HangFire|Value|sysname|NULL|NULL|NULL|
|HangFire|ExpireAt|datetime|NULL|NULL|NULL|
| ||||||
|State||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|HangFire|Id|bigint|NULL|NULL|NULL|
|HangFire|JobId|bigint|NULL|NULL|NULL|
|HangFire|Name|nvarchar|20|NULL|NULL|
|HangFire|Name|sysname|NULL|NULL|NULL|
|HangFire|Reason|nvarchar|100|NULL|NULL|
|HangFire|Reason|sysname|NULL|NULL|NULL|
|HangFire|CreatedAt|datetime|NULL|NULL|NULL|
|HangFire|Data|nvarchar|MAX|NULL|NULL|
|HangFire|Data|sysname|NULL|NULL|NULL|
| ||||||
|AliquotaIva||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|Payment|Id|uniqueidentifier|NULL|NULL|NULL|
|Payment|Descrizione|nvarchar|MAX|NULL|NULL|
|Payment|Descrizione|sysname|NULL|NULL|NULL|
|Payment|Aliquota|decimal|NULL|18|2|
|Payment|EndTime|datetime2|NULL|NULL|7|
|Payment|StartTime|datetime2|NULL|NULL|7|
|Payment|CreationUser|nvarchar|MAX|NULL|NULL|
|Payment|CreationUser|sysname|NULL|NULL|NULL|
|Payment|CreationDate|datetime2|NULL|NULL|7|
|Payment|ModificationUser|nvarchar|MAX|NULL|NULL|
|Payment|ModificationUser|sysname|NULL|NULL|NULL|
|Payment|ModificationDate|datetime2|NULL|NULL|7|
|Payment|Deleted|bit|NULL|NULL|NULL|
|Payment|DeletionDate|datetime2|NULL|NULL|7|
| ||||||
|AliquotaIvaHistory||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|Payment|Id|uniqueidentifier|NULL|NULL|NULL|
|Payment|Descrizione|nvarchar|MAX|NULL|NULL|
|Payment|Descrizione|sysname|NULL|NULL|NULL|
|Payment|Aliquota|decimal|NULL|18|2|
|Payment|EndTime|datetime2|NULL|NULL|7|
|Payment|StartTime|datetime2|NULL|NULL|7|
|Payment|CreationUser|nvarchar|MAX|NULL|NULL|
|Payment|CreationUser|sysname|NULL|NULL|NULL|
|Payment|CreationDate|datetime2|NULL|NULL|7|
|Payment|ModificationUser|nvarchar|MAX|NULL|NULL|
|Payment|ModificationUser|sysname|NULL|NULL|NULL|
|Payment|ModificationDate|datetime2|NULL|NULL|7|
|Payment|Deleted|bit|NULL|NULL|NULL|
|Payment|DeletionDate|datetime2|NULL|NULL|7|
| ||||||
|Log||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|Payment|Id|uniqueidentifier|NULL|NULL|NULL|
|Payment|Timestamp|datetime2|NULL|NULL|7|
|Payment|Severity|int|NULL|NULL|NULL|
|Payment|Message|nvarchar|MAX|NULL|NULL|
|Payment|Message|sysname|NULL|NULL|NULL|
|Payment|Source|nvarchar|MAX|NULL|NULL|
|Payment|Source|sysname|NULL|NULL|NULL|
|Payment|StackTrace|nvarchar|MAX|NULL|NULL|
|Payment|StackTrace|sysname|NULL|NULL|NULL|
|Payment|CorrelationId|nvarchar|MAX|NULL|NULL|
|Payment|CorrelationId|sysname|NULL|NULL|NULL|
|Payment|Request|nvarchar|MAX|NULL|NULL|
|Payment|Request|sysname|NULL|NULL|NULL|
| ||||||
|Ordine||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|Payment|Id|uniqueidentifier|NULL|NULL|NULL|
|Payment|UserId|nvarchar|MAX|NULL|NULL|
|Payment|UserId|sysname|NULL|NULL|NULL|
|Payment|DataOrdine|datetime2|NULL|NULL|7|
|Payment|AliquotaIvaId|uniqueidentifier|NULL|NULL|NULL|
|Payment|TotaleIva|decimal|NULL|18|2|
|Payment|TotaleImponibile|decimal|NULL|18|2|
|Payment|TotaleOrdine|decimal|NULL|18|2|
|Payment|FrequenzaPagamentoId|int|NULL|NULL|NULL|
|Payment|RinnovoAutomatico|bit|NULL|NULL|NULL|
|Payment|Carrello|nvarchar|MAX|NULL|NULL|
|Payment|Carrello|sysname|NULL|NULL|NULL|
|Payment|Note|nvarchar|MAX|NULL|NULL|
|Payment|Note|sysname|NULL|NULL|NULL|
|Payment|SubscriptionId|nvarchar|MAX|NULL|NULL|
|Payment|SubscriptionId|sysname|NULL|NULL|NULL|
|Payment|EndTime|datetime2|NULL|NULL|7|
|Payment|StartTime|datetime2|NULL|NULL|7|
|Payment|CreationUser|nvarchar|MAX|NULL|NULL|
|Payment|CreationUser|sysname|NULL|NULL|NULL|
|Payment|CreationDate|datetime2|NULL|NULL|7|
|Payment|ModificationUser|nvarchar|MAX|NULL|NULL|
|Payment|ModificationUser|sysname|NULL|NULL|NULL|
|Payment|ModificationDate|datetime2|NULL|NULL|7|
|Payment|Deleted|bit|NULL|NULL|NULL|
|Payment|DeletionDate|datetime2|NULL|NULL|7|
|Payment|ProgressivoOrdine|int|NULL|NULL|NULL|
| ||||||
|OrdineHistory||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|Payment|Id|uniqueidentifier|NULL|NULL|NULL|
|Payment|UserId|nvarchar|MAX|NULL|NULL|
|Payment|UserId|sysname|NULL|NULL|NULL|
|Payment|DataOrdine|datetime2|NULL|NULL|7|
|Payment|AliquotaIvaId|uniqueidentifier|NULL|NULL|NULL|
|Payment|TotaleIva|decimal|NULL|18|2|
|Payment|TotaleImponibile|decimal|NULL|18|2|
|Payment|TotaleOrdine|decimal|NULL|18|2|
|Payment|FrequenzaPagamentoId|int|NULL|NULL|NULL|
|Payment|RinnovoAutomatico|bit|NULL|NULL|NULL|
|Payment|Carrello|nvarchar|MAX|NULL|NULL|
|Payment|Carrello|sysname|NULL|NULL|NULL|
|Payment|Note|nvarchar|MAX|NULL|NULL|
|Payment|Note|sysname|NULL|NULL|NULL|
|Payment|SubscriptionId|nvarchar|MAX|NULL|NULL|
|Payment|SubscriptionId|sysname|NULL|NULL|NULL|
|Payment|EndTime|datetime2|NULL|NULL|7|
|Payment|StartTime|datetime2|NULL|NULL|7|
|Payment|CreationUser|nvarchar|MAX|NULL|NULL|
|Payment|CreationUser|sysname|NULL|NULL|NULL|
|Payment|CreationDate|datetime2|NULL|NULL|7|
|Payment|ModificationUser|nvarchar|MAX|NULL|NULL|
|Payment|ModificationUser|sysname|NULL|NULL|NULL|
|Payment|ModificationDate|datetime2|NULL|NULL|7|
|Payment|Deleted|bit|NULL|NULL|NULL|
|Payment|DeletionDate|datetime2|NULL|NULL|7|
|Payment|ProgressivoOrdine|int|NULL|NULL|NULL|
| ||||||
|Pagamento||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|Payment|Id|uniqueidentifier|NULL|NULL|NULL|
|Payment|UserId|nvarchar|MAX|NULL|NULL|
|Payment|UserId|sysname|NULL|NULL|NULL|
|Payment|AliquotaIvaId|uniqueidentifier|NULL|NULL|NULL|
|Payment|TotaleIva|decimal|NULL|18|2|
|Payment|TotaleImponibile|decimal|NULL|18|2|
|Payment|TotalePagamento|decimal|NULL|18|2|
|Payment|StatoPagamentoId|int|NULL|NULL|NULL|
|Payment|OrdineId|uniqueidentifier|NULL|NULL|NULL|
|Payment|TipoPagamentoId|int|NULL|NULL|NULL|
|Payment|TransazioneId|nvarchar|255|NULL|NULL|
|Payment|TransazioneId|sysname|NULL|NULL|NULL|
|Payment|DataTransazione|datetime2|NULL|NULL|7|
|Payment|ReturnMessage|nvarchar|MAX|NULL|NULL|
|Payment|ReturnMessage|sysname|NULL|NULL|NULL|
|Payment|Note|nvarchar|MAX|NULL|NULL|
|Payment|Note|sysname|NULL|NULL|NULL|
|Payment|PagamentoRicorrenteId|uniqueidentifier|NULL|NULL|NULL|
|Payment|EndTime|datetime2|NULL|NULL|7|
|Payment|StartTime|datetime2|NULL|NULL|7|
|Payment|CreationUser|nvarchar|MAX|NULL|NULL|
|Payment|CreationUser|sysname|NULL|NULL|NULL|
|Payment|CreationDate|datetime2|NULL|NULL|7|
|Payment|ModificationUser|nvarchar|MAX|NULL|NULL|
|Payment|ModificationUser|sysname|NULL|NULL|NULL|
|Payment|ModificationDate|datetime2|NULL|NULL|7|
|Payment|Deleted|bit|NULL|NULL|NULL|
|Payment|DeletionDate|datetime2|NULL|NULL|7|
| ||||||
|PagamentoHistory||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|Payment|Id|uniqueidentifier|NULL|NULL|NULL|
|Payment|UserId|nvarchar|MAX|NULL|NULL|
|Payment|UserId|sysname|NULL|NULL|NULL|
|Payment|AliquotaIvaId|uniqueidentifier|NULL|NULL|NULL|
|Payment|TotaleIva|decimal|NULL|18|2|
|Payment|TotaleImponibile|decimal|NULL|18|2|
|Payment|TotalePagamento|decimal|NULL|18|2|
|Payment|StatoPagamentoId|int|NULL|NULL|NULL|
|Payment|OrdineId|uniqueidentifier|NULL|NULL|NULL|
|Payment|TipoPagamentoId|int|NULL|NULL|NULL|
|Payment|TransazioneId|nvarchar|255|NULL|NULL|
|Payment|TransazioneId|sysname|NULL|NULL|NULL|
|Payment|DataTransazione|datetime2|NULL|NULL|7|
|Payment|ReturnMessage|nvarchar|MAX|NULL|NULL|
|Payment|ReturnMessage|sysname|NULL|NULL|NULL|
|Payment|Note|nvarchar|MAX|NULL|NULL|
|Payment|Note|sysname|NULL|NULL|NULL|
|Payment|PagamentoRicorrenteId|uniqueidentifier|NULL|NULL|NULL|
|Payment|EndTime|datetime2|NULL|NULL|7|
|Payment|StartTime|datetime2|NULL|NULL|7|
|Payment|CreationUser|nvarchar|MAX|NULL|NULL|
|Payment|CreationUser|sysname|NULL|NULL|NULL|
|Payment|CreationDate|datetime2|NULL|NULL|7|
|Payment|ModificationUser|nvarchar|MAX|NULL|NULL|
|Payment|ModificationUser|sysname|NULL|NULL|NULL|
|Payment|ModificationDate|datetime2|NULL|NULL|7|
|Payment|Deleted|bit|NULL|NULL|NULL|
|Payment|DeletionDate|datetime2|NULL|NULL|7|
| ||||||
|PagamentoRicorrente||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|Payment|Id|uniqueidentifier|NULL|NULL|NULL|
|Payment|PagamentoId|uniqueidentifier|NULL|NULL|NULL|
|Payment|DataProssimoPagamento|datetime2|NULL|NULL|7|
|Payment|Importo|decimal|NULL|18|2|
|Payment|TentativiFalliti|int|NULL|NULL|NULL|
|Payment|Eseguito|bit|NULL|NULL|NULL|
|Payment|Annullato|bit|NULL|NULL|NULL|
|Payment|FrequenzaPagamento|int|NULL|NULL|NULL|
|Payment|Note|nvarchar|MAX|NULL|NULL|
|Payment|Note|sysname|NULL|NULL|NULL|
|Payment|EndTime|datetime2|NULL|NULL|7|
|Payment|StartTime|datetime2|NULL|NULL|7|
|Payment|CreationUser|nvarchar|MAX|NULL|NULL|
|Payment|CreationUser|sysname|NULL|NULL|NULL|
|Payment|CreationDate|datetime2|NULL|NULL|7|
|Payment|ModificationUser|nvarchar|MAX|NULL|NULL|
|Payment|ModificationUser|sysname|NULL|NULL|NULL|
|Payment|ModificationDate|datetime2|NULL|NULL|7|
|Payment|Deleted|bit|NULL|NULL|NULL|
|Payment|DeletionDate|datetime2|NULL|NULL|7|
|Payment|UserId|nvarchar|MAX|NULL|NULL|
|Payment|UserId|sysname|NULL|NULL|NULL|
|Payment|UserPaymentId|uniqueidentifier|NULL|NULL|NULL|
|Payment|TipoPagamentoId|int|NULL|NULL|NULL|
| ||||||
|PagamentoRicorrenteHistory||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|Payment|Id|uniqueidentifier|NULL|NULL|NULL|
|Payment|PagamentoId|uniqueidentifier|NULL|NULL|NULL|
|Payment|DataProssimoPagamento|datetime2|NULL|NULL|7|
|Payment|Importo|decimal|NULL|18|2|
|Payment|TentativiFalliti|int|NULL|NULL|NULL|
|Payment|Eseguito|bit|NULL|NULL|NULL|
|Payment|Annullato|bit|NULL|NULL|NULL|
|Payment|FrequenzaPagamento|int|NULL|NULL|NULL|
|Payment|Note|nvarchar|MAX|NULL|NULL|
|Payment|Note|sysname|NULL|NULL|NULL|
|Payment|EndTime|datetime2|NULL|NULL|7|
|Payment|StartTime|datetime2|NULL|NULL|7|
|Payment|CreationUser|nvarchar|MAX|NULL|NULL|
|Payment|CreationUser|sysname|NULL|NULL|NULL|
|Payment|CreationDate|datetime2|NULL|NULL|7|
|Payment|ModificationUser|nvarchar|MAX|NULL|NULL|
|Payment|ModificationUser|sysname|NULL|NULL|NULL|
|Payment|ModificationDate|datetime2|NULL|NULL|7|
|Payment|Deleted|bit|NULL|NULL|NULL|
|Payment|DeletionDate|datetime2|NULL|NULL|7|
|Payment|UserId|nvarchar|MAX|NULL|NULL|
|Payment|UserId|sysname|NULL|NULL|NULL|
|Payment|UserPaymentId|uniqueidentifier|NULL|NULL|NULL|
|Payment|TipoPagamentoId|int|NULL|NULL|NULL|
| ||||||
|Parametro||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|Payment|Id|uniqueidentifier|NULL|NULL|NULL|
|Payment|Chiave|nvarchar|MAX|NULL|NULL|
|Payment|Chiave|sysname|NULL|NULL|NULL|
|Payment|Valore|nvarchar|MAX|NULL|NULL|
|Payment|Valore|sysname|NULL|NULL|NULL|
|Payment|TypeToConvert|nvarchar|MAX|NULL|NULL|
|Payment|TypeToConvert|sysname|NULL|NULL|NULL|
|Payment|EndTime|datetime2|NULL|NULL|7|
|Payment|StartTime|datetime2|NULL|NULL|7|
|Payment|CreationUser|nvarchar|MAX|NULL|NULL|
|Payment|CreationUser|sysname|NULL|NULL|NULL|
|Payment|CreationDate|datetime2|NULL|NULL|7|
|Payment|ModificationUser|nvarchar|MAX|NULL|NULL|
|Payment|ModificationUser|sysname|NULL|NULL|NULL|
|Payment|ModificationDate|datetime2|NULL|NULL|7|
|Payment|Deleted|bit|NULL|NULL|NULL|
|Payment|DeletionDate|datetime2|NULL|NULL|7|
| ||||||
|ParametroHistory||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|Payment|Id|uniqueidentifier|NULL|NULL|NULL|
|Payment|Chiave|nvarchar|MAX|NULL|NULL|
|Payment|Chiave|sysname|NULL|NULL|NULL|
|Payment|Valore|nvarchar|MAX|NULL|NULL|
|Payment|Valore|sysname|NULL|NULL|NULL|
|Payment|TypeToConvert|nvarchar|MAX|NULL|NULL|
|Payment|TypeToConvert|sysname|NULL|NULL|NULL|
|Payment|EndTime|datetime2|NULL|NULL|7|
|Payment|StartTime|datetime2|NULL|NULL|7|
|Payment|CreationUser|nvarchar|MAX|NULL|NULL|
|Payment|CreationUser|sysname|NULL|NULL|NULL|
|Payment|CreationDate|datetime2|NULL|NULL|7|
|Payment|ModificationUser|nvarchar|MAX|NULL|NULL|
|Payment|ModificationUser|sysname|NULL|NULL|NULL|
|Payment|ModificationDate|datetime2|NULL|NULL|7|
|Payment|Deleted|bit|NULL|NULL|NULL|
|Payment|DeletionDate|datetime2|NULL|NULL|7|
| ||||||
|PaymentFrequency||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|Payment|Id|int|NULL|NULL|NULL|
|Payment|Description|nvarchar|MAX|NULL|NULL|
|Payment|Description|sysname|NULL|NULL|NULL|
|Payment|Discount|int|NULL|NULL|NULL|
|Payment|EndTime|datetime2|NULL|NULL|7|
|Payment|StartTime|datetime2|NULL|NULL|7|
|Payment|CreationUser|nvarchar|MAX|NULL|NULL|
|Payment|CreationUser|sysname|NULL|NULL|NULL|
|Payment|CreationDate|datetime2|NULL|NULL|7|
|Payment|ModificationUser|nvarchar|MAX|NULL|NULL|
|Payment|ModificationUser|sysname|NULL|NULL|NULL|
|Payment|ModificationDate|datetime2|NULL|NULL|7|
|Payment|Deleted|bit|NULL|NULL|NULL|
|Payment|DeletionDate|datetime2|NULL|NULL|7|
| ||||||
|PaymentFrequencyHistory||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|Payment|Id|int|NULL|NULL|NULL|
|Payment|Description|nvarchar|MAX|NULL|NULL|
|Payment|Description|sysname|NULL|NULL|NULL|
|Payment|Discount|int|NULL|NULL|NULL|
|Payment|EndTime|datetime2|NULL|NULL|7|
|Payment|StartTime|datetime2|NULL|NULL|7|
|Payment|CreationUser|nvarchar|MAX|NULL|NULL|
|Payment|CreationUser|sysname|NULL|NULL|NULL|
|Payment|CreationDate|datetime2|NULL|NULL|7|
|Payment|ModificationUser|nvarchar|MAX|NULL|NULL|
|Payment|ModificationUser|sysname|NULL|NULL|NULL|
|Payment|ModificationDate|datetime2|NULL|NULL|7|
|Payment|Deleted|bit|NULL|NULL|NULL|
|Payment|DeletionDate|datetime2|NULL|NULL|7|
| ||||||
|TipoPagamento||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|Payment|Id|int|NULL|NULL|NULL|
|Payment|Descrizione|nvarchar|MAX|NULL|NULL|
|Payment|Descrizione|sysname|NULL|NULL|NULL|
|Payment|Abilitato|bit|NULL|NULL|NULL|
|Payment|ImageUrl|nvarchar|MAX|NULL|NULL|
|Payment|ImageUrl|sysname|NULL|NULL|NULL|
|Payment|IconClass|nvarchar|MAX|NULL|NULL|
|Payment|IconClass|sysname|NULL|NULL|NULL|
|Payment|CreationUser|nvarchar|MAX|NULL|NULL|
|Payment|CreationUser|sysname|NULL|NULL|NULL|
|Payment|CreationDate|datetime2|NULL|NULL|7|
|Payment|ModificationUser|nvarchar|MAX|NULL|NULL|
|Payment|ModificationUser|sysname|NULL|NULL|NULL|
|Payment|ModificationDate|datetime2|NULL|NULL|7|
|Payment|Deleted|bit|NULL|NULL|NULL|
|Payment|DeletionDate|datetime2|NULL|NULL|7|
| ||||||
|TipoStatoPagamento||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|Payment|Id|int|NULL|NULL|NULL|
|Payment|Descrizione|nvarchar|MAX|NULL|NULL|
|Payment|Descrizione|sysname|NULL|NULL|NULL|
|Payment|CreationUser|nvarchar|MAX|NULL|NULL|
|Payment|CreationUser|sysname|NULL|NULL|NULL|
|Payment|CreationDate|datetime2|NULL|NULL|7|
|Payment|ModificationUser|nvarchar|MAX|NULL|NULL|
|Payment|ModificationUser|sysname|NULL|NULL|NULL|
|Payment|ModificationDate|datetime2|NULL|NULL|7|
|Payment|Deleted|bit|NULL|NULL|NULL|
|Payment|DeletionDate|datetime2|NULL|NULL|7|
| ||||||
|UserPayment||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|Payment|Id|uniqueidentifier|NULL|NULL|NULL|
|Payment|UserId|nvarchar|MAX|NULL|NULL|
|Payment|UserId|sysname|NULL|NULL|NULL|
|Payment|StripeCustomerId|nvarchar|MAX|NULL|NULL|
|Payment|StripeCustomerId|sysname|NULL|NULL|NULL|
|Payment|TokenPaymentMethod|nvarchar|MAX|NULL|NULL|
|Payment|TokenPaymentMethod|sysname|NULL|NULL|NULL|
|Payment|EndTime|datetime2|NULL|NULL|7|
|Payment|StartTime|datetime2|NULL|NULL|7|
|Payment|CreationUser|nvarchar|MAX|NULL|NULL|
|Payment|CreationUser|sysname|NULL|NULL|NULL|
|Payment|CreationDate|datetime2|NULL|NULL|7|
|Payment|ModificationUser|nvarchar|MAX|NULL|NULL|
|Payment|ModificationUser|sysname|NULL|NULL|NULL|
|Payment|ModificationDate|datetime2|NULL|NULL|7|
|Payment|Deleted|bit|NULL|NULL|NULL|
|Payment|DeletionDate|datetime2|NULL|NULL|7|
|Payment|TipoPagamentoId|int|NULL|NULL|NULL|
| ||||||
|UserPaymentHistory||||||
|**OWNER**|**FIELDS**|**DATA TYPE**|**MAX LENGHT**|**PRECISION**|**SCALE** |
|Payment|Id|uniqueidentifier|NULL|NULL|NULL|
|Payment|UserId|nvarchar|MAX|NULL|NULL|
|Payment|UserId|sysname|NULL|NULL|NULL|
|Payment|StripeCustomerId|nvarchar|MAX|NULL|NULL|
|Payment|StripeCustomerId|sysname|NULL|NULL|NULL|
|Payment|TokenPaymentMethod|nvarchar|MAX|NULL|NULL|
|Payment|TokenPaymentMethod|sysname|NULL|NULL|NULL|
|Payment|EndTime|datetime2|NULL|NULL|7|
|Payment|StartTime|datetime2|NULL|NULL|7|
|Payment|CreationUser|nvarchar|MAX|NULL|NULL|
|Payment|CreationUser|sysname|NULL|NULL|NULL|
|Payment|CreationDate|datetime2|NULL|NULL|7|
|Payment|ModificationUser|nvarchar|MAX|NULL|NULL|
|Payment|ModificationUser|sysname|NULL|NULL|NULL|
|Payment|ModificationDate|datetime2|NULL|NULL|7|
|Payment|Deleted|bit|NULL|NULL|NULL|
|Payment|DeletionDate|datetime2|NULL|NULL|7|
|Payment|TipoPagamentoId|int|NULL|NULL|NULL|

#
||||
| :- | :-: | -: |

