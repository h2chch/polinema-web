# Module 00: Create an Angular App for the First Time

[Tutorial index](README.md) | [Next: Angular Patterns](01-angular-patterns.md)

## 1. Check Node.js

Open PowerShell and check that Node.js and npm are available:

```powershell
node --version
npm --version
```

Use a Node.js version supported by the Angular CLI used in this course.

## 2. Create the project

Choose a working folder, for example `C:\src\student`:

```powershell
cd C:\src\student
npx @angular/cli@22.3.0 new ebook-client --routing --style=css
cd ebook-client
npm install
```

The CLI asks a few interactive setup questions. For the simplest tutorial project, use standalone components and plain CSS. The project folder should look similar to:

```text
ebook-client/
  public/
  src/
    app/
    main.ts
    styles.css
  angular.json
  package.json
```

## 3. Run the application

```powershell
npm start
```

Open `http://localhost:4200`. Stop the development server with `Ctrl+C`.

## 4. Find the main files

- `src/main.ts` starts the Angular application.
- `src/app/app.ts` is the root standalone component.
- `src/app/app.routes.ts` contains route configuration.
- `src/app/app.config.ts` registers application providers.
- `src/styles.css` contains global styles.

## Small exercise

1. Create a new Angular project called `angular-practice`.
2. Start it with `npm start`.
3. Open `src/app/app.ts` and change the heading text in the inline template.

**Check:** The browser automatically updates and displays the new heading.

[Tutorial index](README.md) | [Next: Angular Patterns](01-angular-patterns.md)
