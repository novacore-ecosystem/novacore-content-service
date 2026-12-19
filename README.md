# novacore-content-service

Manages NovaCore content: content types with custom fields, articles and editorial product reviews, versions and languages, review and scheduled publishing, categories and tags.

## Run locally

Needs the .NET 10 SDK, PostgreSQL, MongoDB and Kafka, and access to the `github-nova` package feed.

```bash
dotnet run --project src/NovaCore.Content.DbMigrator
dotnet run --project src/NovaCore.Content.API
dotnet test
```

Multi-tenancy is off by default: everything lives in the host database.

## Routes

| Route | Use |
|---|---|
| `/public/contents` | Published content, no sign-in needed for public items |
| `/contents` | Writing, review and publishing |
| `/content-types` | Types and their custom fields |
| `/categories`, `/tags` | Classification |
| `/deadletters` | Events that kept failing |

## Migrations

```bash
dotnet ef migrations add <Name> \
  --project src/NovaCore.Content.Persistence \
  --startup-project src/NovaCore.Content.Persistence
```

## Deploy

See [deploy/k8s/README.md](deploy/k8s/README.md).

## Tasks
Open and done work is tracked in `Tasks/README.md`.
