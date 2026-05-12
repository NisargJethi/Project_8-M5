# SafeVault Project - Security Submission

## Vulnerabilities Identified & Fixed
1. **SQL Injection:** Fixed by implementing Parameterized Queries in `DatabaseHelper.cs`.
2. **XSS (Cross-Site Scripting):** Fixed by using HTML Encoding in `SecurityUtils.cs`.
3. **Broken Access Control:** Implemented RBAC to ensure only Admins can access sensitive methods.

## Copilot Assistance
Copilot helped generate the boilerplate for the RBAC logic and suggested the specific `HttpUtility` methods for sanitization.