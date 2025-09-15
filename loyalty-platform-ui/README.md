# Customer Loyalty Analytics Platform

A comprehensive customer loyalty program management system built with .NET 8 Web API and React 18 with TypeScript.

## 🚀 Features

### Backend (.NET 8 Web API)
- **Member Management**: Register, update, and manage loyalty program members
- **Transaction Processing**: Handle purchases, refunds, and point calculations
- **Points System**: Track earned, redeemed, and expired points
- **Tier Management**: Automatic tier upgrades based on spending
- **Analytics**: RFM analysis and customer segmentation
- **JWT Authentication**: Secure API endpoints
- **Entity Framework Core**: SQL Server database with migrations
- **AutoMapper**: Object-to-object mapping
- **Serilog**: Structured logging
- **Swagger/OpenAPI**: API documentation

### Frontend (React 18 + TypeScript)
- **Modern UI**: Built with Tailwind CSS
- **Responsive Design**: Mobile-first approach
- **State Management**: React Query for server state
- **Authentication**: JWT token-based auth
- **Routing**: React Router for navigation
- **Type Safety**: Full TypeScript support
- **Charts**: Chart.js integration for analytics

## 🛠️ Tech Stack

### Backend
- .NET 8 Web API
- Entity Framework Core 9.0
- SQL Server
- AutoMapper 12.0
- Serilog 8.0
- JWT Bearer Authentication
- Swagger/OpenAPI

### Frontend
- React 18
- TypeScript
- Tailwind CSS
- React Query (TanStack Query)
- React Router
- Axios
- Chart.js

## 📋 Prerequisites

- .NET 8 SDK
- Node.js 18+
- SQL Server (LocalDB or full instance)
- Visual Studio Code or Visual Studio

## 🚀 Getting Started

### Backend Setup

1. Navigate to the API directory:
   ```bash
   cd LoyaltyPlatform.API
   ```

2. Update the connection string in `appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=LoyaltyPlatformDb;Trusted_Connection=true;MultipleActiveResultSets=true"
     }
   }
   ```

3. Restore packages and run:
   ```bash
   dotnet restore
   dotnet run
   ```

4. The API will be available at `https://localhost:5000`
5. Swagger documentation at `https://localhost:5000`

### Frontend Setup

1. Navigate to the UI directory:
   ```bash
   cd loyalty-platform-ui
   ```

2. Install dependencies:
   ```bash
   npm install
   ```

3. Start the development server:
   ```bash
   npm start
   ```

4. The app will be available at `http://localhost:3000`

## 🔐 Authentication

### Test Credentials
- **Email**: admin@example.com
- **Password**: password

## 📊 Database Schema

### Core Entities
- **Members**: Customer information and tier status
- **Transactions**: Purchase history and point calculations
- **PointsHistory**: Detailed point tracking
- **Tiers**: Loyalty program tiers (Bronze, Silver, Gold)
- **Redemptions**: Point redemption records

### Key Features
- Automatic tier upgrades based on total points
- Point expiration after 2 years
- Transaction atomicity with database transactions
- Comprehensive audit trails

## 🎯 API Endpoints

### Members
- `GET /api/members` - List all members
- `POST /api/members` - Register new member
- `GET /api/members/{id}` - Get member profile
- `PUT /api/members/{id}` - Update member
- `GET /api/members/search` - Search members

### Transactions
- `POST /api/transactions` - Process transaction
- `GET /api/transactions/member/{id}` - Member transactions
- `POST /api/transactions/{id}/refund` - Process refund

### Points
- `GET /api/points/member/{id}/breakdown` - Points breakdown
- `POST /api/points/redeem` - Redeem points
- `GET /api/points/member/{id}/redemptions` - Redemption history

## 🏗️ Architecture

### Clean Architecture Principles
- **Controllers**: Handle HTTP requests/responses
- **Services**: Business logic implementation
- **Data**: Entity Framework DbContext
- **Models**: DTOs and entities
- **AutoMapper**: Object mapping

### Frontend Architecture
- **Components**: Reusable UI components
- **Pages**: Route-level components
- **Services**: API communication
- **Contexts**: Global state management
- **Hooks**: Custom React hooks

## 🧪 Testing

### Backend Testing
```bash
cd LoyaltyPlatform.API
dotnet test
```

### Frontend Testing
```bash
cd loyalty-platform-ui
npm test
```

## 📈 Future Enhancements

- [ ] Real-time notifications
- [ ] Advanced analytics dashboard
- [ ] Email/SMS integration
- [ ] Mobile app
- [ ] Machine learning for churn prediction
- [ ] Multi-tenant support
- [ ] Advanced reporting
- [ ] Integration with POS systems

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests
5. Submit a pull request

## 📄 License

This project is licensed under the MIT License.

## 👥 Team

Built as a demonstration project showcasing full-stack development skills with modern technologies.

---

**Note**: This is a demonstration project. In production, ensure proper security measures, error handling, and performance optimizations are implemented.
