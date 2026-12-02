<!-- Generated from Front.Builder/ckonf.json: do not edit. -->
# The App '$Front'

Its run time configuration is `appsettings.json`; this document describes it from its content and its compile time choices.

## The projects

- The App: `../Auth3.Front.App`
- The Builder: `../Front.Builder`

## The type set

The types of the packages of the App project (discovered from its folder).

## The configurable types by package

| Package | Configurable types |
|---|---|
| CK.AppIdentity | DevRunningStatus |
| CK.AppIdentity.AuthCenter.Remote | AuthCenterRemote |
| CK.AppIdentity.Configuration | AppIdentity |
| CK.AppIdentity.Cris | CrisChannel |
| CK.AppIdentity.HttpEndpoint | ForwardedHeaders, HttpEndpoint |
| CK.AppIdentity.KeyManagement | KeyManagement |
| CK.AppIdentity.PartyClient | PartyClient |
| CK.AppIdentity.TransportLayer | Transport |
| CK.Cris.Executor | CrisExecutionHost |
| CK.TS.Angular | NgApp |
| CK.TS.AspNet.Clients | Hosting, StaticFiles |
| CK.TypeScript | TypeScript |

## The singletons

### Singleton `AppIdentity`

Package: `CK.AppIdentity.Configuration`, type: `CK.AppIdentity.AppIdentityConfiguration`

| Key | Value |
|---|---|
| FullName | `Sample/Auth3/$Front/#Dev` |
| DomainName | *(none)* *(default)* |
| PartyName | *(none)* *(default)* |
| EnvironmentName | *(none)* *(default)* |
| Local | `{"PublicUrl":null,"DefaultAssembly":null,"Assemblies":null,"Features":{"HttpEndpoint":{"Key":"HttpEndpoint","Path":"ckonf:App:AppIdentity:Local:HttpEndpoint","Value":null},"PartyClient":{"Key":"PartyClient","Path":"ckonf:App:AppIdentity:Local:PartyClient","Value":null}}}` |
| Remotes | `{"Auth3":{"FullName":null,"DomainName":null,"PartyName":null,"EnvironmentName":null,"Address":"tcp:127.0.0.1:37300","DefaultAssembly":null,"Assemblies":null,"InstanceCount":null,"Instances":null,"MaxInstanceCount":null,"IsTemplate":false,"Features":{"AuthCenterRemote":{"Key":"AuthCenterRemote","Path":"ckonf:App:AppIdentity:Remotes:Auth3:AuthCenterRemote","Value":"True"},"KeyManagement":{"Key":"KeyManagement","Path":"ckonf:App:AppIdentity:Remotes:Auth3:KeyManagement","Value":null}}}}` |
| Tenants | `{}` *(default)* |
| StoreRootPath | *(none)* *(default)* |
| TrashBinRetention | `7.00:00:00` *(default)* |
| StrictConfigurationMode | *(none)* *(default)* |

### Singleton `CrisExecutionHost`

Package: `CK.Cris.Executor`, type: `CK.Cris.CrisExecutionHostConfiguration`

| Key | Value |
|---|---|
| ParallelRunnerCount | `1` *(default)* |

## The party '$Front'

- Full name: `Sample/Auth3/$Front/#Dev`
- Remotes: `$Auth3`

### Feature `HttpEndpoint`

Package: `CK.AppIdentity.HttpEndpoint`

### Feature `PartyClient`

Package: `CK.AppIdentity.PartyClient`

## The client 'App' of '$Front'

### Client feature `TypeScript`

Package: `CK.TypeScript`

Build time:

| Key | Value |
|---|---|
| TargetProjectPath | *(none)* *(default)* |
| DefaultTypeScriptVersion | *(none)* *(default)* |
| IntegrationMode | *(none)* *(default)* |
| InstallYarn | *(none)* *(default)* |
| GitIgnoreCKGenFolder | *(none)* *(default)* |
| AutoInstallJest | *(none)* *(default)* |
| EnableTSProjectReferences | *(none)* *(default)* |
| DefaultCulture | *(none)* *(default)* |
| ActiveCultures | *(none)* *(default)* |
| TypeFilterName | *(none)* *(default)* |
| Barrels | *(none)* *(default)* |
| Types | *(none)* *(default)* |
| ProjectPath | *(none)* *(default)* |
| Facts | `{}` *(default)* |

### Client feature `NgApp`

Package: `CK.TS.Angular`

Build time:

| Key | Value |
|---|---|
| RequestPath | `/` |
| DevServerPort | `4200` |

### Client feature `Hosting`

Package: `CK.TS.AspNet.Clients`

## The client 'MiniApp' of '$Front'

- Types: `CK.Ng.Cris.AspNet.CrisAspNetPackage, CK.Ng.Cris.AspNet`, `CK.Sample.Front.IFrontInfoQCommand, Auth3.Front.App`, `CK.TypeScript.TypeScriptClientFeature, CK.TypeScript`, `CK.TS.Angular.NgAppClientFeature, CK.TS.Angular`, `CK.TypeScript.HostingClientFeature, CK.TS.AspNet.Clients`

### Client feature `TypeScript`

Package: `CK.TypeScript`

Build time:

| Key | Value |
|---|---|
| TargetProjectPath | *(none)* *(default)* |
| DefaultTypeScriptVersion | *(none)* *(default)* |
| IntegrationMode | *(none)* *(default)* |
| InstallYarn | *(none)* *(default)* |
| GitIgnoreCKGenFolder | *(none)* *(default)* |
| AutoInstallJest | *(none)* *(default)* |
| EnableTSProjectReferences | *(none)* *(default)* |
| DefaultCulture | *(none)* *(default)* |
| ActiveCultures | *(none)* *(default)* |
| TypeFilterName | *(none)* *(default)* |
| Barrels | *(none)* *(default)* |
| Types | *(none)* *(default)* |
| ProjectPath | *(none)* *(default)* |
| Facts | `{}` *(default)* |

### Client feature `NgApp`

Package: `CK.TS.Angular`

Build time:

| Key | Value |
|---|---|
| RequestPath | *(none)* *(default)* |
| DevServerPort | `4201` |

### Client feature `Hosting`

Package: `CK.TS.AspNet.Clients`

## The other root keys

The App owns none of them (no configurable type, no structural key): they are the sections that its host reads.

`Logging`, `CK-Monitoring`
