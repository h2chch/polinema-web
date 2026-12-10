# Module 9: Setup

[Previous: Routing](08-routing.md) | [Tutorial index](README.md) | [Next: API Integration](10-api-integration.md)

## 1. Install the tools

The commands use PowerShell on Windows.

1. Install the [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0). The supplied API targets .NET 9. The SDK includes the ASP.NET Core runtime and the `dotnet` CLI; the runtime alone cannot build and run the API source.
2. Install a supported [Node.js](https://nodejs.org/) version, such as Node 24.15 or later in the 24.x line. npm is included with Node.js. The tutorial uses Angular CLI 22.3.0. Check [Angular version compatibility](https://angular.dev/reference/versions) for supported Node versions.
3. Install an editor such as [Visual Studio Code](https://code.visualstudio.com/).

Open a **new** terminal and check the tools:

```powershell
dotnet --list-sdks
dotnet --list-runtimes
node --version
npm --version
```

The lists should include a .NET 9 SDK and `Microsoft.AspNetCore.App` 9.0 runtime. .NET 9 is out of support and is used here only to match the supplied demo API.

## 2. Run the existing API

Place the supplied `EbookApi` folder in a working directory, for example:

```text
ebook-tutorial/
  EbookApi/
```

In PowerShell, change to `ebook-tutorial` and run:

```powershell
dotnet restore .\EbookApi\EbookApi.csproj
dotnet run --project .\EbookApi\EbookApi.csproj
```

Restore downloads the API's NuGet dependencies. Leave this terminal running and open [http://localhost:5000/swagger](http://localhost:5000/swagger). The API launch profile uses `http://localhost:5000` and Development mode. No database or additional .NET tools are needed.

The provided demo account is `student@polinema.edu` / `polinema123`. The API uses in-memory storage: restarting it removes registered accounts, loans, and password changes.

## 3. Create the Angular project and install dependencies

Open a second terminal in `ebook-tutorial`. The `EbookClient` directory must **not** already exist.

```powershell
npx --yes @angular/cli@22.3.0 new EbookClient --directory EbookClient --routing --style=css --skip-tests --defaults --skip-git --ssr=false --skip-install
cd .\EbookClient
npm install
```

`npx` downloads and runs the specified Angular CLI without requiring a global installation. The CLI creates the project; `npm install` then installs the dependencies in its generated `package.json`, including:

| Package                                                                 | Purpose                                      |
| ----------------------------------------------------------------------- | -------------------------------------------- |
| `@angular/core`, `@angular/common`, `@angular/platform-browser`         | Components, HTTP, pipes, and browser support |
| `@angular/router`                                                       | Routes and navigation                        |
| `@angular/forms`                                                        | Reactive forms and validation                |
| `rxjs`                                                                  | HTTP observables and operators               |
| `@angular/cli`, `@angular/build`, `@angular/compiler-cli`, `typescript` | Development and build tooling                |

No additional npm packages are required. The CLI also creates `src/main.ts` and `src/index.html`; leave them unchanged. Leave the generated CSS files empty. You will replace the generated root component and routing files below.

[Previous: Routing](08-routing.md) | [Tutorial index](README.md) | [Next: API Integration](10-api-integration.md)
