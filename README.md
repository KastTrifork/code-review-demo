# AI Code Review Demo Repository

This repository demonstrates how AI tools (GitHub Copilot, GitHub Copilot CLI, and Claude Code) can assist with code review.

## Repository Structure

- **main branch** - Clean, well-structured ASP.NET Web API
- **feature/user-management** - Branch with intentional issues for review demonstration

## The Demo PR (feature/user-management)

This branch contains a feature adding user management capabilities with intentional issues:

### Issues to Find:
1. **Security Issues** - SQL injection vulnerability, insecure data handling
2. **Performance Issues** - N+1 query problem, unnecessary database operations
3. **Code Quality** - Missing null checks, poor error handling
4. **Best Practices** - Improper async patterns, missing validation
5. **Style Issues** - Inconsistent naming, poor formatting

## Tools for Code Review

### 1. GitHub Copilot (Web UI)
- Review PRs directly on GitHub.com
- Uses custom instructions from `.github/copilot-instructions.md`
- Triggered by `@copilot-preview review`

### 2. GitHub Copilot CLI
```bash
gh copilot review [files]
```
Provides terminal-based code review with detailed explanations.

### 3. Claude Code
```bash
claude code
# Then use: /review or follow the review skill
```
Launch Claude Code and use the `/review` skill for comprehensive analysis.

## Custom Instructions

The `.github/copilot-instructions.md` file contains guidelines for AI reviewers:
- Security considerations
- Performance optimization
- ASP.NET best practices
- Code quality standards
- Testing expectations

## Getting Started

1. **View the main branch code:**
   ```bash
   git checkout main
   ```

2. **View the problematic PR code:**
   ```bash
   git checkout feature/user-management
   ```

3. **Compare changes:**
   ```bash
   git diff main feature/user-management
   ```

4. **Use any of the three review tools** to analyze the changes.

## Questions to Answer During Demo

- What security vulnerabilities did each tool find?
- How detailed were the explanations?
- Did the tools catch all issues or miss some?
- How did custom instructions affect the review quality?
- Which tool provided the most actionable feedback?
