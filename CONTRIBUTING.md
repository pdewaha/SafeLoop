# Contributing to SafeLoop

Thank you for your interest in contributing to SafeLoop!

## Licensing of Contributions (Dual-Licensing)

SafeLoop is released under the **GNU General Public License v3.0 (GPL-3.0)** (see [LICENSE](LICENSE)) and is also available under separate **commercial license agreements** from the copyright holder (`pdewaha`).

To preserve the ability to offer SafeLoop under both GPL-3.0 and commercial licenses:

1. **Open-Source License:** By submitting a pull request, patch, issue snippet, or other contribution to this repository, you agree that your contribution is licensed under the **GNU General Public License v3.0** (or any later version, if applicable).
2. **Commercial Dual-Licensing Grant:** You grant the project maintainer (`pdewaha`) a perpetual, worldwide, non-exclusive, royalty-free, irrevocable license to reproduce, modify, distribute, sublicense, and relicense your contributions under commercial or other non-GPL terms.
3. **Originality & Authority:** You confirm that your contribution is your own original work (or that you have the necessary rights to grant these permissions) and that it does not include third-party code incompatible with these terms.

## Safety & Code Quality Guidelines

- Never commit secrets, API keys, Firebase `google-services*.json` files, Nightscout tokens, or personal health data.
- Keep unit tests passing before opening a pull request:
  ```powershell
  dotnet test SafeLoop.Loop.Tests\SafeLoop.Loop.Tests.csproj
  ```
- Any changes affecting insulin dosing, loop calculations, CGM parsing, or safety thresholds must be clearly documented and accompanied by tests.
