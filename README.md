# API Testing Framework

This is an xUnit integration-test project for the Restful Booker API.

## Run the tests

```sh
dotnet test
```

The booking CRUD test makes live requests to the configured API. Keep these tests low-volume and
do not use them as a load test against the shared public service.

## Configuration

`appsettings.json` is required and copied to the test output directory. It contains the API base
URL, request timeout, and the public demo account used by Restful Booker. The fixture validates
required values at startup and fails with the missing or invalid setting name.

Environment variables override the JSON configuration. Use double underscores for nested keys:

```text
APITESTING_ApiSettings__BaseUrl
APITESTING_ApiSettings__RequestTimeoutSeconds
APITESTING_Authentication__Username
APITESTING_Authentication__Password
```

Do not put private service credentials in the checked-in settings file. Supply private credentials
through environment variables or the CI secret store.

## Test design

- Each test scope gets its own API client and authentication cookie.
- `TokenManager` obtains and caches a token for the lifetime of that scope.
- API requests support cancellation tokens and use the configured timeout.
- Response bodies are disposed by the test/client that consumes them.
- Configuration validation has unit tests; API workflow tests exercise the live service.

The live integration test creates a booking and deletes it. A cleanup attempt runs if an assertion
fails after booking creation.
