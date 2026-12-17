# docker-azure-PoC-windows
test app built and deployed locally with a docker VM, passes unit tests run through an azure pipeline

## Endpoints

- `GET /health` returns 200 when the API is running
- `GET /hello/{name}` returns `{"message":"Hello, {name}!"}`

## Run

With Docker, at http://localhost:8080:

```
docker build -t docker-azure-poc .
docker run --rm -p 8080:8080 docker-azure-poc
```

With the .NET 10 SDK, at http://localhost:5182:

```
dotnet run --project src/Api
```

## Test

```
dotnet test
```
