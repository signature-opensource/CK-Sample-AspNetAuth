<!-- Generated from Admin.Builder/ckonf.jsonc: do not edit. -->
# The App '$Admin'

Its run time configuration is `appsettings.json`; this document describes it from its content and its compile time choices.

## The projects

- The App: `../Auth3.Admin.App`
- The Builder: `../Admin.Builder`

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
| FullName | `Sample/Auth3/$Admin/#Dev` |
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
| Frontiers | *(none)* *(default)* |

### Singleton `CrisExecutionHost`

Package: `CK.Cris.Executor`, type: `CK.Cris.CrisExecutionHostConfiguration`

| Key | Value |
|---|---|
| ParallelRunnerCount | `1` *(default)* |

## The party '$Admin'

- Full name: `Sample/Auth3/$Admin/#Dev`
- Remotes: `$Auth3`

### Feature `HttpEndpoint`

Package: `CK.AppIdentity.HttpEndpoint`

### Feature `PartyClient`

Package: `CK.AppIdentity.PartyClient`

## The client 'App' of '$Admin'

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
| DevServerPort | `4300` |

### Client feature `Hosting`

Package: `CK.TS.AspNet.Clients`

### Client feature `Cris`

Package: `CK.Cris.AspNet`

Build time:

| Key | Value |
|---|---|
| Frontier | `{"Types":["*, CK.IO.Actor","*, CK.IO.UserProfile","*, CK.IO.AppIdentity.Enlistment","*, CK.IO.AppIdentity.Tenants","*, CK.IO.Authentication","*, CK.IO.Authentication.Basic","*, CK.IO.DynamicConfiguration","*, CK.IO.User.PreferredCulture","*, CK.IO.User.UserBanned","*, CK.IO.User.UserPassword","*, CK.IO.UserManagement","*, CK.IO.UserManagement.UserInvitation","*, CK.IO.UserProfile.UserPassword.Lost","*, CK.IO.UserProfile.Workspace","CK.Core.GrantLevel, CK.Core"],"ExcludedTypes":["CK.IO.Authentication.IRemoteLoginCallbackCommand, CK.IO.Authentication"]}` |

## The Cris commands

### The commands

| Command | Exposure | Handler | Route |
|---|---|---|---|
| `CK.AppIdentity.AuthCenter.Enlistment.ICountersignApprovalCommand` | Internal | `CK.AppIdentity.AuthCenter.Enlistment.AuthCenterApprovalCountersignature.HandleAsync` | `/.cris` |
| `CK.AppIdentity.AuthCenter.Enlistment.IGetEnlistmentUrlQCommand` | Internal | `CK.AppIdentity.AuthCenter.Enlistment.AuthCenterPeeringAuthority.Handle` | `/.cris` |
| `CK.AppIdentity.AuthCenter.Enlistment.IRegisterEnlistmentTicketCommand` | Internal | `CK.AppIdentity.AuthCenter.Enlistment.AuthCenterEnlistmentTicketHandlers.Handle` | `/.cris` |
| `CK.AppIdentity.Cris.IGetAcceptingRemotesQCommand` | Internal | `CK.AppIdentity.Cris.AcceptingRemotesHandler.Handle` | `/.cris` |
| `CK.AppIdentity.Cris.IGetKeyEventsQCommand` | Internal | `CK.AppIdentity.Cris.KeyEventsHandler.Handle` | `/.cris` |
| `CK.AppIdentity.Cris.IPartyRoutedCommand` | Internal | *not handled* | `/.cris` |
| `CK.AppIdentity.Enlistment.IGetHeldEnlistmentQCommand` | Internal | `CK.AppIdentity.Enlistment.EnlistmentItems.HandleAsync` | `/.cris` |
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
| `CK.IO.AppIdentity.Enlistment.IApprovePartyCommand` | Public | `CK.AppIdentity.Enlistment.PartyApprovalHandlers.HandleAsync` | `/.cris` |
| `CK.IO.AppIdentity.Enlistment.IApprovePendingPartyCommand` | Internal | `CK.AppIdentity.Enlistment.PartyApprovalHandlers.HandleAsync` | `/.cris` |
| `CK.IO.AppIdentity.Enlistment.IGetEnlistmentTicketsQCommand` | Public | `CK.AppIdentity.AuthCenter.Enlistment.AuthCenterEnlistmentTicketHandlers.HandleAsync` | `/.cris` |
| `CK.IO.AppIdentity.Enlistment.IGetPartyInstancesQCommand` | Public | `CK.AppIdentity.Enlistment.PartyInstanceHandlers.HandleAsync` | `/.cris` |
| `CK.IO.AppIdentity.Enlistment.IGetPendingApprovalsQCommand` | Public | `CK.AppIdentity.Enlistment.PartyApprovalHandlers.HandleAsync` | `/.cris` |
| `CK.IO.AppIdentity.Enlistment.IOpenEnlistmentTicketCommand` | Public | `CK.AppIdentity.AuthCenter.Enlistment.AuthCenterEnlistmentTicketHandlers.HandleAsync` | `/.cris` |
| `CK.IO.AppIdentity.Enlistment.IRemoveHeldPartyInstanceCommand` | Internal | `CK.AppIdentity.Enlistment.PartyInstanceHandlers.HandleAsync` | `/.cris` |
| `CK.IO.AppIdentity.Enlistment.IRemovePartyInstanceCommand` | Public | `CK.AppIdentity.Enlistment.PartyInstanceHandlers.HandleAsync` | `/.cris` |
| `CK.IO.AppIdentity.Enlistment.IRevokeEnlistmentTicketCommand` | Public | `CK.AppIdentity.AuthCenter.Enlistment.AuthCenterEnlistmentTicketHandlers.HandleAsync` | `/.cris` |
| `CK.IO.AppIdentity.Tenants.ICreateTenantInstanceCommand` | Public | `CK.AppIdentity.Tenants.TenantHandlers.HandleAsync` | `/.cris` |
| `CK.IO.AppIdentity.Tenants.IGetTenantHostsQCommand` | Public | `CK.AppIdentity.Tenants.TenantHandlers.HandleAsync` | `/.cris` |
| `CK.IO.AppIdentity.Tenants.IGetTenantInstancesQCommand` | Public | `CK.AppIdentity.Tenants.TenantHandlers.Handle` | `/.cris` |
| `CK.IO.AppIdentity.Tenants.IRemoveTenantInstanceCommand` | Public | `CK.AppIdentity.Tenants.TenantHandlers.HandleAsync` | `/.cris` |
| `CK.IO.AppIdentity.Tenants.ISetTenantIndexCommand` | Public | `CK.AppIdentity.Tenants.TenantHandlers.HandleAsync` | `/.cris` |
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
| `CK.IO.DynamicConfiguration.IConfigurePropertyCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.DynamicConfiguration.IGetRunPropertiesQCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.Globalization.Commands.IGetAllCulturesQCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.Globalization.Commands.IGetCultureHierarchyQCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.Globalization.Commands.IGetCultureQCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.User.PreferredCulture.ISetUserExtendedCultureCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.User.UserBanned.IDestroyUserBannedCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.User.UserBanned.ISetUserBannedCommand` | Public | *not handled* | `/.cris` |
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
| `CK.IO.UserProfile.UserPassword.Lost.IRecoverPasswordCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.UserProfile.UserPassword.Lost.ISendForgotPasswordEmailCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.UserProfile.Workspace.ISetPreferredWorkspaceIdCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.Workspace.ICreateWorkspaceCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.Workspace.IDestroyWorkspaceCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.Workspace.IPlugWorkspaceCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.Workspace.IRenameWorkspaceCommand` | Public | *not handled* | `/.cris` |
| `CK.IO.Workspace.IUnplugWorkspaceCommand` | Public | *not handled* | `/.cris` |
| `CK.Sample.IWhoAmIQCommand` | Public | `CK.Sample.WhoAmIHandler.Handle` | `/.cris` |

### The events

*(none)*

## The Cris channels

### The frontiers

| Frontier | Accepted from inside the System | Accepted from outside |
|---|---|---|
| `AllExchangeable` | `CK.AppIdentity.AuthCenter.Enlistment.ICountersignApprovalCommand`, `CK.AppIdentity.AuthCenter.Enlistment.IGetEnlistmentUrlQCommand`, `CK.AppIdentity.AuthCenter.Enlistment.IRegisterEnlistmentTicketCommand`, `CK.AppIdentity.Cris.IGetAcceptingRemotesQCommand`, `CK.AppIdentity.Cris.IGetKeyEventsQCommand`, `CK.AppIdentity.Cris.IPartyRoutedCommand`, `CK.AppIdentity.Enlistment.IGetHeldEnlistmentQCommand`, `CK.Cris.AmbientValues.IAmbientValuesCollectCommand`, `CK.IO.AppIdentity.Enlistment.IApprovePartyCommand`, `CK.IO.AppIdentity.Enlistment.IApprovePendingPartyCommand`, `CK.IO.AppIdentity.Enlistment.IGetEnlistmentTicketsQCommand`, `CK.IO.AppIdentity.Enlistment.IGetPartyInstancesQCommand`, `CK.IO.AppIdentity.Enlistment.IGetPendingApprovalsQCommand`, `CK.IO.AppIdentity.Enlistment.IOpenEnlistmentTicketCommand`, `CK.IO.AppIdentity.Enlistment.IRemoveHeldPartyInstanceCommand`, `CK.IO.AppIdentity.Enlistment.IRemovePartyInstanceCommand`, `CK.IO.AppIdentity.Enlistment.IRevokeEnlistmentTicketCommand`, `CK.IO.AppIdentity.Tenants.ICreateTenantInstanceCommand`, `CK.IO.AppIdentity.Tenants.IGetTenantHostsQCommand`, `CK.IO.AppIdentity.Tenants.IGetTenantInstancesQCommand`, `CK.IO.AppIdentity.Tenants.IRemoveTenantInstanceCommand`, `CK.IO.AppIdentity.Tenants.ISetTenantIndexCommand`, `CK.IO.AuthCenter.ISystemListCommand`, `CK.IO.Authentication.Basic.IBasicLoginCommand`, `CK.IO.Authentication.IClearImpersonationCommand`, `CK.IO.Authentication.IImpersonateCommand`, `CK.IO.Authentication.ILogoutSessionCommand`, `CK.IO.Authentication.IRefreshSessionCommand`, `CK.IO.Authentication.IRemoteLoginCallbackCommand`, `CK.IO.Authentication.IStartLoginCommand`, `CK.Sample.IWhoAmIQCommand` | `CK.Cris.AmbientValues.IAmbientValuesCollectCommand`, `CK.IO.AppIdentity.Enlistment.IApprovePartyCommand`, `CK.IO.AppIdentity.Enlistment.IGetEnlistmentTicketsQCommand`, `CK.IO.AppIdentity.Enlistment.IGetPartyInstancesQCommand`, `CK.IO.AppIdentity.Enlistment.IGetPendingApprovalsQCommand`, `CK.IO.AppIdentity.Enlistment.IOpenEnlistmentTicketCommand`, `CK.IO.AppIdentity.Enlistment.IRemovePartyInstanceCommand`, `CK.IO.AppIdentity.Enlistment.IRevokeEnlistmentTicketCommand`, `CK.IO.AppIdentity.Tenants.ICreateTenantInstanceCommand`, `CK.IO.AppIdentity.Tenants.IGetTenantHostsQCommand`, `CK.IO.AppIdentity.Tenants.IGetTenantInstancesQCommand`, `CK.IO.AppIdentity.Tenants.IRemoveTenantInstanceCommand`, `CK.IO.AppIdentity.Tenants.ISetTenantIndexCommand`, `CK.IO.Authentication.Basic.IBasicLoginCommand`, `CK.IO.Authentication.IClearImpersonationCommand`, `CK.IO.Authentication.IImpersonateCommand`, `CK.IO.Authentication.ILogoutSessionCommand`, `CK.IO.Authentication.IRefreshSessionCommand`, `CK.IO.Authentication.IRemoteLoginCallbackCommand`, `CK.IO.Authentication.IStartLoginCommand`, `CK.Sample.IWhoAmIQCommand` |

### The remotes

| Remote | Frontier | Inside the System | Named but refused |
|---|---|---|---|
| `AppIdentity:Remotes:Auth3` | `AllExchangeable` | yes |  |

## The Cris clients

| Client | Frontier | Filter | Commands |
|---|---|---|---|
| `App` | `{ "Types": ["*, CK.IO.Actor", "*, CK.IO.UserProfile", "*, CK.IO.AppIdentity.Enlistment", "*, CK.IO.AppIdentity.Tenants", "*, CK.IO.Authentication", "*, CK.IO.Authentication.Basic", "*, CK.IO.DynamicConfiguration", "*, CK.IO.User.PreferredCulture", "*, CK.IO.User.UserBanned", "*, CK.IO.User.UserPassword", "*, CK.IO.UserManagement", "*, CK.IO.UserManagement.UserInvitation", "*, CK.IO.UserProfile.UserPassword.Lost", "*, CK.IO.UserProfile.Workspace", "CK.Core.GrantLevel, CK.Core"], "ExcludedTypes": ["CK.IO.Authentication.IRemoteLoginCallbackCommand, CK.IO.Authentication"] }` | `Client:App` | `CK.Cris.AmbientValues.IAmbientValuesCollectCommand`, `CK.IO.Actor.IAddMemberToGroupCommand`, `CK.IO.Actor.ICheckUserNameAvailabilityCommand`, `CK.IO.Actor.IClearMemberGroupsCommand`, `CK.IO.Actor.ICreateGroupCommand`, `CK.IO.Actor.ICreateUserCommand`, `CK.IO.Actor.IDestroyGroupCommand`, `CK.IO.Actor.IDestroyUserCommand`, `CK.IO.Actor.IGetUserProfileQCommand`, `CK.IO.Actor.IRemoveAllMembersFromGroupCommand`, `CK.IO.Actor.IRemoveMemberFromGroupCommand`, `CK.IO.Actor.ISetUserNameCommand`, `CK.IO.Actor.ITestBatchCommand`, `CK.IO.Actor.ITestCommand`, `CK.IO.Actor.IUpdateUserCommand`, `CK.IO.AppIdentity.Enlistment.IApprovePartyCommand`, `CK.IO.AppIdentity.Enlistment.IGetEnlistmentTicketsQCommand`, `CK.IO.AppIdentity.Enlistment.IGetPartyInstancesQCommand`, `CK.IO.AppIdentity.Enlistment.IGetPendingApprovalsQCommand`, `CK.IO.AppIdentity.Enlistment.IOpenEnlistmentTicketCommand`, `CK.IO.AppIdentity.Enlistment.IRemovePartyInstanceCommand`, `CK.IO.AppIdentity.Enlistment.IRevokeEnlistmentTicketCommand`, `CK.IO.AppIdentity.Tenants.ICreateTenantInstanceCommand`, `CK.IO.AppIdentity.Tenants.IGetTenantHostsQCommand`, `CK.IO.AppIdentity.Tenants.IGetTenantInstancesQCommand`, `CK.IO.AppIdentity.Tenants.IRemoveTenantInstanceCommand`, `CK.IO.AppIdentity.Tenants.ISetTenantIndexCommand`, `CK.IO.Authentication.Basic.IBasicLoginCommand`, `CK.IO.Authentication.IClearImpersonationCommand`, `CK.IO.Authentication.IGetLoginSchemesQCommand`, `CK.IO.Authentication.IImpersonateCommand`, `CK.IO.Authentication.ILogoutSessionCommand`, `CK.IO.Authentication.IRefreshSessionCommand`, `CK.IO.Authentication.IRemoteLoginCallbackCommand`, `CK.IO.Authentication.IStartLoginCommand`, `CK.IO.DynamicConfiguration.IConfigurePropertyCommand`, `CK.IO.DynamicConfiguration.IGetRunPropertiesQCommand`, `CK.IO.User.PreferredCulture.ISetUserExtendedCultureCommand`, `CK.IO.User.UserBanned.IDestroyUserBannedCommand`, `CK.IO.User.UserBanned.ISetUserBannedCommand`, `CK.IO.User.UserPassword.IAddPasswordCommand`, `CK.IO.User.UserPassword.ICreateOrUpdatePasswordCommand`, `CK.IO.User.UserPassword.IRemovePasswordCommand`, `CK.IO.User.UserPassword.ISetPasswordCommand`, `CK.IO.UserManagement.ICompleteRegistrationCommand`, `CK.IO.UserManagement.ICreateInvitationCommand`, `CK.IO.UserManagement.ICreateWorkspaceUserCommand`, `CK.IO.UserManagement.IDeactivateInvitationsCommand`, `CK.IO.UserManagement.IDestroyInvitationsCommand`, `CK.IO.UserManagement.IEditWorkspaceUserCommand`, `CK.IO.UserManagement.IForceResetUserPasswordCommand`, `CK.IO.UserManagement.IGetPlatformPendingInvitationsQCommand`, `CK.IO.UserManagement.IGetPlatformUsersQCommand`, `CK.IO.UserManagement.IGetUserCreationDataQCommand`, `CK.IO.UserManagement.IGetWorkspaceInvitationDataQCommand`, `CK.IO.UserManagement.IGetWorkspacePendingInvitationsQCommand`, `CK.IO.UserManagement.IGetWorkspaceUserEditDataQCommand`, `CK.IO.UserManagement.IGetWorkspaceUsersQCommand`, `CK.IO.UserManagement.IResendInvitationsCommand`, `CK.IO.UserManagement.IValidateInvitationTokenCommand`, `CK.IO.UserProfile.UserPassword.Lost.IRecoverPasswordCommand`, `CK.IO.UserProfile.UserPassword.Lost.ISendForgotPasswordEmailCommand`, `CK.IO.UserProfile.Workspace.ISetPreferredWorkspaceIdCommand` |

## The other root keys

The App owns none of them (no configurable type, no structural key): they are the sections that its host reads.

`Logging`, `CK-Monitoring`
