<!-- Generated from Front.Builder/ckonf.jsonc: do not edit. -->
# The App '$Front'

Its run time configuration is `appsettings.json`; this document describes it from its content and its compile time choices.

## The projects

- The App: `../Auth3.Front.App`
- The Builder: `../Front.Builder`

## The type set

The types of the Model packages that the App project references (its heads and what they bring).

## The configurable types by package

| Package | Configurable types |
|---|---|
| CK.AppIdentity | DevRunningStatus |
| CK.AppIdentity.Abstractions | AppIdentity |
| CK.AppIdentity.AuthCenter.Remote | AuthCenterRemote |
| CK.AppIdentity.Cris | CrisChannel |
| CK.AppIdentity.HttpEndpoint | ForwardedHeaders, HttpEndpoint |
| CK.AppIdentity.KeyManagement | KeyManagement |
| CK.AppIdentity.PartyClient | PartyClient |
| CK.AppIdentity.TransportLayer | Transport |
| CK.Cris | Cris |
| CK.Cris.AspNet | Cris |
| CK.Cris.Executor | CrisExecutionHost |
| CK.TS.Angular | NgApp |
| CK.TS.AspNet.Clients | Hosting, StaticFiles |
| CK.TypeScript | TypeScript |

## The singletons

### Singleton `AppIdentity`

Package: `CK.AppIdentity.Abstractions`, type: `CK.AppIdentity.AppIdentityConfiguration`

| Key | Value |
|---|---|
| FullName | `Sample/Auth3/$Front/#Dev` |
| DomainName | *(none)* *(default)* |
| PartyName | *(none)* *(default)* |
| EnvironmentName | *(none)* *(default)* |
| Local | `{"PublicUrl":null,"Features":["HttpEndpoint","PartyClient"]}` |
| Remotes | `{"Auth3":{"FullName":null,"DomainName":null,"PartyName":null,"EnvironmentName":null,"Address":"tcp:127.0.0.1:37300","InstanceCount":null,"Instances":null,"MaxInstanceCount":null,"IsTemplate":false,"Features":["AuthCenterRemote","KeyManagement"]}}` |
| Tenants | `{}` *(default)* |
| StoreRootPath | *(none)* *(default)* |
| TrashBinRetention | `7.00:00:00` *(default)* |
| StrictConfigurationMode | *(none)* *(default)* |

### Singleton `Cris`

Package: `CK.Cris`, type: `CK.Cris.CrisConfiguration`

| Key | Value |
|---|---|
| Frontiers | `{}` *(default)* |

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
| Barrels | *(none)* *(default)* |
| LibraryVersions | *(none)* *(default)* |
| IgnoreVersionsBound | *(none)* *(default)* |
| GenerateDocumentation | *(none)* *(default)* |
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

### Client feature `Cris`

Package: `CK.Cris.AspNet`

Build time:

| Key | Value |
|---|---|
| Frontier | `{"Types":["*, Auth3.Front.App","*, Sample.Shared","*, CK.IO.Actor","*, CK.IO.UserProfile","*, CK.IO.Authentication","*, CK.IO.Authentication.Basic","*, CK.IO.Authentication.Passkey","*, CK.IO.Authentication.Weak","*, CK.IO.User.UserOidc","*, CK.IO.User.UserPasskey","*, CK.IO.User.UserPassword"],"ExcludedTypes":["CK.Sample.Front.IFrontInfoQCommand, Auth3.Front.App","CK.IO.Authentication.IRemoteLoginCallbackCommand, CK.IO.Authentication"]}` |

## The client 'MiniApp' of '$Front'

- Types: `CK.Ng.Cris.AspNet.CrisAspNetPackage, CK.Ng.Cris.AspNet`, `CK.TypeScript.TypeScriptClientFeature, CK.TypeScript`, `CK.TS.Angular.NgAppClientFeature, CK.TS.Angular`, `CK.TypeScript.HostingClientFeature, CK.TS.AspNet.Clients`, `CK.Cris.AspNet.CrisClientFeature, CK.Cris.AspNet`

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
| Barrels | *(none)* *(default)* |
| LibraryVersions | *(none)* *(default)* |
| IgnoreVersionsBound | *(none)* *(default)* |
| GenerateDocumentation | *(none)* *(default)* |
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

### Client feature `Cris`

Package: `CK.Cris.AspNet`

Build time:

| Key | Value |
|---|---|
| Frontier | `{"Types":["CK.Sample.Front.IFrontInfoQCommand, Auth3.Front.App"],"ExcludedTypes":[]}` |

## The Cris commands

### The commands

| Command | Exposure | Handler | Route |
|---|---|---|---|
| `CK.AppIdentity.Cris.IGetAcceptingRemotesQCommand` | Internal | `CK.AppIdentity.Cris.AcceptingRemotesHandler.Handle` | `/.cris` |
| `CK.AppIdentity.Cris.IGetKeyEventsQCommand` | Internal | `CK.AppIdentity.Cris.KeyEventsHandler.Handle` | `/.cris` |
| `CK.AppIdentity.Cris.IPartyRoutedCommand` | Internal | *not handled* | `/.cris` |
| `CK.Cris.AmbientValues.IAmbientValuesCollectCommand` | Public | `CK.Cris.AmbientValues.AmbientValuesService.GetValues` | `/.cris` |
| `CK.IO.Actor.IAddMemberToGroupCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.Actor.ICheckUserNameAvailabilityCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.Actor.IClearMemberGroupsCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.Actor.ICreateGroupCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.Actor.ICreateUserCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.Actor.IDestroyGroupCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.Actor.IDestroyUserCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.Actor.IGetUserProfileQCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.Actor.IRemoveAllMembersFromGroupCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.Actor.IRemoveMemberFromGroupCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.Actor.ISetUserNameCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.Actor.ITestBatchCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.Actor.ITestCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.Actor.IUpdateUserCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.AuthCenter.IGetRemoteEncryptionKeyQCommand` | Internal | *not handled* | `/.cris` |
| `CK.IO.AuthCenter.IGetSystemListQCommand` | Internal | *not handled* | `/.cris` |
| `CK.IO.AuthCenter.IReadmitPartyNameCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.AuthCenter.IRevokePartyCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.AuthCenter.ISystemListCommand` | Internal | `CK.AppIdentity.AuthCenter.SystemListHandler.HandleAsync` | `/.cris` |
| `CK.IO.AuthCenter.IVerifyCallerProofCommand` | Internal | *not handled* | `/.cris` |
| `CK.IO.AuthCenter.IVerifyRoutedProofQCommand` | Internal | *not handled* | `/.cris` |
| `CK.IO.Authentication.Basic.IBasicLoginCommand` | Public | `CK.Auth.BasicLoginHandler.HandleAsync` | `/.cris/auth` |
| `CK.IO.Authentication.IClearImpersonationCommand` | Public | `CK.Auth.AuthenticationSessionHandlers.HandleAsync` | `/.cris/auth` |
| `CK.IO.Authentication.IClearImpersonationOperationCommand` | Internal | *not handled* | `/.cris` |
| `CK.IO.Authentication.ICompleteRemoteLoginOperationCommand` | Internal | *not handled* | `/.cris` |
| `CK.IO.Authentication.IGetLoginSchemesQCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.Authentication.IImpersonateCommand` | Public | `CK.Auth.AuthenticationSessionHandlers.HandleAsync` | `/.cris/auth` |
| `CK.IO.Authentication.IImpersonateOperationCommand` | Internal | *not handled* | `/.cris` |
| `CK.IO.Authentication.ILogoutSessionCommand` | Public | `CK.Auth.AuthenticationSessionHandlers.HandleAsync` | `/.cris/auth` |
| `CK.IO.Authentication.ILogoutSessionOperationCommand` | Internal | *not handled* | `/.cris` |
| `CK.IO.Authentication.IOpenSessionOperationCommand` | Internal | *not handled* | `/.cris` |
| `CK.IO.Authentication.IRefreshSessionCommand` | Public | `CK.Auth.AuthenticationSessionHandlers.HandleAsync` | `/.cris/auth` |
| `CK.IO.Authentication.IRefreshSessionOperationCommand` | Internal | *not handled* | `/.cris` |
| `CK.IO.Authentication.IRemoteLoginCallbackCommand` | Public | `CK.Auth.AuthenticationSessionHandlers.HandleAsync` | `/.cris/auth` |
| `CK.IO.Authentication.IStartLoginCommand` | Public | `CK.Auth.AuthenticationSessionHandlers.HandleAsync` | `/.cris/auth` |
| `CK.IO.Authentication.IStartRemoteLoginOperationCommand` | Internal | *not handled* | `/.cris` |
| `CK.IO.Authentication.Passkey.IFinishPasskeyLoginOperationCommand` | Internal | *not handled* | `/.cris` |
| `CK.IO.Authentication.Passkey.IFinishPasskeyRegistrationOperationCommand` | Internal | *not handled* | `/.cris` |
| `CK.IO.Authentication.Passkey.IPasskeyLoginCommand` | Public | `CK.Auth.PasskeyHandlers.HandleAsync` | `/.cris/auth` |
| `CK.IO.Authentication.Passkey.IPasskeyRegistrationCommand` | Public | `CK.Auth.PasskeyHandlers.HandleAsync` | `/.cris/auth` |
| `CK.IO.Authentication.Passkey.IStartPasskeyLoginCommand` | Public | `CK.Auth.PasskeyHandlers.HandleAsync` | `/.cris/auth` |
| `CK.IO.Authentication.Passkey.IStartPasskeyLoginOperationCommand` | Internal | *not handled* | `/.cris` |
| `CK.IO.Authentication.Passkey.IStartPasskeyRegistrationCommand` | Public | `CK.Auth.PasskeyHandlers.HandleAsync` | `/.cris/auth` |
| `CK.IO.Authentication.Passkey.IStartPasskeyRegistrationOperationCommand` | Internal | *not handled* | `/.cris` |
| `CK.IO.Authentication.Weak.IWeakLoginCommand` | Public | `CK.Auth.WeakLoginHandler.HandleAsync` | `/.cris/auth` |
| `CK.IO.Globalization.Commands.IGetAllCulturesQCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.Globalization.Commands.IGetCultureHierarchyQCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.Globalization.Commands.IGetCultureQCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.User.PreferredCulture.ISetUserExtendedCultureCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.User.UserBanned.IDestroyUserBannedCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.User.UserBanned.ISetUserBannedCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.User.UserOidc.IGetOidcIdentitiesQCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.User.UserOidc.IUnlinkOidcIdentityCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.User.UserPasskey.IDeletePasskeyCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.User.UserPasskey.IDeleteUserPasskeyCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.User.UserPasskey.IGetPasskeysQCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.User.UserPasskey.IRenamePasskeyCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.User.UserPassword.IAddPasswordCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.User.UserPassword.ICreateOrUpdatePasswordCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.User.UserPassword.IRemovePasswordCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.User.UserPassword.ISetPasswordCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.UserManagement.ICompleteRegistrationCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.UserManagement.ICreateInvitationCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.UserManagement.ICreateWorkspaceUserCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.UserManagement.IDeactivateInvitationsCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.UserManagement.IDestroyInvitationsCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.UserManagement.IEditWorkspaceUserCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.UserManagement.IForceResetUserPasswordCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.UserManagement.IGetPlatformPendingInvitationsQCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.UserManagement.IGetPlatformUsersQCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.UserManagement.IGetUserCreationDataQCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.UserManagement.IGetWorkspaceInvitationDataQCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.UserManagement.IGetWorkspacePendingInvitationsQCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.UserManagement.IGetWorkspaceUserEditDataQCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.UserManagement.IGetWorkspaceUsersQCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.UserManagement.IResendInvitationsCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.UserManagement.IValidateInvitationTokenCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.UserProfile.Workspace.ISetPreferredWorkspaceIdCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.Workspace.ICreateWorkspaceCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.Workspace.IDestroyWorkspaceCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.Workspace.IPlugWorkspaceCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.Workspace.IRenameWorkspaceCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.Workspace.IUnplugWorkspaceCommand` | Public | *not handled* | `/.cris` |
| `CK.Sample.Front.IAskLaterQCommand` | Public | `CK.Sample.Front.ArchitectureHandlers.HandleAsync` | `/.cris` |
| `CK.Sample.Front.IFrontInfoQCommand` | Public | `CK.Sample.Front.FrontInfoService.GetFrontInfo` | `/.cris` |
| `CK.Sample.Front.IGetTopologyQCommand` | Public | `CK.Sample.Front.ArchitectureHandlers.Handle` | `/.cris` |
| `CK.Sample.Front.IHelloCommand` | Public | `CK.Sample.Front.HelloService.Hello` | `/.cris` |
| `CK.Sample.IWhoAmIQCommand` | Public | `CK.Sample.WhoAmIHandler.Handle` | `/.cris` |

### The events

*(none)*

## The Cris channels

### The frontiers

| Frontier | Accepted from inside the System | Accepted from outside |
|---|---|---|
| `AllExchangeable` | `CK.AppIdentity.Cris.IGetAcceptingRemotesQCommand`, `CK.AppIdentity.Cris.IGetKeyEventsQCommand`, `CK.AppIdentity.Cris.IPartyRoutedCommand`, `CK.Cris.AmbientValues.IAmbientValuesCollectCommand`, `CK.IO.AuthCenter.ISystemListCommand`, `CK.IO.Authentication.Basic.IBasicLoginCommand`, `CK.IO.Authentication.IClearImpersonationCommand`, `CK.IO.Authentication.IImpersonateCommand`, `CK.IO.Authentication.ILogoutSessionCommand`, `CK.IO.Authentication.IRefreshSessionCommand`, `CK.IO.Authentication.IRemoteLoginCallbackCommand`, `CK.IO.Authentication.IStartLoginCommand`, `CK.IO.Authentication.Passkey.IPasskeyLoginCommand`, `CK.IO.Authentication.Passkey.IPasskeyRegistrationCommand`, `CK.IO.Authentication.Passkey.IStartPasskeyLoginCommand`, `CK.IO.Authentication.Passkey.IStartPasskeyRegistrationCommand`, `CK.IO.Authentication.Weak.IWeakLoginCommand`, `CK.Sample.Front.IAskLaterQCommand`, `CK.Sample.Front.IFrontInfoQCommand`, `CK.Sample.Front.IGetTopologyQCommand`, `CK.Sample.Front.IHelloCommand`, `CK.Sample.IWhoAmIQCommand` | `CK.Cris.AmbientValues.IAmbientValuesCollectCommand`, `CK.IO.Authentication.Basic.IBasicLoginCommand`, `CK.IO.Authentication.IClearImpersonationCommand`, `CK.IO.Authentication.IImpersonateCommand`, `CK.IO.Authentication.ILogoutSessionCommand`, `CK.IO.Authentication.IRefreshSessionCommand`, `CK.IO.Authentication.IRemoteLoginCallbackCommand`, `CK.IO.Authentication.IStartLoginCommand`, `CK.IO.Authentication.Passkey.IPasskeyLoginCommand`, `CK.IO.Authentication.Passkey.IPasskeyRegistrationCommand`, `CK.IO.Authentication.Passkey.IStartPasskeyLoginCommand`, `CK.IO.Authentication.Passkey.IStartPasskeyRegistrationCommand`, `CK.IO.Authentication.Weak.IWeakLoginCommand`, `CK.Sample.Front.IAskLaterQCommand`, `CK.Sample.Front.IFrontInfoQCommand`, `CK.Sample.Front.IGetTopologyQCommand`, `CK.Sample.Front.IHelloCommand`, `CK.Sample.IWhoAmIQCommand` |

### The remotes

| Remote | Frontier | Inside the System | Named but refused |
|---|---|---|---|
| `AppIdentity:Remotes:Auth3` | `AllExchangeable` | yes |  |

## The Cris clients

| Client | Frontier | Filter | Commands |
|---|---|---|---|
| `App` | `{ "Types": [ "*, Auth3.Front.App", "*, Sample.Shared", "*, CK.IO.Actor", "*, CK.IO.UserProfile", "*, CK.IO.Authentication", "*, CK.IO.Authentication.Basic", "*, CK.IO.Authentication.Passkey", "*, CK.IO.Authentication.Weak", "*, CK.IO.User.UserOidc", "*, CK.IO.User.UserPasskey", "*, CK.IO.User.UserPassword" ], "ExcludedTypes": [ "CK.Sample.Front.IFrontInfoQCommand, Auth3.Front.App", "CK.IO.Authentication.IRemoteLoginCallbackCommand, CK.IO.Authentication" ] }` | `Client:App` | `CK.Cris.AmbientValues.IAmbientValuesCollectCommand`, `CK.IO.Actor.IAddMemberToGroupCommand`, `CK.IO.Actor.ICheckUserNameAvailabilityCommand`, `CK.IO.Actor.IClearMemberGroupsCommand`, `CK.IO.Actor.ICreateGroupCommand`, `CK.IO.Actor.ICreateUserCommand`, `CK.IO.Actor.IDestroyGroupCommand`, `CK.IO.Actor.IDestroyUserCommand`, `CK.IO.Actor.IGetUserProfileQCommand`, `CK.IO.Actor.IRemoveAllMembersFromGroupCommand`, `CK.IO.Actor.IRemoveMemberFromGroupCommand`, `CK.IO.Actor.ISetUserNameCommand`, `CK.IO.Actor.ITestBatchCommand`, `CK.IO.Actor.ITestCommand`, `CK.IO.Actor.IUpdateUserCommand`, `CK.IO.Authentication.Basic.IBasicLoginCommand`, `CK.IO.Authentication.IClearImpersonationCommand`, `CK.IO.Authentication.IGetLoginSchemesQCommand`, `CK.IO.Authentication.IImpersonateCommand`, `CK.IO.Authentication.ILogoutSessionCommand`, `CK.IO.Authentication.IRefreshSessionCommand`, `CK.IO.Authentication.IRemoteLoginCallbackCommand`, `CK.IO.Authentication.IStartLoginCommand`, `CK.IO.Authentication.Passkey.IPasskeyLoginCommand`, `CK.IO.Authentication.Passkey.IPasskeyRegistrationCommand`, `CK.IO.Authentication.Passkey.IStartPasskeyLoginCommand`, `CK.IO.Authentication.Passkey.IStartPasskeyRegistrationCommand`, `CK.IO.Authentication.Weak.IWeakLoginCommand`, `CK.IO.User.UserOidc.IGetOidcIdentitiesQCommand`, `CK.IO.User.UserOidc.IUnlinkOidcIdentityCommand`, `CK.IO.User.UserPasskey.IDeletePasskeyCommand`, `CK.IO.User.UserPasskey.IDeleteUserPasskeyCommand`, `CK.IO.User.UserPasskey.IGetPasskeysQCommand`, `CK.IO.User.UserPasskey.IRenamePasskeyCommand`, `CK.IO.User.UserPassword.IAddPasswordCommand`, `CK.IO.User.UserPassword.ICreateOrUpdatePasswordCommand`, `CK.IO.User.UserPassword.IRemovePasswordCommand`, `CK.IO.User.UserPassword.ISetPasswordCommand`, `CK.Sample.Front.IAskLaterQCommand`, `CK.Sample.Front.IGetTopologyQCommand`, `CK.Sample.Front.IHelloCommand`, `CK.Sample.IWhoAmIQCommand` |
| `MiniApp` | `{ "Types": [ "CK.Sample.Front.IFrontInfoQCommand, Auth3.Front.App" ] }` | `Client:MiniApp` | `CK.Cris.AmbientValues.IAmbientValuesCollectCommand`, `CK.Sample.Front.IFrontInfoQCommand` |

## The other root keys

The App owns none of them (no configurable type, no structural key): they are the sections that its host reads.

`Logging`, `CK-Monitoring`
