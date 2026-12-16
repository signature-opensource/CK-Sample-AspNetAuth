<!-- Generated from Worker2.Builder/ckonf.jsonc: do not edit. -->
# The App '$Worker2'

Its run time configuration is `appsettings.json`; this document describes it from its content and its compile time choices.

## The projects

- The App: `../Auth3.Worker2.App`
- The Builder: `../Worker2.Builder`

## The type set

The types of the Model packages that the App project references (its heads and what they bring).

## The configurable types by package

| Package | Configurable types |
|---|---|
| CK.AppIdentity | DevRunningStatus |
| CK.AppIdentity.Abstractions | AppIdentity |
| CK.AppIdentity.AuthCenter.Remote | AuthCenterRemote |
| CK.AppIdentity.Cris | CrisChannel |
| CK.AppIdentity.KeyManagement | KeyManagement |
| CK.AppIdentity.TransportLayer | Transport |
| CK.Cris | Cris |
| CK.Cris.Executor | CrisExecutionHost |

## The singletons

### Singleton `AppIdentity`

Package: `CK.AppIdentity.Abstractions`, type: `CK.AppIdentity.AppIdentityConfiguration`

| Key | Value |
|---|---|
| FullName | `Sample/Auth3/$Worker2/#Dev` |
| DomainName | *(none)* *(default)* |
| PartyName | *(none)* *(default)* |
| EnvironmentName | *(none)* *(default)* |
| Local | `{"PublicUrl":null,"Features":["KeyManagement"]}` |
| Remotes | `{"Auth3":{"FullName":null,"DomainName":null,"PartyName":null,"EnvironmentName":null,"Address":"tcp:127.0.0.1:37300","InstanceCount":null,"Instances":null,"MaxInstanceCount":null,"IsTemplate":false,"Features":["AuthCenterRemote"]}}` |
| Tenants | `{"{Name}":{"FullName":null,"DomainName":"Sample/Auth3/Customers/{Name}","EnvironmentName":null,"Local":{"PublicUrl":null,"Features":[]},"Remotes":{},"InstanceCount":null,"Instances":null,"MaxInstanceCount":5,"IsTemplate":true}}` |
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

## The party '$Worker2'

- Full name: `Sample/Auth3/$Worker2/#Dev`
- Remotes: `$Auth3`

### Feature `KeyManagement`

Package: `CK.AppIdentity.KeyManagement`

## The Cris commands

### The commands

| Command | Exposure | Handler |
|---|---|---|
| `CK.AppIdentity.AuthCenter.Enlistment.ICountersignApprovalCommand` | Internal | `CK.AppIdentity.AuthCenter.Enlistment.AuthCenterApprovalCountersignature.HandleAsync` |
| `CK.AppIdentity.AuthCenter.Enlistment.IGetEnlistmentUrlQCommand` | Internal | `CK.AppIdentity.AuthCenter.Enlistment.AuthCenterPeeringAuthority.Handle` |
| `CK.AppIdentity.AuthCenter.Enlistment.IRegisterEnlistmentTicketCommand` | Internal | `CK.AppIdentity.AuthCenter.Enlistment.AuthCenterEnlistmentTicketHandlers.Handle` |
| `CK.AppIdentity.Cris.IGetAcceptingRemotesQCommand` | Internal | `CK.AppIdentity.Cris.AcceptingRemotesHandler.Handle` |
| `CK.AppIdentity.Cris.IGetKeyEventsQCommand` | Internal | `CK.AppIdentity.Cris.KeyEventsHandler.Handle` |
| `CK.AppIdentity.Cris.IPartyRoutedCommand` | Internal | *not handled* |
| `CK.AppIdentity.Enlistment.IGetHeldEnlistmentQCommand` | Internal | `CK.AppIdentity.Enlistment.EnlistmentItems.HandleAsync` |
| `CK.Cris.AmbientValues.IAmbientValuesCollectCommand` | Public | `CK.Cris.AmbientValues.AmbientValuesService.GetValues` |
| `CK.IO.Actor.IAddMemberToGroupCommand` | Public | *not handled* |
| `CK.IO.Actor.ICheckUserNameAvailabilityCommand` | Public | *not handled* |
| `CK.IO.Actor.IClearMemberGroupsCommand` | Public | *not handled* |
| `CK.IO.Actor.ICreateGroupCommand` | Public | *not handled* |
| `CK.IO.Actor.ICreateUserCommand` | Public | *not handled* |
| `CK.IO.Actor.IDestroyGroupCommand` | Public | *not handled* |
| `CK.IO.Actor.IDestroyUserCommand` | Public | *not handled* |
| `CK.IO.Actor.IGetUserProfileQCommand` | Public | *not handled* |
| `CK.IO.Actor.IRemoveAllMembersFromGroupCommand` | Public | *not handled* |
| `CK.IO.Actor.IRemoveMemberFromGroupCommand` | Public | *not handled* |
| `CK.IO.Actor.ISetUserNameCommand` | Public | *not handled* |
| `CK.IO.Actor.ITestBatchCommand` | Public | *not handled* |
| `CK.IO.Actor.ITestCommand` | Public | *not handled* |
| `CK.IO.Actor.IUpdateUserCommand` | Public | *not handled* |
| `CK.IO.AppIdentity.Enlistment.IApprovePartyCommand` | Public | `CK.AppIdentity.Enlistment.PartyApprovalHandlers.HandleAsync` |
| `CK.IO.AppIdentity.Enlistment.IApprovePendingPartyCommand` | Internal | `CK.AppIdentity.Enlistment.PartyApprovalHandlers.HandleAsync` |
| `CK.IO.AppIdentity.Enlistment.IGetEnlistmentTicketsQCommand` | Public | `CK.AppIdentity.AuthCenter.Enlistment.AuthCenterEnlistmentTicketHandlers.HandleAsync` |
| `CK.IO.AppIdentity.Enlistment.IGetPartyInstancesQCommand` | Public | `CK.AppIdentity.Enlistment.PartyInstanceHandlers.HandleAsync` |
| `CK.IO.AppIdentity.Enlistment.IGetPendingApprovalsQCommand` | Public | `CK.AppIdentity.Enlistment.PartyApprovalHandlers.HandleAsync` |
| `CK.IO.AppIdentity.Enlistment.IOpenEnlistmentTicketCommand` | Public | `CK.AppIdentity.AuthCenter.Enlistment.AuthCenterEnlistmentTicketHandlers.HandleAsync` |
| `CK.IO.AppIdentity.Enlistment.IRemoveHeldPartyInstanceCommand` | Internal | `CK.AppIdentity.Enlistment.PartyInstanceHandlers.HandleAsync` |
| `CK.IO.AppIdentity.Enlistment.IRemovePartyInstanceCommand` | Public | `CK.AppIdentity.Enlistment.PartyInstanceHandlers.HandleAsync` |
| `CK.IO.AppIdentity.Enlistment.IRevokeEnlistmentTicketCommand` | Public | `CK.AppIdentity.AuthCenter.Enlistment.AuthCenterEnlistmentTicketHandlers.HandleAsync` |
| `CK.IO.AppIdentity.Tenants.ICreateTenantInstanceCommand` | Public | `CK.AppIdentity.Tenants.TenantHandlers.HandleAsync` |
| `CK.IO.AppIdentity.Tenants.IGetTenantHostsQCommand` | Public | `CK.AppIdentity.Tenants.TenantHandlers.HandleAsync` |
| `CK.IO.AppIdentity.Tenants.IGetTenantInstancesQCommand` | Public | `CK.AppIdentity.Tenants.TenantHandlers.Handle` |
| `CK.IO.AppIdentity.Tenants.IRemoveTenantInstanceCommand` | Public | `CK.AppIdentity.Tenants.TenantHandlers.HandleAsync` |
| `CK.IO.AppIdentity.Tenants.ISetTenantIndexCommand` | Public | `CK.AppIdentity.Tenants.TenantHandlers.HandleAsync` |
| `CK.IO.AuthCenter.IGetRemoteEncryptionKeyQCommand` | Internal | *not handled* |
| `CK.IO.AuthCenter.IGetSystemListQCommand` | Internal | *not handled* |
| `CK.IO.AuthCenter.IReadmitPartyNameCommand` | Public | *not handled* |
| `CK.IO.AuthCenter.IRevokePartyCommand` | Public | *not handled* |
| `CK.IO.AuthCenter.ISystemListCommand` | Internal | `CK.AppIdentity.AuthCenter.SystemListHandler.HandleAsync` |
| `CK.IO.AuthCenter.IVerifyCallerProofCommand` | Internal | *not handled* |
| `CK.IO.AuthCenter.IVerifyRoutedProofQCommand` | Internal | *not handled* |
| `CK.IO.Authentication.IClearImpersonationCommand` | Public | `CK.Auth.AuthenticationSessionHandlers.HandleAsync` |
| `CK.IO.Authentication.IClearImpersonationOperationCommand` | Internal | *not handled* |
| `CK.IO.Authentication.ICompleteRemoteLoginOperationCommand` | Internal | *not handled* |
| `CK.IO.Authentication.IGetLoginSchemesQCommand` | Public | *not handled* |
| `CK.IO.Authentication.IImpersonateCommand` | Public | `CK.Auth.AuthenticationSessionHandlers.HandleAsync` |
| `CK.IO.Authentication.IImpersonateOperationCommand` | Internal | *not handled* |
| `CK.IO.Authentication.ILogoutSessionCommand` | Public | `CK.Auth.AuthenticationSessionHandlers.HandleAsync` |
| `CK.IO.Authentication.ILogoutSessionOperationCommand` | Internal | *not handled* |
| `CK.IO.Authentication.IOpenSessionOperationCommand` | Internal | *not handled* |
| `CK.IO.Authentication.IRefreshSessionCommand` | Public | `CK.Auth.AuthenticationSessionHandlers.HandleAsync` |
| `CK.IO.Authentication.IRefreshSessionOperationCommand` | Internal | *not handled* |
| `CK.IO.Authentication.IRemoteLoginCallbackCommand` | Public | `CK.Auth.AuthenticationSessionHandlers.HandleAsync` |
| `CK.IO.Authentication.IStartLoginCommand` | Public | `CK.Auth.AuthenticationSessionHandlers.HandleAsync` |
| `CK.IO.Authentication.IStartRemoteLoginOperationCommand` | Internal | *not handled* |
| `CK.IO.Globalization.Commands.IGetAllCulturesQCommand` | Public | *not handled* |
| `CK.IO.Globalization.Commands.IGetCultureHierarchyQCommand` | Public | *not handled* |
| `CK.IO.Globalization.Commands.IGetCultureQCommand` | Public | *not handled* |
| `CK.IO.User.PreferredCulture.ISetUserExtendedCultureCommand` | Public | *not handled* |
| `CK.IO.User.UserBanned.IDestroyUserBannedCommand` | Public | *not handled* |
| `CK.IO.User.UserBanned.ISetUserBannedCommand` | Public | *not handled* |
| `CK.IO.User.UserPassword.IAddPasswordCommand` | Public | *not handled* |
| `CK.IO.User.UserPassword.ICreateOrUpdatePasswordCommand` | Public | *not handled* |
| `CK.IO.User.UserPassword.IRemovePasswordCommand` | Public | *not handled* |
| `CK.IO.User.UserPassword.ISetPasswordCommand` | Public | *not handled* |
| `CK.IO.UserManagement.ICompleteRegistrationCommand` | Public | *not handled* |
| `CK.IO.UserManagement.ICreateInvitationCommand` | Public | *not handled* |
| `CK.IO.UserManagement.ICreateWorkspaceUserCommand` | Public | *not handled* |
| `CK.IO.UserManagement.IDeactivateInvitationsCommand` | Public | *not handled* |
| `CK.IO.UserManagement.IDestroyInvitationsCommand` | Public | *not handled* |
| `CK.IO.UserManagement.IEditWorkspaceUserCommand` | Public | *not handled* |
| `CK.IO.UserManagement.IForceResetUserPasswordCommand` | Public | *not handled* |
| `CK.IO.UserManagement.IGetPlatformPendingInvitationsQCommand` | Public | *not handled* |
| `CK.IO.UserManagement.IGetPlatformUsersQCommand` | Public | *not handled* |
| `CK.IO.UserManagement.IGetUserCreationDataQCommand` | Public | *not handled* |
| `CK.IO.UserManagement.IGetWorkspaceInvitationDataQCommand` | Public | *not handled* |
| `CK.IO.UserManagement.IGetWorkspacePendingInvitationsQCommand` | Public | *not handled* |
| `CK.IO.UserManagement.IGetWorkspaceUserEditDataQCommand` | Public | *not handled* |
| `CK.IO.UserManagement.IGetWorkspaceUsersQCommand` | Public | *not handled* |
| `CK.IO.UserManagement.IResendInvitationsCommand` | Public | *not handled* |
| `CK.IO.UserManagement.IValidateInvitationTokenCommand` | Public | *not handled* |
| `CK.IO.UserProfile.Workspace.ISetPreferredWorkspaceIdCommand` | Public | *not handled* |
| `CK.IO.Workspace.ICreateWorkspaceCommand` | Public | *not handled* |
| `CK.IO.Workspace.IDestroyWorkspaceCommand` | Public | *not handled* |
| `CK.IO.Workspace.IPlugWorkspaceCommand` | Public | *not handled* |
| `CK.IO.Workspace.IRenameWorkspaceCommand` | Public | *not handled* |
| `CK.IO.Workspace.IUnplugWorkspaceCommand` | Public | *not handled* |
| `CK.Sample.IWhoAmIQCommand` | Public | `CK.Sample.WhoAmIHandler.Handle` |

### The events

*(none)*

## The Cris channels

### The frontiers

| Frontier | Accepted from inside the System | Accepted from outside |
|---|---|---|
| `AllExchangeable` | `CK.AppIdentity.AuthCenter.Enlistment.ICountersignApprovalCommand`, `CK.AppIdentity.AuthCenter.Enlistment.IGetEnlistmentUrlQCommand`, `CK.AppIdentity.AuthCenter.Enlistment.IRegisterEnlistmentTicketCommand`, `CK.AppIdentity.Cris.IGetAcceptingRemotesQCommand`, `CK.AppIdentity.Cris.IGetKeyEventsQCommand`, `CK.AppIdentity.Cris.IPartyRoutedCommand`, `CK.AppIdentity.Enlistment.IGetHeldEnlistmentQCommand`, `CK.Cris.AmbientValues.IAmbientValuesCollectCommand`, `CK.IO.AppIdentity.Enlistment.IApprovePartyCommand`, `CK.IO.AppIdentity.Enlistment.IApprovePendingPartyCommand`, `CK.IO.AppIdentity.Enlistment.IGetEnlistmentTicketsQCommand`, `CK.IO.AppIdentity.Enlistment.IGetPartyInstancesQCommand`, `CK.IO.AppIdentity.Enlistment.IGetPendingApprovalsQCommand`, `CK.IO.AppIdentity.Enlistment.IOpenEnlistmentTicketCommand`, `CK.IO.AppIdentity.Enlistment.IRemoveHeldPartyInstanceCommand`, `CK.IO.AppIdentity.Enlistment.IRemovePartyInstanceCommand`, `CK.IO.AppIdentity.Enlistment.IRevokeEnlistmentTicketCommand`, `CK.IO.AppIdentity.Tenants.ICreateTenantInstanceCommand`, `CK.IO.AppIdentity.Tenants.IGetTenantHostsQCommand`, `CK.IO.AppIdentity.Tenants.IGetTenantInstancesQCommand`, `CK.IO.AppIdentity.Tenants.IRemoveTenantInstanceCommand`, `CK.IO.AppIdentity.Tenants.ISetTenantIndexCommand`, `CK.IO.AuthCenter.ISystemListCommand`, `CK.IO.Authentication.IClearImpersonationCommand`, `CK.IO.Authentication.IImpersonateCommand`, `CK.IO.Authentication.ILogoutSessionCommand`, `CK.IO.Authentication.IRefreshSessionCommand`, `CK.IO.Authentication.IRemoteLoginCallbackCommand`, `CK.IO.Authentication.IStartLoginCommand`, `CK.Sample.IWhoAmIQCommand` | `CK.Cris.AmbientValues.IAmbientValuesCollectCommand`, `CK.IO.AppIdentity.Enlistment.IApprovePartyCommand`, `CK.IO.AppIdentity.Enlistment.IGetEnlistmentTicketsQCommand`, `CK.IO.AppIdentity.Enlistment.IGetPartyInstancesQCommand`, `CK.IO.AppIdentity.Enlistment.IGetPendingApprovalsQCommand`, `CK.IO.AppIdentity.Enlistment.IOpenEnlistmentTicketCommand`, `CK.IO.AppIdentity.Enlistment.IRemovePartyInstanceCommand`, `CK.IO.AppIdentity.Enlistment.IRevokeEnlistmentTicketCommand`, `CK.IO.AppIdentity.Tenants.ICreateTenantInstanceCommand`, `CK.IO.AppIdentity.Tenants.IGetTenantHostsQCommand`, `CK.IO.AppIdentity.Tenants.IGetTenantInstancesQCommand`, `CK.IO.AppIdentity.Tenants.IRemoveTenantInstanceCommand`, `CK.IO.AppIdentity.Tenants.ISetTenantIndexCommand`, `CK.IO.Authentication.IClearImpersonationCommand`, `CK.IO.Authentication.IImpersonateCommand`, `CK.IO.Authentication.ILogoutSessionCommand`, `CK.IO.Authentication.IRefreshSessionCommand`, `CK.IO.Authentication.IRemoteLoginCallbackCommand`, `CK.IO.Authentication.IStartLoginCommand`, `CK.Sample.IWhoAmIQCommand` |

### The remotes

| Remote | Frontier | Inside the System | Named but refused |
|---|---|---|---|
| `AppIdentity:Remotes:Auth3` | `AllExchangeable` | yes |  |

## The other root keys

The App owns none of them (no configurable type, no structural key): they are the sections that its host reads.

`Logging`, `CK-Monitoring`
