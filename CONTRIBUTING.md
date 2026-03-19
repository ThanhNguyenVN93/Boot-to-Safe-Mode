# Contributing to Boot to Safe Mode Tool

Thank you for your interest in contributing! This document outlines the process for contributing to this project.

## 🎯 Code of Conduct

- Be respectful and professional
- Focus on the code, not personal attacks
- Help others learn and improve

## 🚀 How to Contribute

### 1. Reporting Issues

If you find a bug, please create an issue with:
- **Clear title** describing the problem
- **Steps to reproduce** the issue
- **Expected behavior** vs **actual behavior**
- **System information** (OS, .NET version, etc.)
- **Error messages** or screenshots

### 2. Feature Requests

Suggest enhancements by:
- Describing the use case
- Explaining why it would be useful
- Providing examples if possible

### 3. Code Contributions

#### Setup Development Environment
```powershell
# Clone the repository
git clone https://github.com/yourusername/frmboottosafemode.git
cd frmboottosafemode

# Install .NET 8 SDK
# https://dotnet.microsoft.com/download/dotnet/8.0

# Restore packages
dotnet restore

# Build the project
dotnet build -c Debug
```

#### Making Changes
1. Create a new branch: `git checkout -b feature/your-feature-name`
2. Make your changes following the code style
3. Test thoroughly
4. Commit with clear messages: `git commit -m "Add feature: description"`
5. Push to your fork and create a Pull Request

#### Code Style Guidelines
- Follow C# naming conventions (PascalCase for public members)
- Use meaningful variable names
- Add comments for complex logic
- Keep methods focused and small
- Add XML documentation for public APIs

#### Testing
- Test both Normal Mode and Safe Mode scenarios
- Verify UAC elevation handling
- Check error message clarity
- Test on Windows 10 and 11

### 4. Documentation Improvements

- Fix typos in README
- Clarify confusing sections
- Add more troubleshooting tips
- Improve code comments

## 🔄 Pull Request Process

1. **Update** README.md with any new features
2. **Add tests** if applicable
3. **Follow** the existing code style
4. **Reference** any related issues
5. **Write clear** commit messages
6. **Describe** your changes in the PR

### PR Template
```markdown
## Description
Brief description of changes

## Type of Change
- [ ] Bug fix
- [ ] New feature
- [ ] Documentation update
- [ ] Code refactor

## Testing
Describe testing performed

## Related Issues
Closes #(issue number)
```

## 📋 Areas for Contribution

### High Priority
- [ ] Command-line argument support (`/safemode`, `/normal`, `/silent`)
- [ ] Batch restart scheduling
- [ ] Multi-language support (i18n)
- [ ] Configuration file (remember last state)

### Medium Priority
- [ ] Dark mode theme
- [ ] System tray integration
- [ ] Event logging
- [ ] Network drive awareness in Safe Mode

### Low Priority
- [ ] UI redesign (modern WinUI 3 port)
- [ ] Performance optimization
- [ ] Additional hardware detection

## 🧪 Testing Requirements

Before submitting a PR, ensure:
- ✅ Application builds without errors
- ✅ No compiler warnings
- ✅ Boots to Safe Mode successfully
- ✅ Boots to Normal Mode successfully
- ✅ Timer displays current time
- ✅ Error messages are helpful
- ✅ UAC handling works correctly

## 📝 Commit Message Format

```
[TYPE] Short description (50 chars max)

Detailed explanation if needed. Wrap at 72 characters.

Fixes #123
```

Types:
- `[FEATURE]` - New functionality
- `[BUGFIX]` - Bug fix
- `[DOCS]` - Documentation
- `[REFACTOR]` - Code restructuring
- `[TEST]` - Test additions

## 🤝 Community

- Be welcoming to newcomers
- Answer questions helpfully
- Review others' contributions constructively
- Share knowledge and best practices

## ❓ Questions?

- Check existing issues/discussions first
- Ask in a new issue with `[QUESTION]` tag
- Reference relevant documentation

## 📜 License

By contributing, you agree your code will be licensed under the MIT License.

---

Thank you for making Boot to Safe Mode Tool better! 🚀
