# Secure Cloud-Native Banking Application

[![.NET](https://img.shields.io/badge/.NET-8.0-blue)](https://dotnet.microsoft.com/)
[![Azure](https://img.shields.io/badge/Azure-Cloud-0078D4)](https://azure.microsoft.com/)

A full-stack .NET Core 8 banking application with Azure PaaS services, OAuth 2.0 authentication, and RBAC.

## 🏗️ Architecture

- **Backend:** ASP.NET Core 8 Web API
- **Authentication:** Azure AD B2C with OAuth 2.0/OpenID Connect
- **Database:** Azure SQL Database with Always Encrypted
- **Cloud Services:** Azure App Service, Azure Key Vault, Application Insights

## 🔐 Security Features

- Azure AD B2C authentication with MFA support
- Role-based access control (Customer, Teller, Manager, Admin)
- Always Encrypted for sensitive database columns
- Azure Key Vault integration for secrets management
- Comprehensive audit logging for compliance
- TLS 1.3 for all communications

## 📋 Prerequisites

- .NET 8 SDK
- Azure subscription
- Visual Studio 2022 or VS Code
- Azure CLI

## 🚀 Quick Start

### 1. Clone Repository

```bash
git clone https://github.com/YOUR_USERNAME/SecureBankingApp.git
cd SecureBankingApp
