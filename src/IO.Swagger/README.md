# create token for calculation -curl
curl --location 'http://localhost:44391/auth/token'

# execute calc (check if valid token in HandleAuthenticateAsync middlware - if not 401)
curl --location 'http://localhost:44391/execute' \
--header 'accept: text/plain' \
--header 'Content-Type: application/json-patch+json' \
--header 'xOperation: sub' \
--header 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoiQ2FsY3VsYXRvclVzZXIiLCJleHAiOjE3NzA5NzUwNDUsImlzcyI6IkNhbGN1bGF0b3JBcGkiLCJhdWQiOiJDYWxjdWxhdG9yVXNlcnMifQ.RU5PPpQ_wSR7c6UqVYL2NvlzYtbgOkSqqhHCu9qFL8g' \
--data '{
  "num1": 7,
  "num2": 3
}'

# IO.Swagger - ASP.NET Core 2.0 Server

API for performing arithmetic operations based on a Header requirement.

## Run

Linux/OS X:

```
sh build.sh
```

Windows:

```
build.bat
```

## Run in Docker
docker-compose up --build

```
cd src/IO.Swagger
docker build -t io.swagger .
docker run -p 5000:5000 io.swagger
```
