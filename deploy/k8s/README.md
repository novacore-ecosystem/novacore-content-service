# Kubernetes deployment

Kustomize manifests for the API and the database migrator. PostgreSQL, Kafka, MongoDB, Vault and an NGINX ingress controller must already exist. Needs Kubernetes 1.30 or later.

```
base/api          Deployment, Service, NetworkPolicy
base/migrator     Job that migrates, adds system content types and publishes permissions
overlays/<env>/   vault (where secrets are), api, migrator
```

## Before the first deployment

1. Publish the building block versions listed in `Directory.Packages.props` to the package feed.
2. Replace the example hosts, Vault address and image names in `overlays/<env>`.
3. Build and push both images with an immutable tag.

## Vault secrets

Paths `nova-core/<env>/backend/common` then `nova-core/<env>/backend/content-service` (KV v2 mount `nova-core`, set as `Vault__Paths__0` and `Vault__Paths__1`); the later path wins. Keys use `__` for nesting. A Vault value overrides an environment variable of the same name.

Every `{{name}}` value of `appsettings.json` must be supplied, otherwise startup stops and lists the missing keys. Empty values belong to optional features and are only needed once the feature is on.

| Key | Value |
|---|---|
| `ConnectionStrings__DefaultConnection` | PostgreSQL of the host |
| `ConnectionStrings__MongoDB` | Inbox, outbox and jobs |
| `Kafka__BootstrapServers` | Brokers |
| `Jwt__SecretKey`, `Jwt__Issuer`, `Jwt__Audience` | Access tokens (key of 32+ characters) |
| `Logging__Seq__Url`, `Tracing__Endpoint` | Log and trace collectors |
| `MultiTenancy__Enabled`, `MultiTenancy__TenantServiceAddress`, `MultiTenancy__ServiceKey` | A database per tenant, read from the tenant service |
| `Encryption__DistributionKey` | Same value as the tenant service; needed with multi-tenancy |
| `Redis__ConnectionString` | Optional Redis cache of tenant configuration |

## Deploy

Once per environment (the namespace and the Vault token are never committed):

```bash
kubectl create namespace nova-dev
kubectl -n nova-dev create secret generic content-service-vault-token --from-literal=token="$VAULT_TOKEN"
kubectl -n nova-dev create secret tls content-service-tls --cert=tls.crt --key=tls.key
```

Every release, migrator first:

```bash
kubectl -n nova-dev delete job content-migrator --ignore-not-found
kubectl apply -k deploy/k8s/overlays/dev/migrator
kubectl -n nova-dev wait --for=condition=complete job/content-migrator --timeout=10m
kubectl apply -k deploy/k8s/overlays/dev/api
kubectl -n nova-dev rollout status deployment/content-service
```

If `wait` fails, read `kubectl -n nova-dev logs job/content-migrator` and do not roll out the API.

## Known limits

- Scheduled publication runs once a minute, so a release or expiry can be up to a minute late.
- Outgoing traffic is not restricted, because dependency addresses differ per cluster.
- The Vault token is a long-lived Secret; renew and rotate it.
