# **WB3C**

# ![](Aspose.Words.24d9bb4a-5b99-42fa-b578-498afa755ce3.001.png)

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

### **1. Introduction**
This document provides a detailed description of the functional requirements of the WB3C web platform — an innovative system designed to manage certified digital credentials distributed across blockchains in a simple, secure, and transparent manner.

The primary goal of the platform is to allow users to verify, duplicate, and view credentials — such as certifications, attestations, or digital diplomas — initially registered on the Algorand blockchain, while enabling their replication on one or more alternative blockchains, including Ethereum, Polygon, Solana, and other compatible networks.

A distinguishing feature of the dashboard is its accessibility: it is designed to be intuitive and user-friendly, even for non-technical users. No registration is required, allowing a wide audience to access the service quickly and easily.

-----
### **2. Project Purpose**
The WB3C platform was developed to meet an increasingly common need: ensuring the traceability, transparency, and interoperability of digital credentials across different blockchain infrastructures.

Specifically, the system will allow:

- Verification of credentials issued on Algorand, considered the origin blockchain of the system;
- Selection of one or more target blockchains by users with the Supervisor role for credential replication;
- Management of the duplication process, ensuring security and transparency throughout all stages;
- Integration with a payment system to cover transaction fees for replication on target blockchains, while keeping the visualization of credentials on Algorand free of charge.
-----
### **3. Functional Requirements**
#### ***3.1. Web Dashboard Features***
The Web Dashboard is the central hub for interacting with WB3C. It allows for the complete lifecycle management of credentials: from input and verification, through selection of the target blockchain, to the final viewing of the replicated certificate.

The operational flow consists of the following steps:

1. **Credential Input**

   The Supervisor user is provided with a text field to enter the credential to be replicated. This credential is usually provided by the end user, referred to as the Holder. After entering the data, the Supervisor proceeds by clicking the “Next” button.

   ![](Aspose.Words.24d9bb4a-5b99-42fa-b578-498afa755ce3.002.png) 

#

 





1. **Credential Verification**

   The platform will automatically verify the credential by connecting to the origin blockchain (Algorand), retrieving the associated public data, and displaying it to the Supervisor for confirmation.





   ![](Aspose.Words.24d9bb4a-5b99-42fa-b578-498afa755ce3.003.png)








1. **Target Blockchain Selection**

   Once the credential is validated, the Supervisor can choose one or more target blockchains (Ethereum, Polygon, Solana, etc.) from a predefined list for replication.

   ![](Aspose.Words.24d9bb4a-5b99-42fa-b578-498afa755ce3.004.png)










1. **Transaction Fee Payment**

   ![](Aspose.Words.24d9bb4a-5b99-42fa-b578-498afa755ce3.005.png)

   Based on the selected blockchains, a fee will be calculated to cover transaction costs. Payment is processed through the Stripe  or Paypal or another payement platforms gateway, ensuring speed and security. Credential visualization on Algorand remains free. During this step, the user will receive a confirmation email including a payment receipt and order number. If replication of the NFT on the target blockchain fails, the system will automatically issue a refund of the transaction fee.









   ![](Aspose.Words.24d9bb4a-5b99-42fa-b578-498afa755ce3.006.png)









   ![](Aspose.Words.24d9bb4a-5b99-42fa-b578-498afa755ce3.007.png)







1. **Duplication and User Notification**

   Upon successful payment, the credential will be replicated on the selected target blockchains. After the process is completed, the Supervisor will receive an email notification with a direct link to view the replicated credential, identified by a unique transaction ID. Two separate emails will be sent: one confirming that the replication process has started, and a second once the transaction is successfully completed.

   ![](Aspose.Words.24d9bb4a-5b99-42fa-b578-498afa755ce3.008.png)






1. **Credential Visualization on Target Chain**

   ![](Aspose.Words.24d9bb4a-5b99-42fa-b578-498afa755ce3.009.png)

   By clicking the link provided in the previous step, the user will be redirected to the selected blockchain’s Distributed Ledger Technology (DLT), where they can view the transaction status and replicated data. The blockchains currently supported for this project are Ethereum and Polygon, allowing users to view operations on their respective explorers: Etherscan (<https://sepolia.etherscan.io/tx/>)and PolygonScan(<https://amoy.polygonscan.com/tx/>).









   ![](Aspose.Words.24d9bb4a-5b99-42fa-b578-498afa755ce3.010.png)







-----
#### **3.2. Integration Services – Oracle and Bridge**
To ensure proper interoperability across different blockchains, Trust Chain relies on an infrastructure composed of two key components:

- **Oracle**: A module responsible for accessing and reading credential data from the origin blockchain (Algorand), using credentials stored in **an AWS Secret Manager**.
- **Bridge**: A software module that processes the data retrieved by the Oracle to generate an NFT (Non-Fungible Token) representing the credential on one or more target blockchains.

The NFT’s content — namely the credential metadata — will be stored on a decentralized file storage system.

-----
#### **3.3. Decentralized Storage – IPFS**
The metadata associated with the NFTs — which contain the descriptive information of the digital credentials — will be stored in JSON format on a decentralized platform such as IPFS (InterPlanetary File System), using services like Pinata or NFT.Storage.

This approach guarantees:

- Indivisibility of the content (a credential is a single unique unit),
- Immutability of the data over time,
- Transparency and public accessibility for future consultation of certified credentials.
-----
#### **3.4. Smart Contracts on Target Blockchains**
Each target blockchain used for credential replication will be associated with a dedicated smart contract. This smart contract acts as an extension of the Trust Chain system on the selected blockchain and will be responsible for:

- Creating and managing the NFT for each replicated credential;
- Certifying and registering the duplication process;
- Interacting with the bridge to associate the NFT with its metadata stored on IPFS.
-----
### **4. System Architecture and Application Flow**
The architecture of the Trust Chain platform is modular and scalable, designed to easily support new blockchains and new types of credentials. The application flow is composed of the following steps:

1. **Credential Input and Verification**\
   The Supervisor enters the credential; the Oracle verifies it and the data is displayed on the dashboard.
1. **Target Blockchain Selection**\
   The user selects one or more destination chains for replication.
1. **Fee Payment and Credential Duplication**\
   The platform processes the payment via Stripe or Paypal or another payement platforms, after which the bridge generates the NFT and links it to the metadata.
1. **Replicated Credential Visualization**\
   The system sends a notification to the Supervisor with a link to access and view the NFT directly on the chosen blockchain.
-----
### **5. Transaction Fees**
The use of the platform involves the application of a transaction fee for each operation that replicates a credential on a blockchain other than Algorand. The cost may vary depending on the selected blockchain. For instance, fees on Ethereum may be higher due to its gas fee structure.

-----


### **6. Installation instructions**
- Clone the repository from Git
- Open the WB3C.sln file located at src/WB3C/
- Create a KeyVault on AWS containing the following keys: username, password, encryptionpassword
```
aws secretsmanager create-secret \
  --name MyApp/Credentials \
  --description "Credenziali per la mia applicazione" \
  --secret-string '{"username":"myUser","password":"myPass123","encryptionpassword":"encPass!@#"}'
```
N.b. : The password must be in the following format: 32 characters, including lowercase letters, uppercase letters, numbers, and symbols.
  
- Create a Microsoft SQL Server database named WB3CDB

```
-- Create a new database with English (US) collation
CREATE DATABASE WB3CDB
COLLATE Latin1_General_CI_AS;  -- Case Insensitive, Accent Sensitive

-- Optionally, set additional options if needed
ALTER DATABASE MyEnglishDb
SET RECOVERY SIMPLE;

ALTER DATABASE MyEnglishDb
SET ANSI_NULLS ON;

ALTER DATABASE MyEnglishDb
SET ANSI_PADDING ON;

ALTER DATABASE MyEnglishDb
SET ANSI_WARNINGS ON;
```



- When the project is launched for the first time, the migrations will run automatically, creating the base structure of the database and populating the system tables. Otherwise you can find the script [here](https://github.com/NGI-TRUSTCHAIN/WEB3C/blob/main/WB3CDB_Script.sql)

- Configuration in appsettings for client project
```
  "APIBaseUrl": "https://localhost:7063" = server url
```

- Configuration in appsettings for server project.

You can find a complete example [here](https://github.com/NGI-TRUSTCHAIN/WEB3C/blob/main/appsettings.example.json)

N.B.
Comments are not supported in standard JSON files, this file is provided only as an example with the information needed to implement the file in your project with the correct information

AWSSecret parameters should be used for production only


- System tables update:

- Chains table

Insert the destination chains, making sure to fill in all required fields

N.B. 
You can find an example here with extensive comments [here](https://github.com/NGI-TRUSTCHAIN/WEB3C/blob/main/ExampleInsertIntoChains.sql)

- Payment.Parametri table 
Set/add the following parameters
```
CancelURL       → URL used by Stripe to redirect the user in case of failed payment (/payment/cancel)
delaySeconds    → Wait time between each request for payment status
PaymentAttempts → Number of attempts to request payment status from Stripe
LogLevel        → Logging depth for payments
maxAttempts     → Maximum number of attempts to query Stripe for payment status
SuccessURL      → URL used by Stripe to redirect the user in case of successful payment (/payment/redirect)
```

- TipoPagamento table
Enable Stripe payments by setting the Abilitato flag to true

- AliquotaIva table
Change the VAT rate applied in your country. The Italian rate is inserted by default

###


### **7. Conclusion**
Trust Chain presents itself as a reliable, scalable, and cutting-edge platform for the multi-chain management and distribution of digital credentials. By integrating modern technologies such as IPFS, smart contracts, and decentralized bridges, the system ensures transparent, secure, and immutable handling of certified data.

The platform’s design prioritizes usability, simplifying the tasks of Supervisors and delivering a smooth user experience, without compromising on the robustness and reliability of the technical infrastructure.

Finally, the modular architecture allows for future expansion to additional blockchains, making Trust Chain a flexible solution ready for the evolution of the Web3 ecosystem.
###
