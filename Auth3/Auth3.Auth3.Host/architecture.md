<!-- Generated from Auth3.Builder/ckonf.json: do not edit. -->
# The App '$Auth3'

Its run time configuration is `appsettings.json`; this document describes it from its content and its compile time choices.

## The projects

- The App: `../Auth3.Auth3.App`
- The Builder: `../Auth3.Builder`

## The type set

The types of the packages of the App project (discovered from its folder).

## The configurable types by package

| Package | Configurable types |
|---|---|
| Auth3.Auth3.App | Demo |
| CK.AppIdentity | DevRunningStatus |
| CK.AppIdentity.AuthCenter.Local | AuthCenter |
| CK.AppIdentity.AuthCenter.Oidc | Oidc |
| CK.AppIdentity.AuthCenter.Passkey | Passkey |
| CK.AppIdentity.AuthCenter.Password | Password |
| CK.AppIdentity.AuthCenter.Remote | AuthCenterRemote |
| CK.AppIdentity.AuthCenter.Weak | Weak |
| CK.AppIdentity.Configuration | AppIdentity |
| CK.AppIdentity.Cris | CrisChannel |
| CK.AppIdentity.KeyManagement | KeyManagement |
| CK.AppIdentity.TransportLayer | Transport |
| CK.Cris.Executor | CrisExecutionHost |
| CK.Globalization.Abstractions | Globalization |
| CK.Mail.SharedLayout | MailBranding |
| CK.Mailer | MailSender |
| CK.Mailer.MailKit | MailKit |
| CK.SqlServer.Setup.Model | SqlServer |
| CK.UserManagement.UserInvitation | UserInvitation |
| CK.UserProfile.UserPassword.Lost | PasswordLost |

## The real objects

### Real object `SqlServer`

Package: `CK.SqlServer.Setup.Model`, type: `CK.Setup.SqlServerConfiguration`

| Key | Value |
|---|---|
| DefaultDatabaseConnectionString | *(secret)* |
| Databases | *(contains secrets)* *(default)* |
| GlobalResolution | `false` *(default)* |
| IgnoreMissingDependencyIsError | `false` *(default)* |

## The singletons

### Singleton `AppIdentity`

Package: `CK.AppIdentity.Configuration`, type: `CK.AppIdentity.AppIdentityConfiguration`

| Key | Value |
|---|---|
| FullName | `Sample/Auth3/$Auth3/#Dev` |
| DomainName | *(none)* *(default)* |
| PartyName | *(none)* *(default)* |
| EnvironmentName | *(none)* *(default)* |
| Local | `{"PublicUrl":null,"DefaultAssembly":null,"Assemblies":null,"Features":{"AuthCenter":{"Key":"AuthCenter","Path":"ckonf:App:AppIdentity:Local:AuthCenter","Value":null},"MailSender":{"Key":"MailSender","Path":"ckonf:App:AppIdentity:Local:MailSender","Value":null}}}` |
| Remotes | `{"Front":{"FullName":null,"DomainName":null,"PartyName":null,"EnvironmentName":null,"Address":null,"DefaultAssembly":null,"Assemblies":null,"InstanceCount":null,"Instances":null,"MaxInstanceCount":null,"IsTemplate":false,"Features":{"AuthCenterRemote":{"Key":"AuthCenterRemote","Path":"ckonf:App:AppIdentity:Remotes:Front:AuthCenterRemote","Value":"True"},"KeyManagement":{"Key":"KeyManagement","Path":"ckonf:App:AppIdentity:Remotes:Front:KeyManagement","Value":null}}},"Admin":{"FullName":null,"DomainName":null,"PartyName":null,"EnvironmentName":null,"Address":null,"DefaultAssembly":null,"Assemblies":null,"InstanceCount":null,"Instances":null,"MaxInstanceCount":null,"IsTemplate":false,"Features":{"AuthCenterRemote":{"Key":"AuthCenterRemote","Path":"ckonf:App:AppIdentity:Remotes:Admin:AuthCenterRemote","Value":"True"},"KeyManagement":{"Key":"KeyManagement","Path":"ckonf:App:AppIdentity:Remotes:Admin:KeyManagement","Value":null}}},"Worker-{Name}":{"FullName":null,"DomainName":null,"PartyName":null,"EnvironmentName":null,"Address":null,"DefaultAssembly":null,"Assemblies":null,"InstanceCount":2,"Instances":null,"MaxInstanceCount":4,"IsTemplate":true,"Features":{"KeyManagement":{"Key":"KeyManagement","Path":"ckonf:App:AppIdentity:Remotes:Worker-{Name}:KeyManagement","Value":null}}},"Worker2":{"FullName":null,"DomainName":null,"PartyName":null,"EnvironmentName":null,"Address":null,"DefaultAssembly":null,"Assemblies":null,"InstanceCount":null,"Instances":null,"MaxInstanceCount":null,"IsTemplate":false,"Features":{"KeyManagement":{"Key":"KeyManagement","Path":"ckonf:App:AppIdentity:Remotes:Worker2:KeyManagement","Value":null}}}}` |
| Tenants | `{}` *(default)* |
| StoreRootPath | *(none)* *(default)* |
| TrashBinRetention | `7.00:00:00` *(default)* |
| StrictConfigurationMode | *(none)* *(default)* |

### Singleton `CrisExecutionHost`

Package: `CK.Cris.Executor`, type: `CK.Cris.CrisExecutionHostConfiguration`

| Key | Value |
|---|---|
| ParallelRunnerCount | `2` |

### Singleton `Demo`

Package: `Auth3.Auth3.App`, type: `CK.Sample.Auth3.DemoConfiguration`

| Key | Value |
|---|---|
| AlbertPassword | *(secret)* |
| OidcScheme | *(none)* *(default)* |
| OidcSub | *(none)* *(default)* |

### Singleton `Globalization`

Package: `CK.Globalization.Abstractions`, type: `CK.Globalization.GlobalizationConfiguration`

| Key | Value |
|---|---|
| ActiveCultures | *(empty)* *(default)* |

## The party '$Auth3'

- Full name: `Sample/Auth3/$Auth3/#Dev`
- Remotes: `$Front`, `$Admin`, `$Worker-1`, `$Worker-2`, `$Worker2`

### Feature `AuthCenter`

Package: `CK.AppIdentity.AuthCenter.Local`

Options: `Oidc`, `Passkey`, `Password`, `Weak`, `UserInvitation`, `PasswordLost`

### Feature `MailSender`

Package: `CK.Mailer`

Options: `MailKit`

## The other root keys

The App owns none of them (no configurable type, no structural key): they are the sections that its host reads.

`Logging`, `CK-Monitoring`
