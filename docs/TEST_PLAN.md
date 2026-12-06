# Book Store System Test Plan

## 1. Introduction

This document describes the testing approach for the C# .NET 8 Windows Forms Book Store System. The application uses SQLite to manage books, customers, sales, sale items, inventory, and reports.

The test plan covers functional, validation, database, integration, usability, and basic negative testing.

## 2. Scope

### Included

- Application startup
- SQLite database initialization
- Book and inventory CRUD
- Book search
- Customer CRUD
- Sales and cart operations
- Stock reduction
- Receipt generation
- Sales report
- Low-stock report
- Input validation

### Excluded

- Production load testing
- Security penetration testing
- External payment processing
- User authentication
- Multi-user concurrent database testing

## 3. Test Objectives

- Verify that all main application features work correctly.
- Confirm that invalid input is rejected.
- Verify that sales update inventory accurately.
- Confirm that database records are stored and retrieved correctly.
- Verify that reports contain the expected records.
- Confirm that the application starts and functions on Windows.

## 4. Test Strategy

Testing will use black-box manual testing with SQLite database verification.

| Test Type | Purpose |
|---|---|
| Functional testing | Verify user actions and output |
| Input validation testing | Verify required and numeric fields |
| Database testing | Confirm inserts, updates, deletes, and joins |
| Integration testing | Verify form, service, repository, and database interaction |
| Negative testing | Verify unsupported or invalid actions are handled |
| Usability testing | Verify clear labels and navigation |

Detailed test cases are documented in [TEST_CASES.md](TEST_CASES.md).

## 5. Test Environment

### Hardware

- Windows desktop computer

### Software

- Windows 10 or later
- .NET 8 SDK or Desktop Runtime
- Microsoft.Data.Sqlite 8.0.11
- SQLite database file

### Database Location

```text
BookStoreApp/bin/Debug/net8.0-windows/Data/BookStore.db
```

### Application Build

```powershell
cd BookStoreApp
dotnet restore
dotnet build
dotnet run
```

### Test Data

- Sample customer: Walk-in Customer
- Sample books: Clean Code, The Pragmatic Programmer, Introduction to Algorithms
- Low-stock book: Introduction to Algorithms

## 6. Test Cases

| ID | Feature | Priority | Status |
|---|---|---|---|
| TC-001 | Launch application | High | Pending |
| TC-002 | Initialize SQLite database | High | Pending |
| TC-003 | Add book | High | Pending |
| TC-004 | Reject empty book title | High | Pending |
| TC-005 | Reject negative stock | High | Pending |
| TC-006 | Search for a book | Medium | Pending |
| TC-007 | Edit book | High | Pending |
| TC-008 | Delete book | High | Pending |
| TC-009 | Add customer | High | Pending |
| TC-010 | Reject empty customer name | High | Pending |
| TC-011 | Complete sale | High | Pending |
| TC-012 | Reject sale without cart items | High | Pending |
| TC-013 | Reject sale without customer | High | Pending |
| TC-014 | Reject quantity above stock | High | Pending |
| TC-015 | Reduce stock after sale | High | Pending |
| TC-016 | View sales report | Medium | Pending |
| TC-017 | View low-stock report | Medium | Pending |

The detailed execution steps and expected results are in [TEST_CASES.md](TEST_CASES.md).

## 7. Entry and Exit Criteria

### Entry Criteria

- .NET 8 SDK or Runtime is installed.
- Project dependencies restore successfully.
- The application builds without compiler errors.
- SQLite can create a local database file.
- Test data is available.

### Exit Criteria

- All high-priority test cases pass.
- No unresolved critical or high-severity defects remain.
- Stock and transaction calculations are correct.
- Database CRUD operations succeed.
- Documentation is complete and matches the application.

## 8. Roles and Responsibilities

| Role | Responsibility |
|---|---|
| Developer | Implement features and fix defects |
| Tester | Execute test cases and report defects |
| Database reviewer | Verify schema and data integrity |
| Project reviewer | Confirm requirements and release readiness |
| Project owner | Approve final testing status |

## 9. Schedule

| Phase | Planned Activity |
|---|---|
| Preparation | Review requirements and prepare environment |
| Test case review | Verify coverage and expected results |
| Execution | Run functional and negative tests |
| Database verification | Verify CRUD and stock updates |
| Defect retesting | Re-run failed and affected test cases |
| Final approval | Complete test summary and release report |

## 10. Risks and Mitigation

| Risk | Impact | Mitigation |
|---|---|---|
| .NET runtime missing | Application cannot start | Verify .NET 8 installation before testing |
| Database file locked | CRUD operations may fail | Ensure only one application instance is running |
| Incorrect stock data | Sales may use wrong quantities | Reset test database or use controlled test data |
| Delete operation affects records | Testing data may be lost | Back up `BookStore.db` before testing |
| Windows access restrictions | Database cannot be created | Run from a writable project folder |
| Corrupt SQLite file | Application may stop storing data | Replace with a fresh database file and rerun initialization |

## 11. Defect Management

### Defect Severity

- **Critical:** Application crashes or database becomes unusable.
- **High:** Core feature cannot complete, such as sales or stock updates.
- **Medium:** Feature works but produces incorrect or unclear output.
- **Low:** Minor display or wording issue.

### Defect Information

Each defect should include:

- Defect ID
- Summary
- Steps to reproduce
- Expected result
- Actual result
- Severity
- Priority
- Test case ID
- Screenshots or log information
- Assigned developer
- Status

## 12. Deliverables

- Tested C# application
- SQLite database initialization
- User guide
- Technical documentation
- Test cases
- Test plan
- Defect log, if defects are found
- Final test summary

## 13. Approval

| Name | Role | Approval |
|---|---|---|
| | Project reviewer | |
| | Developer | |
| | Tester | |
