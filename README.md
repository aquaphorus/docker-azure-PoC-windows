# docker-azure-PoC-windows

[![Build Status](https://dev.azure.com/aquaphorus/CICD%20project/_apis/build/status%2Faquaphorus.docker-azure-PoC-windows?branchName=main)](https://dev.azure.com/aquaphorus/CICD%20project/_build/latest?definitionId=1&branchName=main)

Test app built and deployed locally with a docker VM, passes unit tests on Azure pipeline including a
security scan. Results and code coverage are published on Azure and also publishes to GHCR when run on main.

## Pipeline steps: 
| Step | What it does |
| --- | --- |
| Install .net 10 | Installs .net 10 |
| Build and test | Runs the unit tests and collects the code coverage results. Test results are published to the 'Test' tab. |
| Publish Code Coverage | Publishes to the 'Code Coverage' tab. |
| Build docker image | Builds the docker image |
| Smoke test container | Builds the smoke test container in docker |
| Scan the docker image for vulnerabilities | Scans the image for vulnerabilities with Trivy with high/critical severity,
--ignore-unfixed is used to ignore known vulnerabilities from the base .net image that can't be fixed. |
| Log in to GCHR | Logs into GCHR, skips if not on 'main' branch. |
| Push image to GCHR | Publishes image in GCHR. Is tagged with the commit SHA. |
