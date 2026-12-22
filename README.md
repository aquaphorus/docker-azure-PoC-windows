# Docker Azure Pipelines Demo

[![Build Status](https://dev.azure.com/aquaphorus/CICD%20project/_apis/build/status%2Fdocker-azure-pipeline-demo?repoName=aquaphorus%2Fdocker-azure-pipeline-demo&branchName=refs%2Fpull%2F4%2Fmerge)](https://dev.azure.com/aquaphorus/CICD%20project/_build/latest?definitionId=1&repoName=aquaphorus%2Fdocker-azure-pipeline-demo&branchName=refs%2Fpull%2F4%2Fmerge)

Test app built and deployed locally with a docker VM. An Azure pipeline runs the unit tests, smoke tests and security scans on the Docker image. Builds of 'main' also
push the image to GitHub Container Registry (GHCR). To see a pipeline summary, see 'Pipeline steps' section

## Endpoints

- `GET /health` returns 200 when the API is running
- `GET /hello/{name}` returns `{"message":"Hello, {name}!"}`

## Run

From GHCR, at http://localhost:8080:

```
docker pull ghcr.io/aquaphorus/docker-azure-pipeline-demo:latest
docker run --rm -p 8080:8080 ghcr.io/aquaphorus/docker-azure-pipeline-demo:latest
```

If the package is private, log in first with `docker login ghcr.io`, using a GitHub personal access token
with the `read:packages` scope as the password.

Built locally with Docker, at http://localhost:8080:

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

## Pipeline steps

| Step | What it does |
| --- | --- |
| Install .NET 10 | Installs the .NET 10 SDK. |
| Build and test | Builds the solution, runs the unit tests and collects code coverage. Test results are published to the run's **Tests** tab as "Unit tests". |
| Publish code coverage | Publishes the coverage report to the run's **Code Coverage** tab. Runs even if tests fail. |
| Build Docker image | Builds the Docker image. |
| Smoke test container | Starts the image as a container and checks that `/health` responds. |
| Scan image for vulnerabilities | Scans the image with Trivy and **fails the build** on any HIGH or CRITICAL vulnerability. `--ignore-unfixed` skips vulnerabilities that have no fix available yet. Could lead to users ignoring the scanner otherwise. |
| Log into GHCR | Logs into GHCR. Runs only on 'main'. |
| Push image to GHCR | Pushes the image to GHCR, tagged with the commit SHA and 'latest'. Runs only on 'main'. |
