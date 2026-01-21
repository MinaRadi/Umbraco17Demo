# Umbraco 17 News API Project

## Overview
This solution contains two projects with different approaches:
1. **day1** - Main Umbraco CMS application with embedded API
2. **NewsApi** - Separate ASP.NET Core Web API project (proxy approach)

## ✅ **Current Working Solution**

### Main Umbraco API (Recommended for immediate use)
- **Location**: `day1/Controllers/NewsApiController.cs`
- **Endpoint**: `POST https://localhost:5001/api/newsapi`
- **Status**: ✅ Fully functional with bilingual content support

### JSON Request Format:
```json
POST /api/newsapi
{
  "titleEn": "Breaking News",
  "descriptionEn": "Important news story",
  "titleAr": "خبر عاجل",
  "descriptionAr": "قصة إخبارية مهمة",
  "parentId": -1
}
```

## 🔄 **Separate API Project (Proxy Approach)**

The NewsApi project now uses an HTTP proxy approach to communicate with the main Umbraco API, avoiding complex Umbraco initialization.

### Architecture:
```
Client → NewsApi (Proxy) → Main Umbraco API → Umbraco Database
```

### Features:
- ✅ **Clean separation** of API concerns
- ✅ **No Umbraco initialization complexity**
- ✅ **Standard ASP.NET Core Web API**
- ✅ **Swagger documentation** at `/swagger`
- ✅ **Proxy testing endpoint** at `GET /api/newsapi/proxy-test`

### Running Both Projects:

1. **Start Main Umbraco CMS**:
   ```bash
   cd day1
   dotnet run
   # Runs on https://localhost:5001
   ```

2. **Start News API Proxy**:
   ```bash
   cd NewsApi
   dotnet run
   # Runs on https://localhost:7177 (or configured port)
   ```

3. **Test the proxy**:
   ```bash
   GET https://localhost:7177/api/newsapi/proxy-test
   ```

4. **Create news via proxy**:
   ```bash
   POST https://localhost:7177/api/newsapi
   # Same JSON as main API
   ```

### Configuration:
- Update `NewsApi/Program.cs` HttpClient base address to match your main Umbraco URL
- Default: `https://localhost:5001/` (adjust as needed)

## 📁 **Project Structure**

```
Umbraco17/
├── day1/                    # Main Umbraco CMS + API
│   ├── Controllers/NewsApiController.cs
│   └── Models/NewsDto.cs
└── NewsApi/                 # Separate API Proxy
    ├── Controllers/NewsApiController.cs  # Proxy controller
    ├── Models/NewsDto.cs                 # Same data model
    ├── Program.cs                        # Standard ASP.NET Core
    └── appsettings.json
```

## 🎯 **Benefits of Proxy Approach**

1. **Simple Deployment**: No complex Umbraco initialization
2. **Clean Architecture**: API separated from CMS
3. **Easy Scaling**: API can be deployed independently
4. **Standard Tools**: Uses standard ASP.NET Core patterns
5. **No Conflicts**: Avoids multiple Umbraco instances

## 🚀 **Quick Start**

1. **Use the main API** (easiest):
   ```bash
   cd day1 && dotnet run
   # API available at https://localhost:5001/api/newsapi
   ```

2. **Or use the proxy API** (for separate deployment):
   ```bash
   # Terminal 1: Main CMS
   cd day1 && dotnet run

   # Terminal 2: API Proxy
   cd NewsApi && dotnet run
   # API available at https://localhost:7177/api/newsapi
   ```

Both approaches provide the same bilingual news creation functionality with automatic parent detection for "newslist" containers.