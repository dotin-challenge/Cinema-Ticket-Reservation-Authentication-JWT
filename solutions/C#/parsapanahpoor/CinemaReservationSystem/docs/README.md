# Documentation Index

Welcome to the Cinema Reservation System documentation. This guide will help you navigate through all available documentation.

**[نسخه فارسی (Persian Version)](README-FA.md)** | **English Version (Current)**

---

## Getting Started

**New to the project?** Start here:
- 📘 [Complete Guide](COMPLETE_GUIDE.md) - Comprehensive documentation covering everything

## Documentation Files

### Core Documentation
- **[Complete Guide](COMPLETE_GUIDE.md)** - Full system documentation
  - Quick start instructions
  - Architecture overview
  - API reference
  - Security implementation
  - Testing strategy
  - Deployment guide
  - Troubleshooting

### Architecture & Design
- **[Architecture](ARCHITECTURE.md)** - Detailed system design
  - Clean Architecture layers
  - Data flow diagrams
  - Authentication flow
  - Authorization flow
  - Technology stack

- **[Project Structure](PROJECT_STRUCTURE.md)** - Code organization
  - Folder structure
  - Project dependencies
  - File organization

### Security
- **[Security](SECURITY.md)** - Comprehensive security guide
  - JWT token security
  - Password hashing (BCrypt)
  - Rate limiting
  - Audit logging
  - Security checklist

### API Documentation
- **[API Usage Examples](API_USAGE_EXAMPLES.md)** - Practical examples
  - curl commands
  - PowerShell scripts
  - Complete workflows
  - Test scenarios

- **[Postman Collection](CinemaReservationSystem.postman_collection_v2.json)** - Interactive testing
  - Import into Postman
  - Pre-configured requests
  - Automated tests

### Performance
- **[Performance](PERFORMANCE.md)** - Benchmarks and optimization
  - Load testing results
  - Response time metrics
  - Optimization strategies
  - Scalability considerations

### Development
- **[Contributing](CONTRIBUTING.md)** - Contribution guidelines
  - Code style
  - Pull request process
  - Testing requirements

- **[Changelog](CHANGELOG.md)** - Version history
  - Feature additions
  - Bug fixes
  - Breaking changes

## Quick Reference

### Test Users
| Username | Password | Role |
|----------|----------|------|
| admin | Admin@123! | Admin |
| alice | P@ssw0rd! | User |
| user | User@123! | User |

### API Endpoints
- Authentication: `/api/auth/*`
- Screenings: `/api/screenings/*`
- Tickets: `/api/tickets/*`

### Key URLs
- API: https://localhost:7001
- Swagger: https://localhost:7001/swagger
- Health: https://localhost:7001/health

## Need Help?

1. Check the [Complete Guide](COMPLETE_GUIDE.md) first
2. Review [API Examples](API_USAGE_EXAMPLES.md) for code samples
3. Consult [Troubleshooting](COMPLETE_GUIDE.md#troubleshooting) section
4. Review test files for usage examples

## Documentation Structure

```
docs/
├── README.md                           (This file)
├── COMPLETE_GUIDE.md                   (Main documentation)
├── ARCHITECTURE.md                     (System design)
├── SECURITY.md                         (Security details)
├── API_USAGE_EXAMPLES.md               (API examples)
├── PERFORMANCE.md                      (Benchmarks)
├── PROJECT_STRUCTURE.md                (Code organization)
├── CONTRIBUTING.md                     (Contribution guide)
├── CHANGELOG.md                        (Version history)
└── CinemaReservationSystem.postman_collection_v2.json
```

---

**Note:** All documentation is maintained in English and follows industry-standard technical writing practices.

