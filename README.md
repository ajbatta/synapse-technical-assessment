## TechnicalAssessment

### Tools Used
- Visual Studio 2022 (or `dotnet` CLI)
- xUnit for unit testing
- FluentAssertions for assertions

### AI Tools Used
- Cursor (AI pair programming assistant powered by GPT)

### Assumptions, Limitations, Future Improvements
- Assumes notes are simple free text where key phrases (e.g., "CPAP", "oxygen", "AHI") appear verbatim.
- Parsers rely on basic string/regex matching; they are not robust NLP and may miss edge cases or varied phrasing.
- Future improvements:
  - Expand regex/grammar coverage and add negative/edge-case tests.
  - Support additional devices and structured qualifiers.
  - Add validation and error reporting if parsing fails.
  - Generate HTML coverage reports in CI.

### How to Run
Prerequisites: .NET 8 SDK

Run the worker:
```bash
dotnet build
dotnet run --project .\TechnicalAssessment
```

Run tests with coverage:
```bash
dotnet test --collect:"XPlat Code Coverage" --results-directory .\TestResults
```
The Cobertura coverage file will be written under `TestResults/<guid>/coverage.cobertura.xml`.

Optional: Generate an HTML coverage report (may require network access to install the tool):
```bash
dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator -reports:".\TestResults\**\coverage.cobertura.xml" -targetdir:"CoverageReport" -reporttypes:"HtmlInline;TextSummary"
```
Open `CoverageReport\index.html` in your browser.


