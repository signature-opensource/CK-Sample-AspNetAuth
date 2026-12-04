<!-- Generated from Worker.Builder/ckonf.json: do not edit. -->
# The App '$Worker'

Its run time configuration is `appsettings.json`; this document describes it from its content and its compile time choices.

## The projects

- The App: `../Auth3.Worker.App`
- The Builder: `../Worker.Builder`

## The type set

The types of the Model packages that the App project references (its heads and what they bring).

## The configurable types by package

| Package | Configurable types |
|---|---|
| CK.AppIdentity | DevRunningStatus |
| CK.AppIdentity.Abstractions | AppIdentity |
| CK.AppIdentity.Cris | CrisChannel |
| CK.AppIdentity.KeyManagement | KeyManagement |
| CK.AppIdentity.TransportLayer | Transport |
| CK.Cris.Executor | CrisExecutionHost |

## The singletons

### Singleton `AppIdentity`

Package: `CK.AppIdentity.Abstractions`, type: `CK.AppIdentity.AppIdentityConfiguration`

The App is a fleet: its Compile values only (the other ones are the ones of each instance).

| Key | Value |
|---|---|

### Singleton `CrisExecutionHost`

Package: `CK.Cris.Executor`, type: `CK.Cris.CrisExecutionHostConfiguration`

The App is a fleet: its Compile values only (the other ones are the ones of each instance).

| Key | Value |
|---|---|

## The party '$Worker-1'

- Full name: `Sample/Auth3/$Worker-1/#Dev`
- Remotes: `$Auth3`

## The other root keys

The App owns none of them (no configurable type, no structural key): they are the sections that its host reads.

`CK-Monitoring`, `Logging`
