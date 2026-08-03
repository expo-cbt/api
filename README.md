# ExpoCBT API/Web Service

![C#](https://img.shields.io/badge/C%23-13.x-239120.svg)
![.NET](https://img.shields.io/badge/.NET-9.x-5C2D91.svg)
![PostgreSQL](https://img.shields.io/badge/Postgres-18.x-316192.svg)

## Setup

```sh
git clone https://github.com/expo-cbt/api.git
cd api

uv sync
uv run manage.py migrate
uv run manage.py createsuperuser
uv run manage.py runserver

cp .env.example .env
```
