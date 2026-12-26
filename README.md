# CK-Sample-AspNetAuth

A sample of the authentication of CK applications: Cris commands, an Authentication Center, and an Angular
client. It replaces the WebFrontAuth samples.

## Five hosts

| Host | What | Reached by |
|---|---|---|
| [Auth3](Auth3) | The domain controller (`Sample/Auth3/$Auth3`: the party named after its domain), the Authentication Center of the fronts (its local party declares "AuthCenter"): the database (SQL Server), the login providers (Basic, Oidc, Passkey, Weak), the sessions and the signing keys of the tokens, and the handlers of the fronts' features (the profile, the user management). A console application (the .NET generic host): no ASP.NET Core, no HTTP endpoint. | The AppIdentity channel (`tcp:127.0.0.1:37300`). |
| [Front](Front) | The HTTP front: the Angular application and its `/.cris` endpoints on the same origin (`http://localhost:5300`). No database, no login provider: it is a remote of its AuthCenter. Its endpoints execute the session commands (logins, refresh, logout...) whose operations are dispatched to Auth3, and it verifies the tokens with Auth3's keys. A .NET generic host: its web server is the "HttpEndpoint" feature of its party (CK.AppIdentity.HttpEndpoint), configured by its `Local:HttpEndpoint`. | The browser. |
| [Admin](Admin) | The back-office, the second remote of Auth3 (`http://localhost:5302`): the user management of CK-Ng-Admin (the users of a workspace, their banishment, their invitation) and the approval page of the System (see [the enlistment](#the-enlistment)). Like the Front, no database (its commands are dispatched to Auth3), and a .NET generic host whose web server is its "HttpEndpoint" feature. | The browser. |
| [Worker](Worker) | A fleet of two parties (`$Worker-1`, `$Worker-2`: one build, one process per instance) that must be enlisted: Auth3 never trusts their key automatically, an operator approves each of them on the Admin (see [the enlistment](#the-enlistment)). No database, no web server: a .NET generic host. | Nobody: they connect to Auth3. |
| [Worker2](Worker2) | The same, with a trust anchor of Auth3 (its AuthCenter) instead of a trust on first use: it receives an authenticated enlistment URL (see [the enlistment](#the-enlistment)). It holds run-time tenant domains (see [the tenants of Worker2](#the-tenants-of-worker2)). | Nobody: it connects to Auth3. |

Each party is an AppContext of the solution (its folder: `Front/`...) with one App, and three projects (the CK pattern):
`Auth3.*.App` (the model: packages, commands, services), `*.Builder` (the Builder of the AppContext: it runs the CK
engine after its build: the generated code of the host, the database of Auth3, the TypeScript and the Angular
application of the Front and of the Admin) and `Auth3.*.Host` (the program). The five hosts are the same: their
`Program.cs` is `return CK.Core.CKomposableAppHost.Run( args );` and their project references
[CK.AppHost](https://github.com/signature-opensource/CK-AspNet/blob/stable/CK.AppHost/README.md) (the bootstrap and the
conventions of a host project), their `*.App` and their `*.Builder`. What a host does is in its packages, its `*.App` and
its configuration: its AppContext in the [`ckonf.json`](ckonf.json) of the solution, the central configuration of the
five parties and of their remotes (see
[the App builder model](https://github.com/signature-opensource/CK-ResourceSpace/blob/stable/CK.Engine.Configuration/AppBuilder/README.md#the-central-configuration)).
When a Builder runs, it generates its own `ckonf.json` from its AppContext, then the `appsettings.json` of its host (a
projection, without the compile time keys; see
[CK.AppBuilder](https://github.com/signature-opensource/CK-AppBuilder/blob/stable/CK.AppBuilder/README.md)): edit the
`ckonf.json` of the solution, not the projections.

[Shared/Sample.Shared](Shared/Sample.Shared) is referenced by every `*.App`: its `IWhoAmIQCommand` is a party command
handled by every party (see [the Architecture page](#the-architecture-page)), and it declares the application's Poco
leaves, `IUserProfile` and `ICombinedWorkspaceUser`: they combine the extensions of the feature packages (the preferred
culture, the workspace and the groups, the temporary password, the banishment, the e-mail), Auth3 materializes
them and the fronts read them, so every party knows the same Poco.

A party is named after what it is in the application, not after a feature it implements. Auth3 is the domain
controller of the `Sample/Auth3` domain: its party name is the last segment of its domain (`Sample/Auth3/$Auth3`), the
conventional name of the default party of a domain. It is also the AuthCenter of the fronts and where the database is.
The Front and the Admin are named after what they are.

The AuthCenter is an asymmetric feature: each host references its side (CK.AppIdentity.AuthCenter.Local or .Remote),
and its "AppIdentity" configuration gives the role of its party: `"AuthCenter"` in the `Local` section of the party
that is the AuthCenter, `"AuthCenterRemote"` on a remote. Auth3 declares `"AuthCenter"` in its `Local` section (it is
the AuthCenter, its settings are `Local:AuthCenter`) and `"AuthCenterRemote"` on the `$Front` and `$Admin` parties (they
use it); the Front and the Admin don't declare `"AuthCenter"` in their `Local` section and declare `"AuthCenterRemote"` on the
`$Auth3` party (it is their AuthCenter).

A party is identified by its full name across the System: it is the caller party of the commands it sends
(`AuthenticationInfo.CallerPartyFullName`). Auth3 maps it to an actor where its database needs one (the issuing
party of an invitation, CK.DB.AppIdentity).

## The logins

| Scheme | Provider | Demo |
|---|---|---|
| `Basic` | CK.DB.User.UserPassword | `Albert` / `pass` (the `Demo:AlbertPassword` setting). Critical level (a password is a fresh proof). |
| `Passkey` | CK.DB.User.UserPasskey | Logged in as `Albert` (Critical level), add a passkey in the "Sign-in methods" tab of the profile, then use the passkey button of the login page. Critical level (the user is verified by the authenticator). |
| `Weak` | CK.DB.Actor.WeakActor | `Operator`: passwordless, at the Unsafe level (the application's commands that require Normal refuse it). |
| `Oidc.<Suffix>` | CK.DB.User.UserOidc | `Oidc.Duende` out of the box: "Continue with Duende", then `bob` / `bob` at the Duende demo server (its first login creates the user `Bob-Smith`). Other schemes: see below. An unknown identity creates its user only for a scheme with `AllowAccountCreation` (`SampleAccountCreation`): otherwise, only an identity bound to a user can log in. Critical level only when the provider authenticated the user recently (the `auth_time` of its identity token): a login on an older provider session is Normal. |

The demo data is created at the start of Auth3 when missing (`DemoData`, a real object of `Auth3.Auth3.App`: its
`OnHostStartAsync`; its configuration is `DemoConfiguration`, the "Demo" configurable singleton of the App, a root
key of the App in the `ckonf.json`): Albert (with his password), the
weak actor Operator, and the workspace "Demo" that Albert administers (the Admin's user management).

The Critical level lasts 5 minutes after the authentication (a setting of each scheme, in Auth3's
"AppIdentity" configuration: `Local:AuthCenter:Password:CriticalLifetime`, `Local:AuthCenter:Passkey:CriticalLifetime` and
`Local:AuthCenter:Oidc:Schemes:<name>:CriticalLifetime`; `00:00:00` for a scheme that must never elevate). When it ends, the passkey
registration button of the profile (and every section of the "Sign-in methods" tab) offers to log in again: the login
page (`/auth?critical`), in a popup (the profile stays on its tab), proposes only the schemes of the user that can elevate
it, and a remote provider must authenticate the user again (`prompt=login`).

## The Angular application

It is made of standard packages: the sample's own code is minimal.

| Route | What | From |
|---|---|---|
| `/auth` | The login page: the Basic form, the Weak form, a button per OpenID Connect scheme. | CK.Ng.Cris.AspNet.Authentication (+ `.Basic`, `.Weak`) |
| `/` (Normal level at least) | The private page in the back-office layout (side bar, top bar with the user info box and the sign out). Its home says hello. | CK.Ng.Cris.AspNet.Authentication, CK.Ng.Zorro.BackOffice |
| `/` (otherwise) | The public page: the anonymous is invited to log in; a weak actor (Unsafe level, not authenticated) sees who it is and its hello is refused. | CK.Ng.PublicPage |
| `/architecture` (Normal level at least) | Where the commands execute and with which identity, the topology, a console of refused calls: see below. | The sample |
| `/profile` (Normal level at least, the "Profile" item of the user info box) | The profile: the user name, and the "Sign-in methods" tab: the methods of the user and their last use, the password (change, add, remove), the passkeys (list, rename, delete, add) and the linked accounts (what the providers shared, unlink, link another provider). | CK.Ng.UserProfile (+ `.UserPassword`, `.UserPasskey`, `.UserOidc`) |
| `/auth/logout` | The sign out. | CK.Ng.Cris.AspNet.Authentication |

The sample's code ([Auth3.Front.App](Front/Auth3.Front.App)): the `IHelloCommand` (Normal level) and its handler,
`HomeComponent` (the hello card, routed in the private page), `PublicHomeComponent`
(routed in the public page), `ArchitectureComponent` and its commands (`Architecture/`), and `Res/private-page.t`, a
transformer that puts the private page in the back-office layout (and adds the Architecture item to its side bar).

The commands of the profile (`IGetUserProfileQCommand`, `IUpdateUserCommand`, the self-service on the login methods:
`IGetPasskeysQCommand`, `IAddPasswordCommand`, `IUnlinkOidcIdentityCommand`...) are handled by the AuthCenter: the
browser posts them to the Front's `/.cris`, that dispatches them with the user's proof (the token and its binding
secret), and Auth3 verifies this proof. The profile's query is the application's
(`Auth3.Auth3.App/User/UserQueries`: the groups and the grant levels, the banishment, the temporary password).

## The Admin application

The back-office of CK-Ng-Admin: the login page (the Basic form), the private page in the back-office layout whose side
bar proposes the user management to an administrator of the current workspace, and the user management
(CK.Ng.Admin.UserManagement, `.UserBanned`, `.UserInvitation`). Its commands are handled by Auth3
(CK.UserManagement and its packages, and the application's listing of the workspace users:
`Auth3.Auth3.App/WorkspaceUsers`). Log in as `Albert` / `pass`: he administers the "Demo" workspace.

The mails (an invitation, a lost password) are written in Auth3's pickup directory (`Mails`, nothing is sent)
and their links open the client application of the party through which the request was made: the Admin, where the
registration and the password recovery pages are. Auth3 knows the URL of each party: the Front and the Admin
announce their public URL (the one of their endpoint) and their client applications when they connect.

## The Architecture page

`/architecture` shows the location transparency of the Cris commands and the identity across the parties:

| Card | What it shows |
|---|---|
| Here and there | `IWhoAmIQCommand` (Shared) is a party command (`ICommandTargetParty`): sent to the Front or to Auth3 by the same code, it executes where its target is. At Auth3, the user's proof is verified: the level is kept, Critical included, and the Front is the caller party. |
| Later | `IAskLaterQCommand`: the Front asks the same question in its background (like a deferred work). There is no user's proof: the Front only vouches for the user, and Auth3 grants its remotes the Normal level at most. |
| Topology | `IGetTopologyQCommand`: the Front's party, its remotes, their connection and the commands they accept from the Front (their advertisement: the routes of the dispatch). |
| Refused and protected calls | A little request console: predefined raw requests (an `[Internal]` operation on `/.cris/net`, a login on `/.cris`, a command for another actor, a plain text POST...) that can be edited and sent, with or without the bearer token. It dumps the HTTP status and the body of the answer. |

## The enlistment

A party that a holder doesn't trust waits to be enlisted: an operator approves it on the approval page of the System,
with the code that the waiting party shows (see
[CK.AppIdentity.Enlistment](https://github.com/signature-opensource/CK-AppIdentity-Transport/blob/stable/CK.AppIdentity.Enlistment/README.md)).

- **The Workers wait.** The Worker is a fleet (`"InstanceCount": 2` in the `ckonf.json` of the solution): `$Worker-1`
  and `$Worker-2` run the same host, each one started with its instance (`--Instance=1`, `--Instance=2`). The remote
  `"Worker-{Name}"` of Auth3 (the fleet: one remote per instance) declares both on Auth3 with `"AutoTrustKey": "Never"`: it refuses a Worker's key until an
  operator approves it. Each Worker trusts Auth3 at its first contact (`"Once"`): Auth3 is where it is
  configured to go.
- **More Workers may come.** The fleet is Opened (`"MaxInstanceCount": 4`): `$Worker-3` and `$Worker-4` are not
  configured, they are started by hand (`dotnet run -- --Instance=3` in `Worker/Auth3.Worker.Host`). Auth3 accepts such a
  caller as a candidate, an operator approves it on the same page ("A new instance of $Worker-{Name}"). Its approved
  identity is kept by Auth3 (pinned in the store): it is still a remote of Auth3 after a restart. The approval page lists
  the approved instances, "Remove" forgets one (it can be approved again).
- **Worker2 anchors the AuthCenter.** Its remote Auth3 declares the anchored AuthCenter
  (`"AuthCenterRemote": { "Anchored": true }`) and Worker2 anchors it (`"Local:KeyManagement:TrustAnchors"`: `"#Dev"`, the checkpoint of Auth3's key event log read from its
  running status in `#Dev/Store`): no trust on first use, Auth3 is verified from its anchor.
  Auth3 refuses Worker2 until an operator approves it, like the Worker. The difference is the enlistment URL: the
  AuthCenter states the approval page of the System (CK.AppIdentity.AuthCenter.Enlistment), Worker2 verifies the
  statement with its anchor, so its URL is authenticated (`PeeringIssue.IsEnlistUrlAuthenticated`): a fake page can't be
  handed to it. The Worker reads the same URL, not authenticated.
- **The Admin has the approval page.** Its client application references
  [CK.Ng.AppIdentity.Enlistment](https://github.com/signature-opensource/CK-Ng-Admin/blob/stable/CK.Ng.AppIdentity.Enlistment/README.md):
  its client application has the "Enlistment" fact, so the Admin is the approval page of the System: Auth3 reads it
  from the Admin's description and states its URL, nothing is configured. The page asks Auth3 for the pending approvals
  (its own and the ones of its connected remotes). The Admin handles the approval itself (CK.AppIdentity.Enlistment:
  the operator at the Critical level) and sends it to Auth3. The approval is countersigned by the AuthCenter (Auth3) in
  the operator's request (CK.AppIdentity.AuthCenter.Enlistment), and Auth3 requires the countersignature.
- **The demo:** `#Dev/Start.ps1` prints what the Workers wait for ("'Sample/Auth3/$Auth3/#Dev' must accept this party:
  open http://localhost:5302/app-identity/enlist?party=..., the approval code is ..."). Open the link, sign in as
  `Albert` / `pass` and enter the code: the page shows "Approved" for Auth3, and the Worker connects (the same
  for Worker2). Rather than
  following a link, an operator can open the approval page itself (`http://localhost:5302/app-identity/enlist`): once
  signed in, it lists the parties that wait for an approval.
- **No right is checked:** any user at the Critical level on the Admin can approve a party. An application restricts it
  with a validator of `IApprovePartyCommand`.
- **To replay it,** delete `#Dev/Store`: Auth3 forgets the Workers' keys (and every identity is reset).
- **In a deployment** (`Deployment/#Production`), no key is trusted on first use and no party shows a code to an
  operator: every party that has Auth3 as a remote starts with a pre-authorized enlistment ticket, an optional secret given at its
  first start only (`"KeyManagement": { "EnlistTicket": { "$SECRET?": "Enlist:Front" } }`, the value
  `Secrets__Enlist__Front`). The ticket carries the anchor of Auth3, and Auth3 trusts the key that proves it. The
  Admin's ticket comes first: it is opened on Auth3's machine with `ckey ticket open Sample/Auth3/$Admin/#Production`
  (the approval page is the Admin's, it isn't running yet); the next ones are opened on the approval page ("Expect a
  party") or with `ckey`.

`SampleTests` runs it end to end: the Worker learns its URL and its code, the operator approves it on the Admin; Worker2
learns an authenticated URL and is approved the same way.

## The tenants of Worker2

Worker2 holds an Opened tenant template (in [`ckonf.json`](ckonf.json)): its tenant domains are created at run time, at
most 5, each one named by the operator. The tenant `Acme` is `Sample/Auth3/Customers/Acme/$Acme`: a local party of
Worker2, with its own identity (its keys), created again at each start (its index is kept in its store). The template
owns the domain `Sample/Auth3/Customers`: no other party of the System is directly under it.

- **The tenants page** of the Admin (`http://localhost:5302/app-identity/tenants`, CK.Ng.AppIdentity.Tenants): once
  signed in at the Critical level, it lists Worker2, its template and its tenants. The operator creates a tenant (a
  name), moves it to another index, or removes it (its keys are deleted: a new tenant of the same name is a new identity).
- **Through the hub:** the Authentication Center is the hub of the System's administration. Worker2 is not a remote of
  the Admin: it finds it among the remotes of Auth3 that accept the tenant commands, and the tenant commands go Admin >
  Auth3 > Worker2 (CK.AppIdentity.Tenants, referenced by Worker2 for its handlers and by the Admin for the discovery).
- **A known limit:** a tenant of Worker2 has no remote Auth3. One peer can't be a remote of two local parties of the
  same application (a remote is found by the full name of the caller), and Worker2 itself is the remote of Auth3.

`SampleTests` runs it end to end: `Acme` is created from the Admin, it is still there with the same key after a restart
of Worker2, it is moved and removed.

## Running it

Requires SQL Server (Auth3's database is `CKSampleAuth3` on `.`), Node and Yarn.

Build the solution once (`dotnet build`): the builders generate the code of the hosts, the Angular code (and install
the packages of the Angular applications) and the database. The build of the hosts also fills the `#Dev` folder (see
[CK.AppIdentity](https://github.com/signature-opensource/CK-AppIdentity/tree/stable/CK.AppIdentity#the-dev-folder-of-a-development-solution)):
their manifests (`#Dev/Parties`) and the launcher **`#Dev/Start.ps1`**. It runs the demo in Development:
- it builds the hosts;
- it starts Auth3, the Front, the Admin, the Worker and Worker2, each in its own window, with `DOTNET_ENVIRONMENT=Development`;
- it waits until they are ready (their outgoing remotes are connected, or wait for an approval) and their client
  applications are served (their dev servers compile them): each host writes its running status in `#Dev/Store`;
- it prints their URLs and what an operator must do (the approval of the Workers), and opens the browser on the Front;
- when Enter is pressed, it stops the hosts like Ctrl+C in their window: each one stops the dev servers it started.

`-SkipBuild` starts what is already built, `-NoBrowser` does not open the browser. By hand:

1. Build the solution.
2. Out of Development, build the Angular applications: `yarn build` in `Front/Auth3.Front.Host/Clients/App`,
   `Front/Auth3.Front.Host/Clients/MiniApp` and `Admin/Auth3.Admin.Host/Clients/App` (in Development, the dev servers compile them).
3. Start `Auth3.Auth3.Host`, then `Auth3.Front.Host` and `Auth3.Admin.Host`, and open `http://localhost:5300`: log in as `Albert` / `pass`
   (Basic), as `Operator` (Weak), or with "Continue with Duende" then `bob` / `bob` (OpenID Connect, logs in as `Bob-Smith`,
   created at the first login). The Admin is `http://localhost:5302`. `Auth3.Worker.Host` and `Auth3.Worker2.Host` log their enlistment URL
   and their approval code (see [the enlistment](#the-enlistment)).

### The client applications

The Angular applications are the client applications of their host, declared by their party in the `ckonf.json` of
the solution: an Angular application (`"TypeScript"`, `"NgApp"`) served by its host (`"Hosting"`):
`"PartyClient": { "App": { "TypeScript": true, "NgApp": { "RequestPath": "/", "DevServerPort": 4200 }, "Hosting": true } }`, served
by CK.TS.AspNet.Clients (its
`EnableClients`, applied by the "HttpEndpoint" feature of the host):

| Host | Client application | Request path | Dev server port |
|---|---|---|---|
| Front | `Clients/App` | `/` | 4200 |
| Front | `Clients/MiniApp` (no authentication, sends the `IFrontInfoQCommand`) | `/mini-app/` | 4201 |
| Admin | `Clients/App` | `/` | 4300 |

Each one has a Cris frontier (`"Cris": { "Frontier": ... }`, CK.Cris.AspNet): the commands that it can send to the
"/.cris" endpoints of its host, and only them (its requests name its filter, `"Client:{Name}"`). The App of the Front
sends the commands of the Front and of the authentication packages that it uses, the App of the Admin the ones of the
administration packages, the MiniApp its `IFrontInfoQCommand`; none sends the remote login callback, that its endpoint
builds.

Out of Development, a host serves the built files (`dist`): build them first (`yarn build`). In Development
(`#Dev/Start.ps1`, the launch profiles of the hosts), a host starts the dev server of its client applications (`ng serve` on
their port, stopped with the host; one already running is reused) and forwards to it: the application reloads on a
change, on the origin of the host (the authentication requires it). The host configuration `Clients:UseDist` (all the
client applications) or `Clients:{Name}:UseDist` (one of them) set to `true` serves their built files in Development too.

The hosts pin each other's identity at their first connection (`AutoTrustKey: Once`): in production, the keys are
pinned explicitly.

The AppIdentity store of the hosts (their identity keys, the pinned remotes, the sessions) is in the `#Dev` folder of the
solution (`#Dev/Store`): in Development, a host that doesn't configure its `StoreRootPath` uses it (a private store).
`#Dev` holds the development data of the solution, created by the build of the hosts: its content is ignored by git.
Deleting `#Dev/Store` resets the identities of the hosts.

### OpenID Connect

OpenID Connect is a package of its own: Auth3 references CK.AppIdentity.AuthCenter.Oidc (without it, an
"Local:AuthCenter:Oidc" section is a configuration error). The default configuration (the `ckonf.json` of the solution) has the scheme `Oidc.Duende`: the public demo
server of Duende IdentityServer (`https://demo.duendesoftware.com`) with its public test client
(`interactive.confidential` / `secret`, authorization code with PKCE). This secret is published by Duende for testing: it
protects nothing, so it is the development default of its handle
(`"ClientSecret": { "$SECRET": "Duende:ClientSecret", "$DEV_DEFAULT": "secret" }`): the development uses it when
`#Dev/Secrets.json` doesn't have the secret, a deployment never (the database connection string of Auth3 is the same:
`Auth3:Database`, whose development default is an Integrated Security connection string). The scheme allows account creation (`AllowAccountCreation`) and reads the UserInfo endpoint
(`GetClaimsFromUserInfoEndpoint`: the demo server puts the profile claims there only, not in the identity token), with the
scopes `openid profile email`. "Continue with Duende" then `bob` / `bob` creates the user `Bob-Smith` at the first login
(`SampleAccountCreation`: the longest of the `preferred_username` and `name` claims, normalized, suffixed on a clash) and
logs in as this user afterwards. A database created before this change still binds Albert to bob (the former demo
binding): remove its `CK.tUserOidc` row (`SchemeSuffix` "Duende", `Sub` "2") to see the creation. It needs the Internet and depends on a server that we do not control:
no test uses it (the tests use a fake provider).
The logo of its button is the sample's (`Front/Auth3.Front.App/Res/ts-assets`, mapped to `login-providers/duende.png`): the
login page looks for `login-providers/<suffix>.png`, and an application adds the logos of its own schemes this way.

A real provider has a real secret: its scheme is configured next to Duende's in the `ckonf.json`, but its secret is a
handle, the name of a secret, never its value (the handle is projected in the `appsettings.json` of Auth3.Auth3.Host, the host
resolves it when it starts: see CK.AppHost). For Google:

```jsonc
"Google": {
  "Authority": "https://accounts.google.com",
  "ClientId": "...",
  "ClientSecret": { "$SECRET": "Google:ClientSecret" },
  "Scopes": "openid email"
}
```

In development, the values of the secrets are in the `#Dev/Secrets.json` file of the solution (ignored by git, shared by
the parties; a missing secret without development default fails the start of Auth3; a fresh clone needs none):

```json
{ "Google": { "ClientSecret": "..." } }
```

The `Demo` keys bind Albert to your account: they go in the user-secrets of Auth3.Auth3.Host (`dotnet user-secrets` in
`Auth3/Auth3.Auth3.Host`):

```json
{
  "Demo:OidcScheme": "Google",
  "Demo:OidcSub": "<the sub of your Google account>"
}
```

The callback URL is the Front's (`/.auth/oidc/callback`): register it at the provider. Auth3 configures no
callback URL: it accepts the ones on the public URL that the Front announces. Only Auth3 knows the
client secret (it redeems the code); the Front forwards the start of the login and the callback to it.

### Behind a reverse proxy

The demo runs without a proxy: the browser talks to the Front and the Admin directly. In a deployment, a reverse proxy
usually terminates TLS in front of them: the browser is on `https://front.example.com`, the party receives `http`
requests from the proxy. Two keys of the party's configuration handle it, for example in the `"AppIdentity"` section of the App of the `"Front"`
AppContext of the `ckonf.json` of the solution:

```jsonc
"Local": {
  // The URL that the party gives: the links of the mails, the passkey origins and the OIDC callbacks that Auth3
  // accepts are derived from it.
  "PublicUrl": "https://front.example.com",
  "HttpEndpoint": {
    "Urls": "http://0.0.0.0:5300",
    // The client's scheme, host and address, from the headers of the proxy (its address: nothing is trusted by default).
    "ForwardedHeaders": { "KnownProxies": "10.0.0.12" }
  }
}
```

Without the forwarded headers, the party sees the proxy's request (`http://internal-host`): a remote login (OIDC) starts
with the internal callback URL, that Auth3 refuses (it is not the public URL of the Front), the session cookies are
not `Secure` when the internal host is a loopback, and a browser without fetch metadata is refused by the same origin
check. See [the options of an endpoint](https://github.com/signature-opensource/CK-AspNet/blob/stable/CK.AppIdentity.HttpEndpoint/README.md#the-forwarded-headers)
(`KnownNetworks`, `Headers`, `ForwardLimit`). The Admin is configured the same way, with its own public URL.

## The tests

[Tests/Sample.Tests](Tests/Sample.Tests) runs the three hosts in one process (their own ports, a fresh AppIdentity store,
an OpenID Connect scheme on a fake provider) and talks to the front like a browser (an HTTP client that keeps the
cookies): Basic login, refresh and logout, a stolen token without its binding cookie, a wrong password, the Weak
login (refused by a Normal command), an OIDC login (start, provider, callback, refresh), the passkey ceremonies and the
self-service on the passkeys, the profile (the profile query, the linked accounts, the password), the Admin's user
management (the users of the demo workspace), and the scenarios of the Architecture page (here and there, later, a Critical command deferred by the Front and
refused by Auth3, the topology, the refused calls of the console). It needs the database created by the
AuthCenter's builder.

### The UI smoke test

[Front/Auth3.Front.Host/Clients/App/ui-smoke/ui-smoke.mjs](Front/Auth3.Front.Host/Clients/App/ui-smoke/ui-smoke.mjs) drives the
built Angular application in a headless Edge or Chrome (DevTools protocol, no dependency): the public page, the login
page, a wrong password, the Weak login (its hello is refused), the Basic login (the private page in the back-office
layout), the "Sign-in methods" tab of the profile (the password, the linked account, the registration of a named passkey
and its renaming), the Architecture page (a command dispatched to Auth3, a refused call of its console), the
user info box, a reload, the end of the Critical level (with `--critical-wait <seconds>`: a new login from the passkey
registration button, in a popup), the sign out, the passkey login and the deletion of the passkey. It takes a screenshot at each step (and on
failure).

- `yarn smoke` (in `Front/Auth3.Front.Host/Clients/App`) runs it against the running hosts (`--url`, default
  `http://localhost:5300`; `--oidc <Suffix>` also checks the button of an OpenID Connect scheme; the browser is found at
  its usual places, or `--browser` / `CK_BROWSER`).
- `the_Angular_application_passes_the_UI_smoke_test_Async` (Sample.Tests) runs it against the hosts of the tests. It is
  **ignored** when the application is not built (`yarn build`) or without Node or a browser. The screenshots are in
  `Tests/Sample.Tests/UISmoke`. It tests the built `dist`: rebuild the application after a change.
