# CAR client (Angular 20)

```powershell
npm ci
npm start        # http://localhost:4200, proxies /api to https://localhost:5001
npm run lint
npm run test:ci  # headless Chrome
npm run build    # writes into ../src/Car.Web/wwwroot
```

Layout: `src/app/core` (shell, auth, HTTP), `src/app/shared/ui` (reusable components), `src/app/features/<slice>` (one folder per owner).
