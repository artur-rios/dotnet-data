# Changelog

All notable changes to the `ArturRios.Data` packages are recorded in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and each package adheres to
[Semantic Versioning](https://semver.org/spec/v2.0.0.html).

Packages are versioned and released independently. Each release is tagged `<PackageId>@<version>` and has its own
section, headed `[<PackageId> <version>]`, newest first.

## [Unreleased]

## [ArturRios.Data.PostgreSql 4.0.4] - 2026-12-07

### Changed

- `Npgsql.EntityFrameworkCore.PostgreSQL` updated from 10.0.3 to 10.0.4.

## [ArturRios.Data.Dapper 5.0.4] - 2026-12-07

### Changed

- `Dapper` updated from 2.1.89 to 2.1.100.

## [ArturRios.Data.MongoDb 3.0.4] - 2026-12-07

### Changed

- `MongoDB.Driver` updated from 3.14.0 to 3.14.1.

## [ArturRios.Data.DynamoDb 2.0.6] - 2026-12-07

### Changed

- `AWSSDK.DynamoDBv2` updated from 4.1.0.2 to 4.1.0.4.

## [ArturRios.Data.Export 3.0.0] - 2026-12-07

### Changed

- **Breaking:** Built on MessagePack 4.0.0 instead of 3.1.12. `MessagePackOptions.SerializerOptions` is MessagePack's
  own `MessagePackSerializerOptions`, so options set there are now MessagePack 4 options: v3's
  `MessagePackSerializerOptions.Standard`, `WithResolver` and the `MessagePack.Resolvers` namespace
  (`ContractlessStandardResolver` and the rest) are gone, and LZ4 compression (`WithCompression`) moved to the
  separate `MessagePack.LZ4` package. An application that references MessagePack 3 itself has to move to 4 with this
  release. The default options are MessagePack 4's contractless serialization,
  `new MessagePackSerializerOptions(MessagePackFormatterFactory.Default.WithContractless())`, which writes the same
  bytes the v3 contractless standard resolver did: an export is unchanged, and files exported before read the same.

## [ArturRios.Data.Export.Excel 2.2.0] - 2026-12-07

### Changed

- Depends on `ArturRios.Data.Export` 3.0.0. It exposes no MessagePack type, so nothing changes for its callers.

## [ArturRios.Data.Relational.Core 5.0.4] - 2026-11-19

### Changed

- `ArturRios.Output` updated from 3.3.2 to 3.3.3.

## [ArturRios.Data.Sqlite 4.0.3] - 2026-11-19

### Changed

- Depends on `ArturRios.Data.Relational.Core` 5.0.4 instead of 5.0.3.

## [ArturRios.Data.PostgreSql 4.0.3] - 2026-11-19

### Changed

- Depends on `ArturRios.Data.Relational.Core` 5.0.4 instead of 5.0.3.

## [ArturRios.Data.MySql 2.0.3] - 2026-11-19

### Changed

- Depends on `ArturRios.Data.Relational.Core` 5.0.4 instead of 5.0.3.

## [ArturRios.Data.Dapper 5.0.3] - 2026-11-19

### Changed

- Depends on `ArturRios.Data.Relational.Core` 5.0.4 instead of 5.0.3.

## [ArturRios.Data.MongoDb 3.0.3] - 2026-11-19

### Changed

- `ArturRios.Output` updated from 3.3.2 to 3.3.3.

## [ArturRios.Data.DynamoDb 2.0.5] - 2026-11-19

### Changed

- `ArturRios.Output` updated from 3.3.2 to 3.3.3.

## [ArturRios.Data.Export 2.2.3] - 2026-11-19

### Changed

- `ArturRios.Output` updated from 3.3.2 to 3.3.3.

## [ArturRios.Data.Export.Excel 2.1.2] - 2026-11-19

### Changed

- Depends on `ArturRios.Data.Export` 2.2.3 instead of 2.2.2.

## [ArturRios.Data.Relational.Core 5.0.3] - 2026-11-19

### Changed

- `ArturRios.Output` updated from 3.3.1 to 3.3.2.

### Fixed

- `Update`, `UpdateRange` and `Delete` (and their async forms) write an instance mapped from a request after the row
  was read on the same context, the usual `GetByIdAsync` then `UpdateAsync(new Product { Id = id, … })`. EF Core
  refused to track a second instance with the key it already tracked, so the write returned the generic data-access
  error; the instance the context tracked is now let go and the caller's is written.
- An update or delete of a `VersionedEntity<TKey>` is checked against the `ConcurrencyStamp` the caller's instance
  holds. For an instance the context had loaded, the stamp checked was the one it read, so a stale stamp set on it,
  such as one a client sent back with its edit, passed the check, and the write overwrote another writer's change
  instead of returning the concurrency-conflict error.
- The documentation's transaction examples check each repository call's envelope and throw on a failure. A
  repository returns a failed write on its envelope instead of throwing, and the unit of work rolls back only when
  the work throws, so the examples committed the first write when the second failed. The guides say so, and show
  `BeginTransactionAsync` for keeping the failed write's own message.

## [ArturRios.Data.Sqlite 4.0.2] - 2026-11-19

### Changed

- Depends on `ArturRios.Data.Relational.Core` 5.0.3 instead of 5.0.2.

## [ArturRios.Data.PostgreSql 4.0.2] - 2026-11-19

### Changed

- Depends on `ArturRios.Data.Relational.Core` 5.0.3 instead of 5.0.2.

## [ArturRios.Data.MySql 2.0.2] - 2026-11-19

### Changed

- Depends on `ArturRios.Data.Relational.Core` 5.0.3 instead of 5.0.2.

## [ArturRios.Data.Dapper 5.0.2] - 2026-11-19

### Changed

- Depends on `ArturRios.Data.Relational.Core` 5.0.3 instead of 5.0.2.

## [ArturRios.Data.MongoDb 3.0.2] - 2026-11-19

### Changed

- `ArturRios.Output` updated from 3.3.1 to 3.3.2.

### Fixed

- `MongoUnitOfWork.ExecuteInTransactionAsync` honours its cancellation token as the relational unit of work does. An
  already-canceled token throws `OperationCanceledException` before a session is started or the work runs, and a
  token canceled during work that did not observe it aborts the transaction instead of committing it. Before, the
  work ran on an already-canceled token, and the transaction committed wherever the MongoDB driver did not check the
  token itself: it checks none when it starts a session or commits an empty transaction.
- The documentation's transaction examples check each repository call's envelope and throw on a failure. A
  repository returns a failed write on its envelope instead of throwing, and the unit of work rolls back only when
  the work throws, so the examples committed the first write when the second failed. The guide says so.
- `CreateRange` documents that it is not atomic outside a unit of work.

## [ArturRios.Data.DynamoDb 2.0.4] - 2026-11-19

### Changed

- `AWSSDK.DynamoDBv2` updated from 4.0.110.3 to 4.1.0.2, and `ArturRios.Output` from 3.3.1 to 3.3.2.

### Fixed

- The docs say a `[DynamoDBVersion]` item's `DeleteAsync` checks its version, instead of calling every delete
  idempotent, and that `DynamoOptions.Region` is the signing region when `ServiceUrl` is set, instead of ignored.

## [ArturRios.Data.Export 2.2.2] - 2026-11-19

### Changed

- `ArturRios.Output` updated from 3.3.1 to 3.3.2.

### Fixed

- CSV and Excel exports leave out a property whose getter is not public, such as
  `public string PasswordHash { private get; set; }`, as the docs' "public readable properties" say and as the JSON
  export already did. Its value was written to every export.

## [ArturRios.Data.Export.Excel 2.1.1] - 2026-11-19

### Changed

- Depends on `ArturRios.Data.Export` 2.2.2 instead of 2.2.1, which leaves out a property whose getter is not public.

### Fixed

- `ExcelExporter` writes to a stream that refuses synchronous writes, such as ASP.NET Core's `HttpResponse.Body`
  (`AllowSynchronousIO` is off by default). ClosedXML saves with synchronous writes, so such an export always
  returned the generic export error; the workbook is now saved to memory and copied to the stream asynchronously. An
  already-canceled token also cancels an export with no records.

## [ArturRios.Data.Relational.Core 5.0.2] - 2026-11-14

### Changed

- EF Core and `Microsoft.Extensions.*` updated from 10.0.11 to 10.0.15, and `ArturRios.Output` from
  3.2.0 to 3.3.1.

## [ArturRios.Data.Sqlite 4.0.1] - 2026-11-14

### Changed

- `Microsoft.EntityFrameworkCore.Sqlite` and `Microsoft.Extensions.DependencyInjection.Abstractions` updated
  from 10.0.11 to 10.0.15.
- Depends on `ArturRios.Data.Relational.Core` 5.0.2 instead of 5.0.1.

## [ArturRios.Data.PostgreSql 4.0.1] - 2026-11-14

### Changed

- `Microsoft.Extensions.DependencyInjection.Abstractions` updated from 10.0.11 to 10.0.15.
- Depends on `ArturRios.Data.Relational.Core` 5.0.2 instead of 5.0.1.

## [ArturRios.Data.MySql 2.0.1] - 2026-11-14

### Changed

- `Microting.EntityFrameworkCore.MySql` updated from 10.0.10 to 10.0.14, and
  `Microsoft.Extensions.DependencyInjection.Abstractions` from 10.0.11 to 10.0.15.
- Depends on `ArturRios.Data.Relational.Core` 5.0.2 instead of 5.0.1.

## [ArturRios.Data.Dapper 5.0.1] - 2026-11-14

### Changed

- `Dapper` updated from 2.1.79 to 2.1.89, and `Microsoft.Extensions.*` from 10.0.11 to 10.0.15.
- Depends on `ArturRios.Data.Relational.Core` 5.0.2 instead of 5.0.1.

## [ArturRios.Data.MongoDb 3.0.1] - 2026-11-14

### Changed

- `MongoDB.Driver` updated from 3.11.0 to 3.14.0, `ArturRios.Output` from 3.2.0 to 3.3.1 and
  `Microsoft.Extensions.*` from 10.0.11 to 10.0.15.

## [ArturRios.Data.DynamoDb 2.0.3] - 2026-11-14

### Changed

- `AWSSDK.DynamoDBv2` updated from 4.0.103.4 to 4.0.110.3, `ArturRios.Output` from 3.2.0 to 3.3.1 and
  `Microsoft.Extensions.*` from 10.0.11 to 10.0.15.

## [ArturRios.Data.Export 2.2.1] - 2026-11-14

### Changed

- `MessagePack` updated from 3.1.8 to 3.1.12, `ArturRios.Output` from 3.2.0 to 3.3.1 and
  `Microsoft.Extensions.*` from 10.0.11 to 10.0.15.

## [ArturRios.Data.Relational.Core 5.0.1] - 2026-10-29

### Changed

- The project URL is the documentation site's new address, `https://docs.artur-rios.tech/dotnet-data`,
  since the site moved from GitHub Pages.

### Fixed

- The package README imports `Entity<TKey>` from its namespace, lists the MySQL
  provider, links to pages that exist, and links to the upgrade guide in this file instead of repeating it.
- A failed `EfRepository` write no longer poisons the context. EF Core keeps a
  rejected change pending, so after an error envelope (a unique violation, say) every later write on the same
  scoped context replayed it and failed too; the pending changes are now discarded.
- When a save fails, `BaseDbContext` restores the concurrency stamps it had
  just regenerated, so a `VersionedEntity<TKey>` keeps the stamp the database still holds and a retry is not
  reported as a concurrency conflict.
- `BaseDbContext` regenerates concurrency stamps on every save overload,
  including `SaveChanges(bool)` and `SaveChangesAsync(bool, CancellationToken)`, which skipped it before.
- `EfUnitOfWork` returns an error envelope when the transaction cannot begin
  (no connection, or a transaction already open on the context) instead of throwing, and clears the change
  tracker after a rollback, which still held the rolled-back writes as saved.
- The "no `IDatabaseProvider` registered" error names the package and the
  registration call that exist (for example `ArturRios.Data.Sqlite` and `AddSqliteProvider()`), not
  `ArturRios.Data.Core.SqLite` and `AddSqLiteProvider()`.

## [ArturRios.Data.Sqlite 4.0.0] - 2026-10-29

### Changed

- The project URL is the documentation site's new address, `https://docs.artur-rios.tech/dotnet-data`,
  since the site moved from GitHub Pages.
- Depends on `ArturRios.Data.Relational.Core` 5.0.1 instead of 4.0.1. No code changes: the
  package's public API (`SqliteProvider`, `AddSqliteProvider()`) uses only `IDatabaseProvider` and `DatabaseType`,
  which 5.0.0 left unchanged. Upgrading it moves the application onto `Relational.Core` 5.0.1; see
  [Upgrading from 4.x to 5.0](#upgrading-from-4x-to-50).

### Fixed

- The package README names the
  two-argument repository interfaces, and its documentation links point at pages that exist.

## [ArturRios.Data.PostgreSql 4.0.0] - 2026-10-29

### Changed

- The project URL is the documentation site's new address, `https://docs.artur-rios.tech/dotnet-data`,
  since the site moved from GitHub Pages.
- Depends on `ArturRios.Data.Relational.Core` 5.0.1 instead of 4.0.1. No code changes:
  the package's public API (`PostgreSqlProvider`, `AddPostgreSqlProvider()`) uses only `IDatabaseProvider` and
  `DatabaseType`, which 5.0.0 left unchanged. Upgrading it moves the application onto `Relational.Core` 5.0.1; see
  [Upgrading from 4.x to 5.0](#upgrading-from-4x-to-50).

### Fixed

- The package README names the
  two-argument repository interfaces, and its documentation links point at pages that exist.

## [ArturRios.Data.MySql 2.0.0] - 2026-10-29

### Changed

- The project URL is the documentation site's new address, `https://docs.artur-rios.tech/dotnet-data`,
  since the site moved from GitHub Pages.
- Depends on `ArturRios.Data.Relational.Core` 5.0.1 instead of 4.0.1. No code changes: the
  package's public API (`MySqlProvider`, `AddMySqlProvider()`) uses only `IDatabaseProvider` and `DatabaseType`,
  which 5.0.0 left unchanged. Upgrading it moves the application onto `Relational.Core` 5.0.1; see
  [Upgrading from 4.x to 5.0](#upgrading-from-4x-to-50).

### Fixed

- The package README names the
  two-argument repository interfaces, and its documentation links point at pages that exist.
- `MySqlProvider` detects the server version once per connection string and reuses it.
  Before, every DI scope (every request, in a web app) opened a connection to query the server version again.

## [ArturRios.Data.Dapper 5.0.0] - 2026-10-29

### Changed

- The project URL is the documentation site's new address, `https://docs.artur-rios.tech/dotnet-data`,
  since the site moved from GitHub Pages.
- Depends on `ArturRios.Data.Relational.Core` 5.0.1 instead of 4.0.1. No code changes: the
  package's public API uses `BaseDbContext` and `RelationalErrors`, which 5.0.0 left unchanged. Upgrading it moves
  the application onto `Relational.Core` 5.0.1; see [Upgrading from 4.x to 5.0](#upgrading-from-4x-to-50).

### Fixed

- The package README's documentation links point at pages that exist, and its examples
  list MySQL among the providers and import the provider they register.
- The `QueryFirstOrDefault` and `QuerySingleOrDefault` docs say that no row gives
  `default(T)`, which is `0` rather than `null` for a non-nullable value type.

## [ArturRios.Data.MongoDb 3.0.0] - 2026-10-29

### Changed

- The project URL is the documentation site's new address, `https://docs.artur-rios.tech/dotnet-data`,
  since the site moved from GitHub Pages.
- `Update`/`UpdateAsync` (and the range variants) of a document that no longer exists
  return the concurrency-conflict error, as `EfRepository` does. Before, the write matched nothing and reported
  success.
- `Delete`/`DeleteAsync` of a `VersionedDocument` deletes only at the version the
  caller holds; a stale or missing one returns the concurrency-conflict error, as `EfRepository` and
  `DynamoRepository` do. Before, a stale delete removed the newer version. Deleting a plain `Document` stays
  idempotent.
- `DeleteRange`/`DeleteRangeAsync` return only the ids actually deleted, as the
  interface documents and `EfRepository` does. Before, they returned every id passed in.

### Fixed

- The
  package README's documentation links point at pages that exist.
- The package README lists every service `AddMongoData` registers and says that `Query()`
  is not enveloped.
- When `MongoUnitOfWork` cannot start a transaction, for example on a standalone server,
  it returns an error envelope and restores the context's previous session. Before, the exception escaped the
  envelope and the context kept the disposed session, so every later repository call on that context failed.
- `GetById`/`GetByIdAsync` with an id that is not a valid `ObjectId` return a successful
  `null`, like any other id that matches nothing, instead of a data-access error. `DeleteRange` skips such ids.
- `CreateRange`/`CreateRangeAsync` with no documents succeed with an empty result, as
  `EfRepository` does, instead of returning a data-access error.

## [ArturRios.Data.DynamoDb 2.0.2] - 2026-10-29

### Changed

- The project URL is the documentation site's new address, `https://docs.artur-rios.tech/dotnet-data`,
  since the site moved from GitHub Pages.
- The concurrency-conflict message reads "the item was modified or removed by another
  process", matching the relational and MongoDB messages; a conditional check also fails when the item is gone.

### Fixed

- The
  package README's documentation links point at pages that exist.

## [ArturRios.Data.Export 2.2.0] - 2026-10-29

### Added

- `CsvOptions.EscapeFormulas` (default `true`) controls the CSV formula-injection guard
  described under Security.

### Changed

- The project URL is the documentation site's new address, `https://docs.artur-rios.tech/dotnet-data`,
  since the site moved from GitHub Pages.
- `WriteToFileAsync` writes to a temporary file beside
  the target and moves it into place when the write completes. A failed or cancelled export leaves an existing
  file untouched and no partial file behind; before, the file was truncated first and left half-written.

### Fixed

- The
  package README's documentation links point at pages that exist.
- The package README says that Excel writes booleans, dates
  and numbers as native cell values, and that `ExportFormat.Excel` needs `AddExcelExport()`.

### Security

- `CsvExporter` neutralizes formula injection. A text value that starts with `=`, `+`,
  `-`, `@`, a tab or a carriage return is written with a leading `'`, so a spreadsheet that opens the file shows
  it as text instead of running it (for example `=HYPERLINK(...)` or a DDE payload supplied by a user). Numbers
  and other formatted values are unchanged. Set `CsvOptions.EscapeFormulas = false` to write text verbatim.

## [ArturRios.Data.Export.Excel 2.1.0] - 2026-10-29

### Changed

- The project URL is the documentation site's new address, `https://docs.artur-rios.tech/dotnet-data`,
  since the site moved from GitHub Pages.
- `DateOnly`, `TimeSpan` and `TimeOnly` values are written as native date and
  time cells instead of text.
- `WriteToFileAsync` writes to a temporary file beside
  the target and moves it into place when the write completes. A failed or cancelled export leaves an existing
  file untouched and no partial file behind; before, the file was truncated first and left half-written.

### Fixed

- The
  package README's documentation links point at pages that exist.
- The package README says that Excel writes booleans, dates
  and numbers as native cell values, and that `ExportFormat.Excel` needs `AddExcelExport()`.
- A `double` or `float` that is `NaN` or infinite is written as text. Before, it
  failed the whole export.

## [ArturRios.Data.Relational.Core 5.0.0] - 2026-10-07

### Added

- `Entity<TKey>` and `VersionedEntity<TKey>`, keyed by any `IEquatable<TKey>` (`long`, `int`, `Guid`, `string`), with
  `IRepository<T, TKey>`, `IReadOnlyRepository<T, TKey>`, their async counterparts and `EfRepository<T, TKey>`. DI
  registers the two-argument contracts.
- `IVersionedEntity`, so `BaseDbContext` refreshes concurrency stamps for any key type.

### Removed

- **Breaking:** `Entity`, `VersionedEntity`, the single-argument repository interfaces and `EfRepository<T>`. Derive
  from `Entity<long>` / `VersionedEntity<long>` and inject `IRepository<T, long>` (and friends) to keep the previous
  behavior; see [Upgrading from 4.x to 5.0](#upgrading-from-4x-to-50).

### Upgrading from 4.x to 5.0

The non-generic `Entity`, `VersionedEntity`, single-argument repository interfaces and
`EfRepository<T>` were removed; every entity now declares its key type. To keep the previous
`long` keys, add `<long>` everywhere the old types appear:

| 4.x | 5.x |
|---|---|
| `class Product : Entity` | `class Product : Entity<long>` |
| `class Product : VersionedEntity` | `class Product : VersionedEntity<long>` |
| `IRepository<Product>` (and the other three interfaces) | `IRepository<Product, long>` |
| `EfRepository<Product>` | `EfRepository<Product, long>` |

The database schema is unchanged for `long` keys, so no migration is needed.

## [ArturRios.Data.MySql 1.0.0] - 2026-08-24

### Added

- First release: `AddMySqlProvider()` registers a MySQL / MariaDB provider for `ArturRios.Data.Relational.Core`, built
  on `Microting.EntityFrameworkCore.MySql` 10.0.10, a maintained fork of Pomelo with EF Core 10 support.

## [ArturRios.Data.Export 2.1.0] - 2026-08-24

### Added

- `JsonOptions.Effective`, the cached `JsonSerializerOptions` the exporter serializes with.

### Changed

- `JsonExporter` reuses one `JsonSerializerOptions` instead of building a fresh one, and losing System.Text.Json's
  metadata cache, on every export.
- Every await is configured with `ConfigureAwait(false)`.
- `ArturRios.Output` updated to 3.2.0 and `Microsoft.Extensions.*` to 10.0.11.

## [ArturRios.Data.Sqlite 3.1.0] - 2026-08-24

### Changed

- `SQLitePCLRaw.bundle_e_sqlite3` updated from 2.1.12 to 3.0.5, and `Microsoft.EntityFrameworkCore.Sqlite` to
  10.0.11.

## [ArturRios.Data.Relational.Core 4.0.1] - 2026-08-24

### Changed

- Every await is configured with `ConfigureAwait(false)`, so a caller that blocks on a returned task cannot deadlock
  on its synchronization context.
- `ArturRios.Output` updated to 3.2.0, and EF Core and `Microsoft.Extensions.*` to 10.0.11.

## [ArturRios.Data.Dapper 4.0.1] - 2026-08-24

### Changed

- Every await is configured with `ConfigureAwait(false)`.
- `Microsoft.Extensions.*` updated to 10.0.11.

## [ArturRios.Data.PostgreSql 3.0.2] - 2026-08-24

### Changed

- `Microsoft.Extensions.DependencyInjection.Abstractions` updated to 10.0.11.

## [ArturRios.Data.MongoDb 2.0.1] - 2026-08-24

### Changed

- Every await is configured with `ConfigureAwait(false)`.
- `MongoDB.Driver` updated to 3.11.0, `ArturRios.Output` to 3.2.0 and `Microsoft.Extensions.*` to 10.0.11.

## [ArturRios.Data.DynamoDb 2.0.1] - 2026-08-24

### Changed

- Every await is configured with `ConfigureAwait(false)`.
- `AWSSDK.DynamoDBv2` updated to 4.0.103.4, `ArturRios.Output` to 3.2.0 and `Microsoft.Extensions.*` to 10.0.11.

## [ArturRios.Data.Export.Excel 2.0.1] - 2026-08-24

### Changed

- `ClosedXML` updated to 0.105.1.

## [ArturRios.Data.PostgreSql 3.0.1] - 2026-08-14

### Changed

- Depends on `ArturRios.Data.Relational.Core` 4.0.0. No code changes.

## [ArturRios.Data.Sqlite 3.0.1] - 2026-08-14

### Changed

- Depends on `ArturRios.Data.Relational.Core` 4.0.0. No code changes.

## [ArturRios.Data.Relational.Core 4.0.0] - 2026-08-14

### Added

- `RelationalErrors`, which classifies a failure into a fixed caller-safe message: unique violation, integrity
  violation, concurrency conflict, transient, or generic.

### Changed

- **Breaking:** cancellation propagates out of `EfUnitOfWork` instead of being enveloped.

### Fixed

- `EfUnitOfWork` rolls back independently of the caller's cancellation token and swallows its own rollback errors, so
  a cancellation no longer makes rollback throw out of a method documented to return an envelope.
- Provider validation no longer crashes on an `IDatabaseProvider` whose implementation type has constructor
  dependencies.

### Security

- **Breaking:** error envelopes no longer carry the provider's exception text, which could name the violated index and
  the conflicting value, columns, SQL fragments or tables. They carry the fixed messages from `RelationalErrors`.

## [ArturRios.Data.Dapper 4.0.0] - 2026-08-14

### Added

- `DapperSqlQuery` takes an optional `ILogger` and writes the full exception there. Query parameters are never logged.

### Changed

- **Breaking:** the `Guarded`/`GuardedAsync` members of `DapperSqlQuery` are instance members and take the SQL text.

### Security

- **Breaking:** error envelopes carry the fixed messages from `RelationalErrors` instead of the provider's exception
  text.

## [ArturRios.Data.MongoDb 2.0.0] - 2026-08-14

### Added

- `MongoErrors`, which classifies a failure into a fixed caller-safe message.
- `MongoDocumentRepository` takes an optional `ILogger` and writes the full exception there. Document contents are
  never logged.

### Changed

- **Breaking:** cancellation propagates out of `MongoUnitOfWork` instead of being enveloped, and the guard and `Fail`
  members of `MongoDocumentRepository` are instance members with new parameters.

### Fixed

- `MongoUnitOfWork` rolls back independently of the caller's cancellation token, and restores the previous ambient
  session instead of clearing it, so a nested unit of work no longer de-enlists the outer one.
- `MongoDocumentRepository` reverts the optimistic-locking version bump when the replace throws, so a retry is no
  longer reported as a concurrency conflict.

### Security

- **Breaking:** error envelopes carry fixed messages instead of the driver's exception text, which could name
  collections and values.

## [ArturRios.Data.DynamoDb 2.0.0] - 2026-08-14

### Added

- `DynamoRepository` takes an optional `ILogger` and writes the full exception there. Item contents are never logged.

### Changed

- **Breaking:** the guard and `Fail` members of `DynamoRepository` are instance members with new parameters.
- Throttling and 5xx faults are reported as transient.

### Security

- **Breaking:** error envelopes carry fixed messages instead of the SDK's exception text, which could name tables and
  values.

## [ArturRios.Data.Export 2.0.0] - 2026-08-14

### Added

- `ExporterBase` and every exporter take an optional `ILogger` and write the full exception there. Exported data is
  never logged.

### Changed

- **Breaking:** the guard and `Fail` members of `ExporterBase` are instance members with new parameters, and
  `ExportFailedMessage` is the whole message rather than a prefix.

### Security

- **Breaking:** error envelopes carry fixed messages instead of the exception text, which could name file paths.

## [ArturRios.Data.Export.Excel 2.0.0] - 2026-08-14

### Changed

- **Breaking:** built on `ArturRios.Data.Export` 2.0.0: `ExcelExporter` takes an optional `ILogger`, and its error
  envelopes carry fixed messages instead of the exception text.

## [ArturRios.Data.Relational.Core 3.0.2] - 2026-07-23

### Changed

- `ArturRios.Output` updated from 3.0.0 to 3.1.0.

## [ArturRios.Data.MongoDb 1.0.3] - 2026-07-23

### Changed

- `ArturRios.Output` updated from 3.0.0 to 3.1.0.

## [ArturRios.Data.DynamoDb 1.0.3] - 2026-07-23

### Changed

- `ArturRios.Output` updated from 3.0.0 to 3.1.0.

## [ArturRios.Data.Export 1.0.3] - 2026-07-23

### Changed

- `ArturRios.Output` updated from 3.0.0 to 3.1.0.

## [ArturRios.Data.Relational.Core 3.0.1] - 2026-07-23

### Changed

- `ArturRios.Output` updated from 2.0.1 to 3.0.0.

## [ArturRios.Data.MongoDb 1.0.2] - 2026-07-23

### Changed

- `ArturRios.Output` updated from 2.0.1 to 3.0.0.

## [ArturRios.Data.DynamoDb 1.0.2] - 2026-07-23

### Changed

- `ArturRios.Output` updated from 2.0.1 to 3.0.0, and `AWSSDK.DynamoDBv2` to 4.0.101.4.

## [ArturRios.Data.Export 1.0.2] - 2026-07-23

### Changed

- `ArturRios.Output` updated from 2.0.1 to 3.0.0.

## [ArturRios.Data.Relational.Core 3.0.0] - 2026-07-23

### Added

- `AddDataConfigFromEnvironment` to read the data options from environment variables.

### Changed

- **Breaking:** `AddDataConfig(IConfiguration, ...)` is renamed to `AddDataConfigFromSettings` and takes a required
  section name.

## [ArturRios.Data.Dapper 3.0.0] - 2026-07-23

### Changed

- **Breaking:** depends on `ArturRios.Data.Relational.Core` 3.0.0, which renames the registration API.

## [ArturRios.Data.PostgreSql 3.0.0] - 2026-07-23

### Changed

- **Breaking:** depends on `ArturRios.Data.Relational.Core` 3.0.0, which renames the registration API.

## [ArturRios.Data.Sqlite 3.0.0] - 2026-07-23

### Changed

- **Breaking:** depends on `ArturRios.Data.Relational.Core` 3.0.0, which renames the registration API.

## [ArturRios.Data.Relational.Core 2.0.0] - 2026-07-22

### Changed

- **Breaking:** entity ids are `long` instead of `int`, through the repository interfaces and `EfRepository`
  (`GetById`, and the `Create`, `CreateRange`, `Delete` and `DeleteRange` return types).
- **Breaking:** `Entity` and `VersionedEntity` moved to the `ArturRios.Data.Relational.Core.Entities` namespace.

## [ArturRios.Data.Dapper 2.0.0] - 2026-07-22

### Changed

- **Breaking:** depends on `ArturRios.Data.Relational.Core` 2.0.0, where entity ids are `long`.

## [ArturRios.Data.PostgreSql 2.0.0] - 2026-07-22

### Changed

- **Breaking:** depends on `ArturRios.Data.Relational.Core` 2.0.0, where entity ids are `long`.

## [ArturRios.Data.Sqlite 2.0.0] - 2026-07-22

### Changed

- **Breaking:** depends on `ArturRios.Data.Relational.Core` 2.0.0, where entity ids are `long`.

## [ArturRios.Data.Relational.Core 1.0.1] - 2026-07-15

### Added

- A package README.

### Changed

- EF Core and `Microsoft.Extensions.*` updated to 10.0.10.

## [ArturRios.Data.Sqlite 1.0.1] - 2026-07-15

### Added

- A package README.

### Changed

- `Microsoft.EntityFrameworkCore.Sqlite` updated to 10.0.10.

### Security

- References `SQLitePCLRaw.bundle_e_sqlite3` 2.1.12 directly, lifting the bundled SQLite off 2.1.11 and its
  high-severity vulnerability (GHSA-2m69-gcr7-jv3q).

## [ArturRios.Data.PostgreSql 1.0.1] - 2026-07-15

### Added

- A package README.

### Changed

- `Npgsql.EntityFrameworkCore.PostgreSQL` updated to 10.0.3.

## [ArturRios.Data.Dapper 1.0.1] - 2026-07-15

### Added

- A package README.

### Changed

- `Microsoft.Extensions.DependencyInjection.Abstractions` updated to 10.0.10.

## [ArturRios.Data.MongoDb 1.0.1] - 2026-07-15

### Added

- A package README.

### Changed

- `MongoDB.Driver` updated to 3.10.0 and `Microsoft.Extensions.*` to 10.0.10.

## [ArturRios.Data.DynamoDb 1.0.1] - 2026-07-15

### Added

- A package README.

### Changed

- `AWSSDK.DynamoDBv2` updated to 4.0.101.2 and `Microsoft.Extensions.*` to 10.0.10.

## [ArturRios.Data.Export 1.0.1] - 2026-07-15

### Added

- A package README.

### Changed

- `MessagePack` updated to 3.1.8 and `Microsoft.Extensions.DependencyInjection.Abstractions` to 10.0.10.

## [ArturRios.Data.Export.Excel 1.0.1] - 2026-07-15

### Added

- A package README.

## [ArturRios.Data.Relational.Core 1.0.0] - 2026-07-15

### Added

- First release, succeeding the single `ArturRios.Data` package: `Entity` and `VersionedEntity` (optimistic
  concurrency), sync and async repository interfaces that return `DataOutput` / `ProcessOutput` envelopes,
  `EfRepository`, `BaseDbContext`, `EfUnitOfWork` transactions, `DataAccessException`, and the `IDatabaseProvider`
  seam with DI registration.

## [ArturRios.Data.Sqlite 1.0.0] - 2026-07-15

### Added

- First release: `AddSqliteProvider()` registers the SQLite provider for `ArturRios.Data.Relational.Core`.

## [ArturRios.Data.PostgreSql 1.0.0] - 2026-07-15

### Added

- First release: `AddPostgreSqlProvider()` registers the PostgreSQL (Npgsql) provider for
  `ArturRios.Data.Relational.Core`.

## [ArturRios.Data.Dapper 1.0.0] - 2026-07-15

### Added

- First release: `ISqlQuery` / `IAsyncSqlQuery` and `DapperSqlQuery` run raw-SQL reads over the EF connection and
  transaction, registered with `AddDapper()`.

## [ArturRios.Data.MongoDb 1.0.0] - 2026-07-15

### Added

- First release: `Document` / `VersionedDocument`, sync and async document repositories with server-side `Find`, a
  `Query()` escape hatch and opt-in optimistic concurrency, `MongoUnitOfWork` multi-document transactions, and
  `AddMongoData` registration.

## [ArturRios.Data.DynamoDb 1.0.0] - 2026-07-15

### Added

- First release: `IAsyncDynamoRepository<T>` and `DynamoRepository` over the AWS object-persistence model, with
  `[DynamoDBVersion]` optimistic concurrency, query, scan and batch operations, a `ServiceUrl` for DynamoDB Local /
  LocalStack, and `AddDynamoData` registration.

## [ArturRios.Data.Export 1.0.0] - 2026-07-15

### Added

- First release: CSV, JSON, TXT and MessagePack exporters behind `IExporter<T>`, column attributes, an
  `IExporterFactory` keyed by `ExportFormat`, and `AddExport` registration.

## [ArturRios.Data.Export.Excel 1.0.0] - 2026-07-15

### Added

- First release: a ClosedXML-backed `ExcelExporter` that adds `ExportFormat.Excel`.

## [ArturRios.Data 1.0.0] - 2026-06-20

### Added

- `Entity`, `ICrudRepository`, `IRangeRepository`, `IReadOnlyRepository` and `BaseDbContextOptions`, with XML
  documentation.

[Unreleased]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.PostgreSql@4.0.4...HEAD
[ArturRios.Data.PostgreSql 4.0.4]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.PostgreSql@4.0.3...ArturRios.Data.PostgreSql@4.0.4
[ArturRios.Data.Dapper 5.0.4]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Dapper@5.0.3...ArturRios.Data.Dapper@5.0.4
[ArturRios.Data.MongoDb 3.0.4]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.MongoDb@3.0.3...ArturRios.Data.MongoDb@3.0.4
[ArturRios.Data.DynamoDb 2.0.6]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.DynamoDb@2.0.5...ArturRios.Data.DynamoDb@2.0.6
[ArturRios.Data.Export 3.0.0]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Export@2.2.3...ArturRios.Data.Export@3.0.0
[ArturRios.Data.Export.Excel 2.2.0]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Export.Excel@2.1.2...ArturRios.Data.Export.Excel@2.2.0
[ArturRios.Data.Relational.Core 5.0.4]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Relational.Core@5.0.3...ArturRios.Data.Relational.Core@5.0.4
[ArturRios.Data.Sqlite 4.0.3]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Sqlite@4.0.2...ArturRios.Data.Sqlite@4.0.3
[ArturRios.Data.PostgreSql 4.0.3]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.PostgreSql@4.0.2...ArturRios.Data.PostgreSql@4.0.3
[ArturRios.Data.MySql 2.0.3]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.MySql@2.0.2...ArturRios.Data.MySql@2.0.3
[ArturRios.Data.Dapper 5.0.3]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Dapper@5.0.2...ArturRios.Data.Dapper@5.0.3
[ArturRios.Data.MongoDb 3.0.3]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.MongoDb@3.0.2...ArturRios.Data.MongoDb@3.0.3
[ArturRios.Data.DynamoDb 2.0.5]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.DynamoDb@2.0.4...ArturRios.Data.DynamoDb@2.0.5
[ArturRios.Data.Export 2.2.3]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Export@2.2.2...ArturRios.Data.Export@2.2.3
[ArturRios.Data.Export.Excel 2.1.2]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Export.Excel@2.1.1...ArturRios.Data.Export.Excel@2.1.2
[ArturRios.Data.Relational.Core 5.0.3]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Relational.Core@5.0.2...ArturRios.Data.Relational.Core@5.0.3
[ArturRios.Data.Sqlite 4.0.2]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Sqlite@4.0.1...ArturRios.Data.Sqlite@4.0.2
[ArturRios.Data.PostgreSql 4.0.2]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.PostgreSql@4.0.1...ArturRios.Data.PostgreSql@4.0.2
[ArturRios.Data.MySql 2.0.2]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.MySql@2.0.1...ArturRios.Data.MySql@2.0.2
[ArturRios.Data.Dapper 5.0.2]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Dapper@5.0.1...ArturRios.Data.Dapper@5.0.2
[ArturRios.Data.MongoDb 3.0.2]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.MongoDb@3.0.1...ArturRios.Data.MongoDb@3.0.2
[ArturRios.Data.DynamoDb 2.0.4]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.DynamoDb@2.0.3...ArturRios.Data.DynamoDb@2.0.4
[ArturRios.Data.Export 2.2.2]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Export@2.2.1...ArturRios.Data.Export@2.2.2
[ArturRios.Data.Export.Excel 2.1.1]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Export.Excel@2.1.0...ArturRios.Data.Export.Excel@2.1.1
[ArturRios.Data.Relational.Core 5.0.2]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Relational.Core@5.0.1...ArturRios.Data.Relational.Core@5.0.2
[ArturRios.Data.Sqlite 4.0.1]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Sqlite@4.0.0...ArturRios.Data.Sqlite@4.0.1
[ArturRios.Data.PostgreSql 4.0.1]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.PostgreSql@4.0.0...ArturRios.Data.PostgreSql@4.0.1
[ArturRios.Data.MySql 2.0.1]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.MySql@2.0.0...ArturRios.Data.MySql@2.0.1
[ArturRios.Data.Dapper 5.0.1]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Dapper@5.0.0...ArturRios.Data.Dapper@5.0.1
[ArturRios.Data.MongoDb 3.0.1]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.MongoDb@3.0.0...ArturRios.Data.MongoDb@3.0.1
[ArturRios.Data.DynamoDb 2.0.3]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.DynamoDb@2.0.2...ArturRios.Data.DynamoDb@2.0.3
[ArturRios.Data.Export 2.2.1]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Export@2.2.0...ArturRios.Data.Export@2.2.1
[ArturRios.Data.Relational.Core 5.0.1]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Relational.Core@5.0.0...ArturRios.Data.Relational.Core@5.0.1
[ArturRios.Data.Sqlite 4.0.0]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Sqlite@3.1.0...ArturRios.Data.Sqlite@4.0.0
[ArturRios.Data.PostgreSql 4.0.0]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.PostgreSql@3.0.2...ArturRios.Data.PostgreSql@4.0.0
[ArturRios.Data.MySql 2.0.0]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.MySql@1.0.0...ArturRios.Data.MySql@2.0.0
[ArturRios.Data.Dapper 5.0.0]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Dapper@4.0.1...ArturRios.Data.Dapper@5.0.0
[ArturRios.Data.MongoDb 3.0.0]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.MongoDb@2.0.1...ArturRios.Data.MongoDb@3.0.0
[ArturRios.Data.DynamoDb 2.0.2]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.DynamoDb@2.0.1...ArturRios.Data.DynamoDb@2.0.2
[ArturRios.Data.Export 2.2.0]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Export@2.1.0...ArturRios.Data.Export@2.2.0
[ArturRios.Data.Export.Excel 2.1.0]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Export.Excel@2.0.1...ArturRios.Data.Export.Excel@2.1.0
[ArturRios.Data.Relational.Core 5.0.0]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Relational.Core@4.0.1...ArturRios.Data.Relational.Core@5.0.0
[ArturRios.Data.MySql 1.0.0]: https://github.com/artur-rios/dotnet-data/releases/tag/ArturRios.Data.MySql@1.0.0
[ArturRios.Data.Export 2.1.0]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Export@2.0.0...ArturRios.Data.Export@2.1.0
[ArturRios.Data.Sqlite 3.1.0]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Sqlite@3.0.1...ArturRios.Data.Sqlite@3.1.0
[ArturRios.Data.Relational.Core 4.0.1]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Relational.Core@4.0.0...ArturRios.Data.Relational.Core@4.0.1
[ArturRios.Data.Dapper 4.0.1]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Dapper@4.0.0...ArturRios.Data.Dapper@4.0.1
[ArturRios.Data.PostgreSql 3.0.2]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.PostgreSql@3.0.1...ArturRios.Data.PostgreSql@3.0.2
[ArturRios.Data.MongoDb 2.0.1]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.MongoDb@2.0.0...ArturRios.Data.MongoDb@2.0.1
[ArturRios.Data.DynamoDb 2.0.1]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.DynamoDb@2.0.0...ArturRios.Data.DynamoDb@2.0.1
[ArturRios.Data.Export.Excel 2.0.1]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Export.Excel@2.0.0...ArturRios.Data.Export.Excel@2.0.1
[ArturRios.Data.PostgreSql 3.0.1]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.PostgreSql@3.0.0...ArturRios.Data.PostgreSql@3.0.1
[ArturRios.Data.Sqlite 3.0.1]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Sqlite@3.0.0...ArturRios.Data.Sqlite@3.0.1
[ArturRios.Data.Relational.Core 4.0.0]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Relational.Core@3.0.2...ArturRios.Data.Relational.Core@4.0.0
[ArturRios.Data.Dapper 4.0.0]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Dapper@3.0.0...ArturRios.Data.Dapper@4.0.0
[ArturRios.Data.MongoDb 2.0.0]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.MongoDb@1.0.3...ArturRios.Data.MongoDb@2.0.0
[ArturRios.Data.DynamoDb 2.0.0]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.DynamoDb@1.0.3...ArturRios.Data.DynamoDb@2.0.0
[ArturRios.Data.Export 2.0.0]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Export@1.0.3...ArturRios.Data.Export@2.0.0
[ArturRios.Data.Export.Excel 2.0.0]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Export.Excel@1.0.1...ArturRios.Data.Export.Excel@2.0.0
[ArturRios.Data.Relational.Core 3.0.2]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Relational.Core@3.0.1...ArturRios.Data.Relational.Core@3.0.2
[ArturRios.Data.MongoDb 1.0.3]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.MongoDb@1.0.2...ArturRios.Data.MongoDb@1.0.3
[ArturRios.Data.DynamoDb 1.0.3]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.DynamoDb@1.0.2...ArturRios.Data.DynamoDb@1.0.3
[ArturRios.Data.Export 1.0.3]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Export@1.0.2...ArturRios.Data.Export@1.0.3
[ArturRios.Data.Relational.Core 3.0.1]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Relational.Core@3.0.0...ArturRios.Data.Relational.Core@3.0.1
[ArturRios.Data.MongoDb 1.0.2]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.MongoDb@1.0.1...ArturRios.Data.MongoDb@1.0.2
[ArturRios.Data.DynamoDb 1.0.2]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.DynamoDb@1.0.1...ArturRios.Data.DynamoDb@1.0.2
[ArturRios.Data.Export 1.0.2]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Export@1.0.1...ArturRios.Data.Export@1.0.2
[ArturRios.Data.Relational.Core 3.0.0]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Relational.Core@2.0.0...ArturRios.Data.Relational.Core@3.0.0
[ArturRios.Data.Dapper 3.0.0]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Dapper@2.0.0...ArturRios.Data.Dapper@3.0.0
[ArturRios.Data.PostgreSql 3.0.0]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.PostgreSql@2.0.0...ArturRios.Data.PostgreSql@3.0.0
[ArturRios.Data.Sqlite 3.0.0]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Sqlite@2.0.0...ArturRios.Data.Sqlite@3.0.0
[ArturRios.Data.Relational.Core 2.0.0]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Relational.Core@1.0.1...ArturRios.Data.Relational.Core@2.0.0
[ArturRios.Data.Dapper 2.0.0]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Dapper@1.0.1...ArturRios.Data.Dapper@2.0.0
[ArturRios.Data.PostgreSql 2.0.0]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.PostgreSql@1.0.1...ArturRios.Data.PostgreSql@2.0.0
[ArturRios.Data.Sqlite 2.0.0]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Sqlite@1.0.1...ArturRios.Data.Sqlite@2.0.0
[ArturRios.Data.Relational.Core 1.0.1]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Relational.Core@1.0.0...ArturRios.Data.Relational.Core@1.0.1
[ArturRios.Data.Sqlite 1.0.1]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Sqlite@1.0.0...ArturRios.Data.Sqlite@1.0.1
[ArturRios.Data.PostgreSql 1.0.1]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.PostgreSql@1.0.0...ArturRios.Data.PostgreSql@1.0.1
[ArturRios.Data.Dapper 1.0.1]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Dapper@1.0.0...ArturRios.Data.Dapper@1.0.1
[ArturRios.Data.MongoDb 1.0.1]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.MongoDb@1.0.0...ArturRios.Data.MongoDb@1.0.1
[ArturRios.Data.DynamoDb 1.0.1]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.DynamoDb@1.0.0...ArturRios.Data.DynamoDb@1.0.1
[ArturRios.Data.Export 1.0.1]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Export@1.0.0...ArturRios.Data.Export@1.0.1
[ArturRios.Data.Export.Excel 1.0.1]: https://github.com/artur-rios/dotnet-data/compare/ArturRios.Data.Export.Excel@1.0.0...ArturRios.Data.Export.Excel@1.0.1
[ArturRios.Data.Relational.Core 1.0.0]: https://github.com/artur-rios/dotnet-data/compare/v1.0.0...ArturRios.Data.Relational.Core@1.0.0
[ArturRios.Data.Sqlite 1.0.0]: https://github.com/artur-rios/dotnet-data/releases/tag/ArturRios.Data.Sqlite@1.0.0
[ArturRios.Data.PostgreSql 1.0.0]: https://github.com/artur-rios/dotnet-data/releases/tag/ArturRios.Data.PostgreSql@1.0.0
[ArturRios.Data.Dapper 1.0.0]: https://github.com/artur-rios/dotnet-data/releases/tag/ArturRios.Data.Dapper@1.0.0
[ArturRios.Data.MongoDb 1.0.0]: https://github.com/artur-rios/dotnet-data/releases/tag/ArturRios.Data.MongoDb@1.0.0
[ArturRios.Data.DynamoDb 1.0.0]: https://github.com/artur-rios/dotnet-data/releases/tag/ArturRios.Data.DynamoDb@1.0.0
[ArturRios.Data.Export 1.0.0]: https://github.com/artur-rios/dotnet-data/releases/tag/ArturRios.Data.Export@1.0.0
[ArturRios.Data.Export.Excel 1.0.0]: https://github.com/artur-rios/dotnet-data/releases/tag/ArturRios.Data.Export.Excel@1.0.0
[ArturRios.Data 1.0.0]: https://github.com/artur-rios/dotnet-data/releases/tag/v1.0.0
