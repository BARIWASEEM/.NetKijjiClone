# .NetKijjiClone
Kijji Clone

## Run the API and Angular client with Docker

From the repository root, run:

```bash
docker compose up --build
```

Open the Angular app at http://localhost:4200. The API Swagger UI is at
http://localhost:5021/swagger. Source changes under `client` are mounted into the
Angular container for live reload.

Stop the services with `Ctrl+C`, or run `docker compose down` from another terminal.
