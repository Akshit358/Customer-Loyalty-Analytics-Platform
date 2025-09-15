# 🎯 Customer Loyalty Analytics Platform

A modern, full-stack customer loyalty program management system built with .NET 8 Web API and React 18 with TypeScript.

## ✨ Features

### 🚀 Backend (.NET 8 Web API)
- **Member Management**: Complete CRUD operations for loyalty program members
- **Transaction Processing**: Handle purchases, refunds, and point calculations
- **Points System**: Track earned, redeemed, and expired points with automatic tier upgrades
- **JWT Authentication**: Secure API endpoints with token-based authentication
- **Entity Framework Core**: SQLite database with migrations and seed data
- **AutoMapper**: Clean object-to-object mapping
- **Serilog**: Structured logging with file and console outputs
- **Swagger/OpenAPI**: Complete API documentation

### 🎨 Frontend (React 18 + TypeScript)
- **Modern UI**: Beautiful, responsive design with Tailwind CSS
- **Statistical Dashboard**: Real-time analytics with Chart.js integration
- **Authentication**: JWT token-based login system
- **State Management**: React Query for efficient data fetching and caching
- **Type Safety**: Full TypeScript support throughout
- **Mobile Responsive**: Works perfectly on all device sizes

## 🛠️ Tech Stack

### Backend
- .NET 8 Web API
- Entity Framework Core 9.0
- SQLite Database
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
- Chart.js
- Axios

## 🚀 Quick Start

### Prerequisites
- .NET 8 SDK
- Node.js 18+
- Git

### Backend Setup
```bash
cd LoyaltyPlatform.API
dotnet restore
dotnet run
```
API will be available at `https://localhost:5000`

### Frontend Setup
```bash
cd loyalty-platform-ui
npm install
npm start
```
App will be available at `http://localhost:3000`

### Test Credentials
- **Email**: admin@example.com
- **Password**: password

## 📊 Key Features

### 🎯 Member Management
- Register new members with automatic Bronze tier assignment
- Search and filter members by name, email, or phone
- View detailed member profiles with points breakdown
- Automatic tier upgrades based on spending

### 💳 Transaction Processing
- Process purchases with automatic point calculations
- Handle refunds with point reversal
- Transaction history with detailed tracking
- Support for different transaction types

### �� Points System
- Earn points based on spending (1 point per $1)
- Tier-based multipliers (Bronze: 1x, Silver: 1.2x, Gold: 1.5x)
- Point redemption system
- Automatic point expiration after 2 years
- Complete points history tracking

### 📈 Analytics Dashboard
- Real-time member statistics
- Revenue tracking and trends
- Tier distribution analysis
- Points liability monitoring
- Transaction analytics

## 🏗️ Architecture

### Clean Architecture
- **Controllers**: Handle HTTP requests and responses
- **Services**: Implement business logic
- **Data**: Entity Framework DbContext and entities
- **Models**: DTOs and request/response models
- **AutoMapper**: Object mapping configuration

### Frontend Architecture
- **Components**: Reusable UI components
- **Pages**: Route-level components
- **Services**: API communication layer
- **Contexts**: Global state management
- **Hooks**: Custom React hooks

## 📁 Project Structure

```
Customer-Loyalty-Analytics-Platform/
├── LoyaltyPlatform.API/           # .NET 8 Web API
│   ├── Controllers/               # API Controllers
│   ├── Services/                  # Business Logic Services
│   ├── Models/                    # DTOs and Entities
│   ├── Data/                      # Entity Framework Context
│   └── Program.cs                 # Application Entry Point
├── loyalty-platform-ui/           # React 18 Frontend
│   ├── src/
│   │   ├── components/            # Reusable Components
│   │   ├── pages/                 # Page Components
│   │   ├── services/              # API Services
│   │   ├── types/                 # TypeScript Types
│   │   └── contexts/              # React Contexts
│   └── public/                    # Static Assets
└── README.md                      # This File
```

## 🔧 API Endpoints

### Members
- `GET /api/members` - List all members
- `POST /api/members` - Register new member
- `GET /api/members/{id}` - Get member profile
- `PUT /api/members/{id}` - Update member
- `GET /api/members/search` - Search members

### Transactions
- `POST /api/transactions` - Process transaction
- `GET /api/transactions/member/{id}` - Get member transactions
- `POST /api/transactions/{id}/refund` - Process refund

### Points
- `GET /api/points/member/{id}/breakdown` - Get points breakdown
- `POST /api/points/redeem` - Redeem points
- `GET /api/points/member/{id}/redemptions` - Get redemption history

## 🎨 UI Features

### Modern Design
- **Vibrant Color Scheme**: Professional blue, purple, and accent colors
- **Responsive Layout**: Works on desktop, tablet, and mobile
- **Smooth Animations**: Fade-in and slide-up effects
- **Interactive Charts**: Real-time data visualization
- **Clean Typography**: Modern, readable fonts

### Statistical Dashboard
- **Key Metrics Cards**: Total members, revenue, points issued
- **Interactive Charts**: Revenue trends, tier distribution
- **Real-time Updates**: Live data refresh
- **Export Capabilities**: Download reports and data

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

## 🚀 Deployment

### Backend Deployment
- Configure connection string for production database
- Set up JWT secret key
- Deploy to Azure App Service or AWS

### Frontend Deployment
- Build production bundle: `npm run build`
- Deploy to Netlify, Vercel, or Azure Static Web Apps

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests
5. Submit a pull request

## 📄 License

This project is licensed under the MIT License.

## 👨‍💻 Developer

Built as a demonstration project showcasing modern full-stack development skills with .NET 8 and React 18.

---

**Note**: This is a demonstration project. In production, ensure proper security measures, error handling, and performance optimizations are implemented.
