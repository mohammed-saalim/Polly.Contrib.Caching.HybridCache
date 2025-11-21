# Contributing to Polly.Contrib.Caching.HybridCache

Thank you for considering contributing to this project.

## Getting Started

1. **Fork the repository** on GitHub
2. **Clone your fork** locally:
   ```bash
   git clone https://github.com/YOUR_USERNAME/Polly.Contrib.Caching.HybridCache.git
   cd Polly.Contrib.Caching.HybridCache
   ```
3. **Install dependencies**:
   ```bash
   dotnet restore
   ```

## Development Workflow

### Building the Project
```bash
dotnet build
```

### Running Tests
```bash
dotnet test
```

### Running Tests with Coverage
```bash
dotnet test --collect:"XPlat Code Coverage"
```

## Code Guidelines

### 1. Code Style
- Follow standard C# coding conventions
- Use meaningful variable and method names
- Add XML documentation comments for public APIs
- Keep methods focused and concise

### 2. Testing
- Write tests for all new features
- Maintain or improve code coverage (currently 95%+)
- Tests should be clear and descriptive
- Use the AAA pattern (Arrange, Act, Assert)

### 3. Documentation
- Update README.md if adding new features
- Add XML comments for public APIs
- Update CHANGELOG.md following [Keep a Changelog](https://keepachangelog.com/) format

## Pull Request Process

1. **Create a feature branch**:
   ```bash
   git checkout -b feature/your-feature-name
   ```

2. **Make your changes** and commit:
   ```bash
   git add .
   git commit -m "Add feature: description of your changes"
   ```

3. **Push to your fork**:
   ```bash
   git push origin feature/your-feature-name
   ```

4. **Open a Pull Request** on GitHub with:
   - Clear title describing the change
   - Detailed description of what and why
   - Reference to any related issues

5. **Ensure CI passes**:
   - All tests must pass
   - Code coverage should not decrease
   - Build must succeed

## Commit Message Guidelines

Follow conventional commits format:

- `feat:` - New feature
- `fix:` - Bug fix
- `docs:` - Documentation changes
- `test:` - Adding or updating tests
- `refactor:` - Code refactoring
- `chore:` - Maintenance tasks

Example:
```
feat: add support for async cache key generation
```

## Questions?

Feel free to open an issue for:
- Bug reports
- Feature requests
- Questions about usage or contribution

## Code of Conduct

Be respectful and considerate in all interactions. We're all here to learn and improve together.

## License

By contributing, you agree that your contributions will be licensed under the BSD-3-Clause License.
