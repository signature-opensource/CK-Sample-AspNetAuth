<!-- Generated from Auth3.Builder/ckonf.jsonc: do not edit. -->
# The App '$Auth3'

Its run time configuration is `appsettings.json`; this document describes it from its content and its compile time choices.

## The projects

- The App: `../Auth3.Auth3.App`
- The Builder: `../Auth3.Builder`

## The type set

The types of the Model packages that the App project references (its heads and what they bring).

## The configurable types by package

| Package | Configurable types |
|---|---|
| Auth3.Auth3.App | Demo |
| CK.AppIdentity | DevRunningStatus |
| CK.AppIdentity.Abstractions | AppIdentity |
| CK.AppIdentity.AuthCenter.Local | AuthCenter |
| CK.AppIdentity.AuthCenter.Oidc | Oidc |
| CK.AppIdentity.AuthCenter.Passkey | Passkey |
| CK.AppIdentity.AuthCenter.Password | Password |
| CK.AppIdentity.AuthCenter.Remote | AuthCenterRemote |
| CK.AppIdentity.AuthCenter.Weak | Weak |
| CK.AppIdentity.Cris | CrisChannel |
| CK.AppIdentity.KeyManagement | KeyManagement |
| CK.AppIdentity.TransportLayer | Transport |
| CK.Cris | Cris |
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
| DefaultDatabaseConnectionString | `$SECRET:Auth3:Database` (with a development default) |
| Databases | *(contains secrets)* *(default)* |
| GlobalResolution | `false` *(default)* |
| IgnoreMissingDependencyIsError | `false` *(default)* |

## The singletons

### Singleton `AppIdentity`

Package: `CK.AppIdentity.Abstractions`, type: `CK.AppIdentity.AppIdentityConfiguration`

| Key | Value |
|---|---|
| FullName | `Sample/Auth3/$Auth3/#Dev` |
| DomainName | *(none)* *(default)* |
| PartyName | *(none)* *(default)* |
| EnvironmentName | *(none)* *(default)* |
| Local | `{"PublicUrl":null,"Features":["AuthCenter","MailSender"]}` |
| Remotes | `{"Front":{"FullName":null,"DomainName":null,"PartyName":null,"EnvironmentName":null,"Address":null,"InstanceCount":null,"Instances":null,"MaxInstanceCount":null,"IsTemplate":false,"Features":["AuthCenterRemote","KeyManagement"]},"Admin":{"FullName":null,"DomainName":null,"PartyName":null,"EnvironmentName":null,"Address":null,"InstanceCount":null,"Instances":null,"MaxInstanceCount":null,"IsTemplate":false,"Features":["AuthCenterRemote","KeyManagement"]},"Worker-{Name}":{"FullName":null,"DomainName":null,"PartyName":null,"EnvironmentName":null,"Address":null,"InstanceCount":2,"Instances":null,"MaxInstanceCount":4,"IsTemplate":true,"Features":["KeyManagement"]},"Worker2":{"FullName":null,"DomainName":null,"PartyName":null,"EnvironmentName":null,"Address":null,"InstanceCount":null,"Instances":null,"MaxInstanceCount":null,"IsTemplate":false,"Features":["KeyManagement"]}}` |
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
| ParallelRunnerCount | `2` |

### Singleton `Demo`

Package: `Auth3.Auth3.App`, type: `CK.Sample.Auth3.DemoConfiguration`

| Key | Value |
|---|---|
| AlbertPassword | `$SECRET:Demo:AlbertPassword` (with a development default) |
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
| `CK.IO.Actor.IAddMemberToGroupCommand` | Public | `CK.DB.Zone.GroupTable.AddMemberAsync` |
| `CK.IO.Actor.ICheckUserNameAvailabilityCommand` | Public | `CK.UserManagement.UserTable.CheckUserNameAvailabilityAsync` |
| `CK.IO.Actor.IClearMemberGroupsCommand` | Public | `CK.UserManagement.UserTable.RemoveFromAllGroupsAsync` |
| `CK.IO.Actor.ICreateGroupCommand` | Public | `CK.DB.Zone.GroupTable.CreateGroupAsync` |
| `CK.IO.Actor.ICreateUserCommand` | Public | `CK.UserManagement.UserTable.CreateUserAsync` |
| `CK.IO.Actor.IDestroyGroupCommand` | Public | `CK.DB.Zone.GroupTable.DestroyGroupAsync` |
| `CK.IO.Actor.IDestroyUserCommand` | Public | `CK.UserManagement.UserTable.DestroyUserAsync` |
| `CK.IO.Actor.IGetUserProfileQCommand` | Public | `CK.Sample.Auth3.User.GetUserProfileCommandHandler.GetUserProfileAsync` |
| `CK.IO.Actor.IRemoveAllMembersFromGroupCommand` | Public | `CK.DB.Zone.GroupTable.RemoveAllMembersAsync` |
| `CK.IO.Actor.IRemoveMemberFromGroupCommand` | Public | `CK.DB.Zone.GroupTable.RemoveMemberAsync` |
| `CK.IO.Actor.ISetUserNameCommand` | Public | `CK.UserManagement.UserTable.UserNameSetAsync` |
| `CK.IO.Actor.ITestBatchCommand` | Public | *not handled* |
| `CK.IO.Actor.ITestCommand` | Public | *not handled* |
| `CK.IO.Actor.IUpdateUserCommand` | Public | `CK.UserProfile.UpdateUserCommandHandler.UpdateUserAsync` |
| `CK.IO.AppIdentity.Enlistment.IApprovePartyCommand` | Public | `CK.AppIdentity.Enlistment.PartyApprovalHandlers.HandleAsync` |
| `CK.IO.AppIdentity.Enlistment.IApprovePendingPartyCommand` | Internal | `CK.AppIdentity.Enlistment.PartyApprovalHandlers.HandleAsync` |
| `CK.IO.AppIdentity.Enlistment.IGetEnlistmentTicketsQCommand` | Public | `CK.AppIdentity.AuthCenter.Enlistment.AuthCenterEnlistmentTicketHandlers.HandleAsync` |
| `CK.IO.AppIdentity.Enlistment.IGetPartyInstancesQCommand` | Public | `CK.AppIdentity.Enlistment.PartyInstanceHandlers.HandleAsync` |
| `CK.IO.AppIdentity.Enlistment.IGetPendingApprovalsQCommand` | Public | `CK.AppIdentity.Enlistment.PartyApprovalHandlers.HandleAsync` |
| `CK.IO.AppIdentity.Enlistment.IOpenEnlistmentTicketCommand` | Public | `CK.AppIdentity.AuthCenter.Enlistment.AuthCenterEnlistmentTicketHandlers.HandleAsync` |
| `CK.IO.AppIdentity.Enlistment.IRemoveHeldPartyInstanceCommand` | Internal | `CK.AppIdentity.Enlistment.PartyInstanceHandlers.HandleAsync` |
| `CK.IO.AppIdentity.Enlistment.IRemovePartyInstanceCommand` | Public | `CK.AppIdentity.Enlistment.PartyInstanceHandlers.HandleAsync` |
| `CK.IO.AppIdentity.Enlistment.IRevokeEnlistmentTicketCommand` | Public | `CK.AppIdentity.AuthCenter.Enlistment.AuthCenterEnlistmentTicketHandlers.HandleAsync` |
| `CK.IO.AuthCenter.IGetRemoteEncryptionKeyQCommand` | Internal | `CK.AppIdentity.AuthCenter.PartyEncryptionKeyDirectoryHandler.HandleAsync` |
| `CK.IO.AuthCenter.IGetSystemListQCommand` | Internal | `CK.AppIdentity.AuthCenter.RevokePartyHandler.Handle` |
| `CK.IO.AuthCenter.IReadmitPartyNameCommand` | Public | `CK.AppIdentity.AuthCenter.RevokePartyHandler.HandleAsync` |
| `CK.IO.AuthCenter.IRevokePartyCommand` | Public | `CK.AppIdentity.AuthCenter.RevokePartyHandler.HandleAsync` |
| `CK.IO.AuthCenter.ISystemListCommand` | Internal | `CK.AppIdentity.AuthCenter.SystemListHandler.HandleAsync` |
| `CK.IO.AuthCenter.IVerifyCallerProofCommand` | Internal | `CK.AppIdentity.AuthCenter.VerifyCallerProofHandler.HandleAsync` |
| `CK.IO.AuthCenter.IVerifyRoutedProofQCommand` | Internal | `CK.AppIdentity.AuthCenter.VerifyRoutedProofHandler.HandleAsync` |
| `CK.IO.Authentication.Basic.IBasicLoginCommand` | Public | *not handled* |
| `CK.IO.Authentication.IClearImpersonationCommand` | Public | `CK.Auth.AuthenticationSessionHandlers.HandleAsync` |
| `CK.IO.Authentication.IClearImpersonationOperationCommand` | Internal | `CK.AppIdentity.AuthCenter.AuthCenterOperationHandlers.HandleAsync` |
| `CK.IO.Authentication.ICompleteRemoteLoginOperationCommand` | Internal | `CK.AppIdentity.AuthCenter.AuthCenterOperationHandlers.HandleAsync` |
| `CK.IO.Authentication.IGetLoginSchemesQCommand` | Public | `CK.AppIdentity.AuthCenter.AuthCenterCommandHandlers.Handle` |
| `CK.IO.Authentication.IImpersonateCommand` | Public | `CK.Auth.AuthenticationSessionHandlers.HandleAsync` |
| `CK.IO.Authentication.IImpersonateOperationCommand` | Internal | `CK.AppIdentity.AuthCenter.AuthCenterOperationHandlers.HandleAsync` |
| `CK.IO.Authentication.ILogoutSessionCommand` | Public | `CK.Auth.AuthenticationSessionHandlers.HandleAsync` |
| `CK.IO.Authentication.ILogoutSessionOperationCommand` | Internal | `CK.AppIdentity.AuthCenter.AuthCenterOperationHandlers.HandleAsync` |
| `CK.IO.Authentication.IOpenSessionOperationCommand` | Internal | `CK.AppIdentity.AuthCenter.AuthCenterOperationHandlers.HandleAsync` |
| `CK.IO.Authentication.IRefreshSessionCommand` | Public | `CK.Auth.AuthenticationSessionHandlers.HandleAsync` |
| `CK.IO.Authentication.IRefreshSessionOperationCommand` | Internal | `CK.AppIdentity.AuthCenter.AuthCenterOperationHandlers.HandleAsync` |
| `CK.IO.Authentication.IRemoteLoginCallbackCommand` | Public | `CK.Auth.AuthenticationSessionHandlers.HandleAsync` |
| `CK.IO.Authentication.IStartLoginCommand` | Public | `CK.Auth.AuthenticationSessionHandlers.HandleAsync` |
| `CK.IO.Authentication.IStartRemoteLoginOperationCommand` | Internal | `CK.AppIdentity.AuthCenter.AuthCenterOperationHandlers.HandleAsync` |
| `CK.IO.Authentication.Passkey.IFinishPasskeyLoginOperationCommand` | Internal | `CK.AppIdentity.AuthCenter.Passkey.AuthCenterPasskeyHandlers.HandleAsync` |
| `CK.IO.Authentication.Passkey.IFinishPasskeyRegistrationOperationCommand` | Internal | `CK.AppIdentity.AuthCenter.Passkey.AuthCenterPasskeyHandlers.HandleAsync` |
| `CK.IO.Authentication.Passkey.IPasskeyLoginCommand` | Public | *not handled* |
| `CK.IO.Authentication.Passkey.IPasskeyRegistrationCommand` | Public | *not handled* |
| `CK.IO.Authentication.Passkey.IStartPasskeyLoginCommand` | Public | *not handled* |
| `CK.IO.Authentication.Passkey.IStartPasskeyLoginOperationCommand` | Internal | `CK.AppIdentity.AuthCenter.Passkey.AuthCenterPasskeyHandlers.Handle` |
| `CK.IO.Authentication.Passkey.IStartPasskeyRegistrationCommand` | Public | *not handled* |
| `CK.IO.Authentication.Passkey.IStartPasskeyRegistrationOperationCommand` | Internal | `CK.AppIdentity.AuthCenter.Passkey.AuthCenterPasskeyHandlers.HandleAsync` |
| `CK.IO.Authentication.Weak.IWeakLoginCommand` | Public | *not handled* |
| `CK.IO.DynamicConfiguration.IConfigurePropertyCommand` | Public | `CK.Cris.DynamicConfiguration.DynamicConfigurationHandlers.Handle` |
| `CK.IO.DynamicConfiguration.IGetRunPropertiesQCommand` | Public | `CK.Cris.DynamicConfiguration.DynamicConfigurationHandlers.Handle` |
| `CK.IO.Globalization.Commands.IGetAllCulturesQCommand` | Public | `CK.DB.Globalization.CultureTable.GetAllCulturesAsync` |
| `CK.IO.Globalization.Commands.IGetCultureHierarchyQCommand` | Public | `CK.DB.Globalization.CultureTable.GetCultureHierarchyAsync` |
| `CK.IO.Globalization.Commands.IGetCultureQCommand` | Public | `CK.DB.Globalization.CultureTable.GetCultureAsync` |
| `CK.IO.User.NamedUser.ISetUserNamesCommand` | Public | `CK.DB.User.NamedUser.NamedUserTable.SetNamesAsync` |
| `CK.IO.User.PreferredCulture.ISetUserExtendedCultureCommand` | Public | `CK.DB.User.PreferredCulture.Package.SetExtendedCultureAsync` |
| `CK.IO.User.UserBanned.IDestroyUserBannedCommand` | Public | `CK.UserManagement.UserBanned.UserBannedCommandHandler.DestroyUserBannedAsync` |
| `CK.IO.User.UserBanned.ISetUserBannedCommand` | Public | `CK.UserManagement.UserBanned.UserBannedCommandHandler.SetUserBannedAsync` |
| `CK.IO.User.UserOidc.IGetOidcIdentitiesQCommand` | Public | `CK.DB.User.UserOidc.Package.HandleGetOidcIdentitiesAsync` |
| `CK.IO.User.UserOidc.IUnlinkOidcIdentityCommand` | Public | `CK.DB.User.UserOidc.Package.HandleUnlinkOidcIdentityAsync` |
| `CK.IO.User.UserPasskey.IDeletePasskeyCommand` | Public | `CK.DB.User.UserPasskey.Package.HandleDeletePasskeyAsync` |
| `CK.IO.User.UserPasskey.IDeleteUserPasskeyCommand` | Public | `CK.DB.User.UserPasskey.Package.HandleDeleteUserPasskeyAsync` |
| `CK.IO.User.UserPasskey.IGetPasskeysQCommand` | Public | `CK.DB.User.UserPasskey.Package.HandleGetPasskeysAsync` |
| `CK.IO.User.UserPasskey.IRenamePasskeyCommand` | Public | `CK.DB.User.UserPasskey.Package.HandleRenamePasskeyAsync` |
| `CK.IO.User.UserPassword.IAddPasswordCommand` | Public | `CK.DB.User.UserPassword.Package.HandleAddPasswordAsync` |
| `CK.IO.User.UserPassword.ICreateOrUpdatePasswordCommand` | Public | `CK.DB.User.UserPassword.Package.HandleCreateOrUpdatePasswordAsync` |
| `CK.IO.User.UserPassword.IRemovePasswordCommand` | Public | `CK.DB.User.UserPassword.Package.HandleRemovePasswordAsync` |
| `CK.IO.User.UserPassword.ISetPasswordCommand` | Public | `CK.DB.User.UserPassword.Reset.SetPasswordCommandHandler.SetPasswordAsync` |
| `CK.IO.UserInvitation.ICreateUserInvitationCommand` | Internal | `CK.DB.UserInvitation.Package.CreateUserInvitationAsync` |
| `CK.IO.UserInvitation.IDestroyUserInvitationCommand` | Internal | `CK.DB.UserInvitation.Package.DestroyUserInvitationAsync` |
| `CK.IO.UserInvitation.IGetUserInvitationBySecretQCommand` | Public | `CK.DB.UserInvitation.Package.GetUserInvitationBySecretAsync` |
| `CK.IO.UserInvitation.IGetUserInvitationQCommand` | Internal | `CK.DB.UserInvitation.Package.GetUserInvitationAsync` |
| `CK.IO.UserInvitation.IGetUserInvitationsQCommand` | Internal | `CK.DB.UserInvitation.Package.GetUserInvitationsAsync` |
| `CK.IO.UserInvitation.ISetUserInvitationExpirationDateCommand` | Internal | `CK.DB.UserInvitation.Package.SetUserInvitationExpirationDateAsync` |
| `CK.IO.UserInvitation.ISetUserInvitationIsActiveCommand` | Internal | `CK.DB.UserInvitation.Package.SetUserInvitationIsActiveAsync` |
| `CK.IO.UserManagement.ICompleteRegistrationCommand` | Public | `CK.UserManagement.UserInvitation.UserInvitationCommandHandler.CompleteRegistrationAsync` |
| `CK.IO.UserManagement.ICreateInvitationCommand` | Public | `CK.UserManagement.UserInvitation.UserInvitationCommandHandler.CreateInvitationAsync` |
| `CK.IO.UserManagement.ICreateWorkspaceUserCommand` | Public | `CK.UserManagement.UserManagementCommandHandler.CreateWorkspaceUserAsync` |
| `CK.IO.UserManagement.IDeactivateInvitationsCommand` | Public | `CK.UserManagement.UserInvitation.UserInvitationCommandHandler.DeactivateInvitationsAsync` |
| `CK.IO.UserManagement.IDestroyInvitationsCommand` | Public | `CK.UserManagement.UserInvitation.UserInvitationCommandHandler.DestroyInvitationsAsync` |
| `CK.IO.UserManagement.IEditWorkspaceUserCommand` | Public | `CK.UserManagement.UserInvitation.UserInvitationCommandHandler.EditWorkspaceUserAsync` |
| `CK.IO.UserManagement.IForceResetUserPasswordCommand` | Public | `CK.UserManagement.UserManagementCommandHandler.ForceResetUserPasswordAsync` |
| `CK.IO.UserManagement.IGetPlatformPendingInvitationsQCommand` | Public | `CK.UserManagement.UserInvitation.UserInvitationCommandHandler.GetPlatformPendingInvitationsAsync` |
| `CK.IO.UserManagement.IGetPlatformUsersQCommand` | Public | *not handled* |
| `CK.IO.UserManagement.IGetUserCreationDataQCommand` | Public | *not handled* |
| `CK.IO.UserManagement.IGetWorkspaceInvitationDataQCommand` | Public | `CK.UserManagement.UserInvitation.UserInvitationCommandHandler.GetWorkspaceInvitationDataAsync` |
| `CK.IO.UserManagement.IGetWorkspacePendingInvitationsQCommand` | Public | `CK.UserManagement.UserInvitation.UserInvitationCommandHandler.GetWorkspacePendingInvitationsAsync` |
| `CK.IO.UserManagement.IGetWorkspaceUserEditDataQCommand` | Public | `CK.UserManagement.UserManagementCommandHandler.GetWorkspaceUserEditDataAsync` |
| `CK.IO.UserManagement.IGetWorkspaceUsersQCommand` | Public | `CK.Sample.Auth3.WorkspaceUsers.GetWorkspaceUsersCommandHandler.GetWorkspaceUsersAsync` |
| `CK.IO.UserManagement.IResendInvitationsCommand` | Public | `CK.UserManagement.UserInvitation.UserInvitationCommandHandler.ResendInvitationsAsync` |
| `CK.IO.UserManagement.IValidateInvitationTokenCommand` | Public | `CK.UserManagement.UserInvitation.UserInvitationCommandHandler.ValidateInvitationTokenAsync` |
| `CK.IO.UserProfile.UserPassword.Lost.IRecoverPasswordCommand` | Public | `CK.UserProfile.UserPassword.Lost.PasswordLostCommandHandler.RecoverPasswordAsync` |
| `CK.IO.UserProfile.UserPassword.Lost.ISendForgotPasswordEmailCommand` | Public | `CK.UserProfile.UserPassword.Lost.PasswordLostCommandHandler.SendForgotPasswordEmailAsync` |
| `CK.IO.UserProfile.Workspace.ISetPreferredWorkspaceIdCommand` | Public | `CK.DB.Workspace.Package.SetPreferredWorkspaceIdAsync` |
| `CK.IO.Workspace.ICreateWorkspaceCommand` | Public | `CK.DB.Workspace.WorkspaceTable.CreateWorkspaceAsync` |
| `CK.IO.Workspace.IDestroyWorkspaceCommand` | Public | `CK.DB.Workspace.WorkspaceTable.DestroyWorkspaceAsync` |
| `CK.IO.Workspace.IPlugWorkspaceCommand` | Public | `CK.DB.Workspace.WorkspaceTable.PlugWorkspaceAsync` |
| `CK.IO.Workspace.IRenameWorkspaceCommand` | Public | `CK.DB.Workspace.WorkspaceTable.RenameWorkspaceAsync` |
| `CK.IO.Workspace.IUnplugWorkspaceCommand` | Public | `CK.DB.Workspace.WorkspaceTable.UnplugWorkspaceAsync` |
| `CK.Sample.IWhoAmIQCommand` | Public | `CK.Sample.WhoAmIHandler.Handle` |

### The events

*(none)*

## The Cris channels

### The frontiers

| Frontier | Accepted from inside the System | Accepted from outside |
|---|---|---|
| `AllExchangeable` | `CK.AppIdentity.AuthCenter.Enlistment.ICountersignApprovalCommand`, `CK.AppIdentity.AuthCenter.Enlistment.IGetEnlistmentUrlQCommand`, `CK.AppIdentity.AuthCenter.Enlistment.IRegisterEnlistmentTicketCommand`, `CK.AppIdentity.Cris.IGetAcceptingRemotesQCommand`, `CK.AppIdentity.Cris.IGetKeyEventsQCommand`, `CK.AppIdentity.Cris.IPartyRoutedCommand`, `CK.AppIdentity.Enlistment.IGetHeldEnlistmentQCommand`, `CK.Cris.AmbientValues.IAmbientValuesCollectCommand`, `CK.IO.Actor.IAddMemberToGroupCommand`, `CK.IO.Actor.ICheckUserNameAvailabilityCommand`, `CK.IO.Actor.IClearMemberGroupsCommand`, `CK.IO.Actor.ICreateGroupCommand`, `CK.IO.Actor.ICreateUserCommand`, `CK.IO.Actor.IDestroyGroupCommand`, `CK.IO.Actor.IDestroyUserCommand`, `CK.IO.Actor.IGetUserProfileQCommand`, `CK.IO.Actor.IRemoveAllMembersFromGroupCommand`, `CK.IO.Actor.IRemoveMemberFromGroupCommand`, `CK.IO.Actor.ISetUserNameCommand`, `CK.IO.Actor.IUpdateUserCommand`, `CK.IO.AppIdentity.Enlistment.IApprovePartyCommand`, `CK.IO.AppIdentity.Enlistment.IApprovePendingPartyCommand`, `CK.IO.AppIdentity.Enlistment.IGetEnlistmentTicketsQCommand`, `CK.IO.AppIdentity.Enlistment.IGetPartyInstancesQCommand`, `CK.IO.AppIdentity.Enlistment.IGetPendingApprovalsQCommand`, `CK.IO.AppIdentity.Enlistment.IOpenEnlistmentTicketCommand`, `CK.IO.AppIdentity.Enlistment.IRemoveHeldPartyInstanceCommand`, `CK.IO.AppIdentity.Enlistment.IRemovePartyInstanceCommand`, `CK.IO.AppIdentity.Enlistment.IRevokeEnlistmentTicketCommand`, `CK.IO.AuthCenter.IGetRemoteEncryptionKeyQCommand`, `CK.IO.AuthCenter.IGetSystemListQCommand`, `CK.IO.AuthCenter.IReadmitPartyNameCommand`, `CK.IO.AuthCenter.IRevokePartyCommand`, `CK.IO.AuthCenter.ISystemListCommand`, `CK.IO.AuthCenter.IVerifyCallerProofCommand`, `CK.IO.AuthCenter.IVerifyRoutedProofQCommand`, `CK.IO.Authentication.IClearImpersonationCommand`, `CK.IO.Authentication.IClearImpersonationOperationCommand`, `CK.IO.Authentication.ICompleteRemoteLoginOperationCommand`, `CK.IO.Authentication.IGetLoginSchemesQCommand`, `CK.IO.Authentication.IImpersonateCommand`, `CK.IO.Authentication.IImpersonateOperationCommand`, `CK.IO.Authentication.ILogoutSessionCommand`, `CK.IO.Authentication.ILogoutSessionOperationCommand`, `CK.IO.Authentication.IOpenSessionOperationCommand`, `CK.IO.Authentication.IRefreshSessionCommand`, `CK.IO.Authentication.IRefreshSessionOperationCommand`, `CK.IO.Authentication.IRemoteLoginCallbackCommand`, `CK.IO.Authentication.IStartLoginCommand`, `CK.IO.Authentication.IStartRemoteLoginOperationCommand`, `CK.IO.Authentication.Passkey.IFinishPasskeyLoginOperationCommand`, `CK.IO.Authentication.Passkey.IFinishPasskeyRegistrationOperationCommand`, `CK.IO.Authentication.Passkey.IStartPasskeyLoginOperationCommand`, `CK.IO.Authentication.Passkey.IStartPasskeyRegistrationOperationCommand`, `CK.IO.DynamicConfiguration.IConfigurePropertyCommand`, `CK.IO.DynamicConfiguration.IGetRunPropertiesQCommand`, `CK.IO.Globalization.Commands.IGetAllCulturesQCommand`, `CK.IO.Globalization.Commands.IGetCultureHierarchyQCommand`, `CK.IO.Globalization.Commands.IGetCultureQCommand`, `CK.IO.User.NamedUser.ISetUserNamesCommand`, `CK.IO.User.PreferredCulture.ISetUserExtendedCultureCommand`, `CK.IO.User.UserBanned.IDestroyUserBannedCommand`, `CK.IO.User.UserBanned.ISetUserBannedCommand`, `CK.IO.User.UserOidc.IGetOidcIdentitiesQCommand`, `CK.IO.User.UserOidc.IUnlinkOidcIdentityCommand`, `CK.IO.User.UserPasskey.IDeletePasskeyCommand`, `CK.IO.User.UserPasskey.IDeleteUserPasskeyCommand`, `CK.IO.User.UserPasskey.IGetPasskeysQCommand`, `CK.IO.User.UserPasskey.IRenamePasskeyCommand`, `CK.IO.User.UserPassword.IAddPasswordCommand`, `CK.IO.User.UserPassword.ICreateOrUpdatePasswordCommand`, `CK.IO.User.UserPassword.IRemovePasswordCommand`, `CK.IO.User.UserPassword.ISetPasswordCommand`, `CK.IO.UserInvitation.ICreateUserInvitationCommand`, `CK.IO.UserInvitation.IDestroyUserInvitationCommand`, `CK.IO.UserInvitation.IGetUserInvitationBySecretQCommand`, `CK.IO.UserInvitation.IGetUserInvitationQCommand`, `CK.IO.UserInvitation.IGetUserInvitationsQCommand`, `CK.IO.UserInvitation.ISetUserInvitationExpirationDateCommand`, `CK.IO.UserInvitation.ISetUserInvitationIsActiveCommand`, `CK.IO.UserManagement.ICompleteRegistrationCommand`, `CK.IO.UserManagement.ICreateInvitationCommand`, `CK.IO.UserManagement.ICreateWorkspaceUserCommand`, `CK.IO.UserManagement.IDeactivateInvitationsCommand`, `CK.IO.UserManagement.IDestroyInvitationsCommand`, `CK.IO.UserManagement.IEditWorkspaceUserCommand`, `CK.IO.UserManagement.IForceResetUserPasswordCommand`, `CK.IO.UserManagement.IGetPlatformPendingInvitationsQCommand`, `CK.IO.UserManagement.IGetWorkspaceInvitationDataQCommand`, `CK.IO.UserManagement.IGetWorkspacePendingInvitationsQCommand`, `CK.IO.UserManagement.IGetWorkspaceUserEditDataQCommand`, `CK.IO.UserManagement.IGetWorkspaceUsersQCommand`, `CK.IO.UserManagement.IResendInvitationsCommand`, `CK.IO.UserManagement.IValidateInvitationTokenCommand`, `CK.IO.UserProfile.UserPassword.Lost.IRecoverPasswordCommand`, `CK.IO.UserProfile.UserPassword.Lost.ISendForgotPasswordEmailCommand`, `CK.IO.UserProfile.Workspace.ISetPreferredWorkspaceIdCommand`, `CK.IO.Workspace.ICreateWorkspaceCommand`, `CK.IO.Workspace.IDestroyWorkspaceCommand`, `CK.IO.Workspace.IPlugWorkspaceCommand`, `CK.IO.Workspace.IRenameWorkspaceCommand`, `CK.IO.Workspace.IUnplugWorkspaceCommand`, `CK.Sample.IWhoAmIQCommand` | `CK.Cris.AmbientValues.IAmbientValuesCollectCommand`, `CK.IO.Actor.IAddMemberToGroupCommand`, `CK.IO.Actor.ICheckUserNameAvailabilityCommand`, `CK.IO.Actor.IClearMemberGroupsCommand`, `CK.IO.Actor.ICreateGroupCommand`, `CK.IO.Actor.ICreateUserCommand`, `CK.IO.Actor.IDestroyGroupCommand`, `CK.IO.Actor.IDestroyUserCommand`, `CK.IO.Actor.IGetUserProfileQCommand`, `CK.IO.Actor.IRemoveAllMembersFromGroupCommand`, `CK.IO.Actor.IRemoveMemberFromGroupCommand`, `CK.IO.Actor.ISetUserNameCommand`, `CK.IO.Actor.IUpdateUserCommand`, `CK.IO.AppIdentity.Enlistment.IApprovePartyCommand`, `CK.IO.AppIdentity.Enlistment.IGetEnlistmentTicketsQCommand`, `CK.IO.AppIdentity.Enlistment.IGetPartyInstancesQCommand`, `CK.IO.AppIdentity.Enlistment.IGetPendingApprovalsQCommand`, `CK.IO.AppIdentity.Enlistment.IOpenEnlistmentTicketCommand`, `CK.IO.AppIdentity.Enlistment.IRemovePartyInstanceCommand`, `CK.IO.AppIdentity.Enlistment.IRevokeEnlistmentTicketCommand`, `CK.IO.AuthCenter.IReadmitPartyNameCommand`, `CK.IO.AuthCenter.IRevokePartyCommand`, `CK.IO.Authentication.IClearImpersonationCommand`, `CK.IO.Authentication.IGetLoginSchemesQCommand`, `CK.IO.Authentication.IImpersonateCommand`, `CK.IO.Authentication.ILogoutSessionCommand`, `CK.IO.Authentication.IRefreshSessionCommand`, `CK.IO.Authentication.IRemoteLoginCallbackCommand`, `CK.IO.Authentication.IStartLoginCommand`, `CK.IO.DynamicConfiguration.IConfigurePropertyCommand`, `CK.IO.DynamicConfiguration.IGetRunPropertiesQCommand`, `CK.IO.Globalization.Commands.IGetAllCulturesQCommand`, `CK.IO.Globalization.Commands.IGetCultureHierarchyQCommand`, `CK.IO.Globalization.Commands.IGetCultureQCommand`, `CK.IO.User.NamedUser.ISetUserNamesCommand`, `CK.IO.User.PreferredCulture.ISetUserExtendedCultureCommand`, `CK.IO.User.UserBanned.IDestroyUserBannedCommand`, `CK.IO.User.UserBanned.ISetUserBannedCommand`, `CK.IO.User.UserOidc.IGetOidcIdentitiesQCommand`, `CK.IO.User.UserOidc.IUnlinkOidcIdentityCommand`, `CK.IO.User.UserPasskey.IDeletePasskeyCommand`, `CK.IO.User.UserPasskey.IDeleteUserPasskeyCommand`, `CK.IO.User.UserPasskey.IGetPasskeysQCommand`, `CK.IO.User.UserPasskey.IRenamePasskeyCommand`, `CK.IO.User.UserPassword.IAddPasswordCommand`, `CK.IO.User.UserPassword.ICreateOrUpdatePasswordCommand`, `CK.IO.User.UserPassword.IRemovePasswordCommand`, `CK.IO.User.UserPassword.ISetPasswordCommand`, `CK.IO.UserInvitation.IGetUserInvitationBySecretQCommand`, `CK.IO.UserManagement.ICompleteRegistrationCommand`, `CK.IO.UserManagement.ICreateInvitationCommand`, `CK.IO.UserManagement.ICreateWorkspaceUserCommand`, `CK.IO.UserManagement.IDeactivateInvitationsCommand`, `CK.IO.UserManagement.IDestroyInvitationsCommand`, `CK.IO.UserManagement.IEditWorkspaceUserCommand`, `CK.IO.UserManagement.IForceResetUserPasswordCommand`, `CK.IO.UserManagement.IGetPlatformPendingInvitationsQCommand`, `CK.IO.UserManagement.IGetWorkspaceInvitationDataQCommand`, `CK.IO.UserManagement.IGetWorkspacePendingInvitationsQCommand`, `CK.IO.UserManagement.IGetWorkspaceUserEditDataQCommand`, `CK.IO.UserManagement.IGetWorkspaceUsersQCommand`, `CK.IO.UserManagement.IResendInvitationsCommand`, `CK.IO.UserManagement.IValidateInvitationTokenCommand`, `CK.IO.UserProfile.UserPassword.Lost.IRecoverPasswordCommand`, `CK.IO.UserProfile.UserPassword.Lost.ISendForgotPasswordEmailCommand`, `CK.IO.UserProfile.Workspace.ISetPreferredWorkspaceIdCommand`, `CK.IO.Workspace.ICreateWorkspaceCommand`, `CK.IO.Workspace.IDestroyWorkspaceCommand`, `CK.IO.Workspace.IPlugWorkspaceCommand`, `CK.IO.Workspace.IRenameWorkspaceCommand`, `CK.IO.Workspace.IUnplugWorkspaceCommand`, `CK.Sample.IWhoAmIQCommand` |

### The remotes

| Remote | Frontier | Inside the System | Named but refused |
|---|---|---|---|
| `AppIdentity:Remotes:Admin` | `AllExchangeable` | yes |  |
| `AppIdentity:Remotes:Front` | `AllExchangeable` | yes |  |
| `AppIdentity:Remotes:Worker-{Name}` (template) | `AllExchangeable` |  |  |
| `AppIdentity:Remotes:Worker2` | `AllExchangeable` | yes |  |

## The other root keys

The App owns none of them (no configurable type, no structural key): they are the sections that its host reads.

`Logging`, `CK-Monitoring`
