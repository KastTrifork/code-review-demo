# Code Review Guidelines for Copilot

When reviewing code changes, focus on the following areas:

## Security
- SQL injection vulnerabilities
- XSS vulnerabilities  
- Authentication/authorization issues
- Sensitive data exposure
- Insecure deserialization

## Performance
- N+1 queries
- Unnecessary database calls
- Memory leaks
- Inefficient algorithms
- Unoptimized loops

## Code Quality
- Proper error handling
- Input validation
- Null reference safety
- Proper async/await patterns
- Naming conventions
- DRY principle violations

## Best Practices for ASP.NET
- Entity Framework usage patterns
- Dependency injection proper usage
- IDisposable implementations
- Logging best practices
- Configuration management

## Testing
- Missing unit tests
- Untested edge cases
- Mock usage appropriateness

## Style Guide
- Follow C# conventions (PascalCase for public members)
- Use meaningful variable names
- Proper indentation and formatting
- Consistent bracket placement
