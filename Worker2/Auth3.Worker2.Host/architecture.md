<!-- Generated from Worker2.Builder/ckonf.json: do not edit. -->
# The App '$Worker2'

Its run time configuration is `appsettings.json`; this document describes it from its content and its compile time choices.

## The projects

- The App: `../Auth3.Worker2.App`
- The Builder: `../Worker2.Builder`

## The type set

The types of the packages of the App project (discovered from its folder).

## The configurable types by package

| Package | Configurable types |
|---|---|
| CK.AppIdentity | DevRunningStatus |
| CK.AppIdentity.AuthCenter.Remote | AuthCenterRemote |
| CK.AppIdentity.Configuration | AppIdentity |
| CK.AppIdentity.Cris | CrisChannel |
| CK.AppIdentity.KeyManagement | KeyManagement |
| CK.AppIdentity.TransportLayer | Transport |
| CK.Cris.Executor | CrisExecutionHost |

## The singletons

### Singleton `AppIdentity`

Package: `CK.AppIdentity.Configuration`, type: `CK.AppIdentity.AppIdentityConfiguration`

| Key | Value |
|---|---|
| FullName | `Sample/Auth3/$Worker2/#Dev` |
| DomainName | *(none)* *(default)* |
| PartyName | *(none)* *(default)* |
| EnvironmentName | *(none)* *(default)* |
| Local | `{"PublicUrl":null,"DefaultAssembly":null,"Assemblies":null,"Features":{"KeyManagement":{"Key":"KeyManagement","Path":"ckonf:App:AppIdentity:Local:KeyManagement","Value":null}}}` |
| Remotes | `{"Auth3":{"FullName":null,"DomainName":null,"PartyName":null,"EnvironmentName":null,"Address":"tcp:127.0.0.1:37300","DefaultAssembly":null,"Assemblies":null,"InstanceCount":null,"Instances":null,"MaxInstanceCount":null,"IsTemplate":false,"Features":{"AuthCenterRemote":{"Key":"AuthCenterRemote","Path":"ckonf:App:AppIdentity:Remotes:Auth3:AuthCenterRemote","Value":null}}}}` |
| Tenants | `{"{Name}":{"FullName":null,"DomainName":"Sample/Auth3/Customers/{Name}","EnvironmentName":null,"Local":{"PublicUrl":null,"DefaultAssembly":null,"Assemblies":null,"Features":{}},"Remotes":{},"InstanceCount":null,"Instances":null,"MaxInstanceCount":5,"IsTemplate":true}}` |
| StoreRootPath | *(none)* *(default)* |
| TrashBinRetention | `7.00:00:00` *(default)* |
| StrictConfigurationMode | *(none)* *(default)* |

### Singleton `CrisExecutionHost`

Package: `CK.Cris.Executor`, type: `CK.Cris.CrisExecutionHostConfiguration`

| Key | Value |
|---|---|
| ParallelRunnerCount | `1` *(default)* |

## The party '$Worker2'

- Full name: `Sample/Auth3/$Worker2/#Dev`
- Remotes: `$Auth3`

### Feature `KeyManagement`

Package: `CK.AppIdentity.KeyManagement`

## The other root keys

The App owns none of them (no configurable type, no structural key): they are the sections that its host reads.

`Logging`, `CK-Monitoring`
