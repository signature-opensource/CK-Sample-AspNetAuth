using CK.Core;

namespace CK.Sample.Auth3;

/// <summary>
/// The "Demo" configurable singleton of Auth3: what <see cref="DemoData"/> creates when the host starts.
/// <para>
/// A configurable singleton is a dependency-free configuration object that is its own configuration model: its public
/// properties with a setter are the keys of its section, the root key of its name in the App (in the "ckonf.json" and in
/// the host's configuration, its user-secrets included):
/// <code>
/// "Demo": { "AlbertPassword": "pass", "OidcScheme": "Google", "OidcSub": "&lt;the sub at the provider&gt;" }
/// </code>
/// The generated code creates it, sets its values and registers it before anyone gets it: <see cref="DemoData"/>
/// receives it configured. An unknown key or an invalid value fails the build (and the start of the host).
/// </para>
/// </summary>
[ConfigurableSingleton( "Demo" )]
public sealed class DemoConfiguration : IConfigurableSingletonAutoService
{
    /// <summary>
    /// Gets the password of the demo user "Albert" (Basic login). Without it, Albert has no password. It is a secret: its
    /// type says it (a plain value is accepted in the development configuration, a deployment writes a handle).
    /// </summary>
    public ConfigurationSecretValue? AlbertPassword { get; init; }

    /// <summary>
    /// Gets the scheme suffix (like "Google") of the OpenID Connect identity that Albert is bound to (with
    /// <see cref="OidcSub"/>): there is no automatic account creation or binding.
    /// </summary>
    public string? OidcScheme { get; init; }

    /// <summary>
    /// Gets the subject of the OpenID Connect identity of Albert at the provider of the <see cref="OidcScheme"/>.
    /// </summary>
    public string? OidcSub { get; init; }

    /// <summary>
    /// The scheme and the subject go together.
    /// </summary>
    /// <param name="context">The validation context.</param>
    public void Validate( IConfigurationValidationContext context )
    {
        if( string.IsNullOrEmpty( OidcScheme ) != string.IsNullOrEmpty( OidcSub ) )
        {
            context.Error( $"'{context.Path}:OidcScheme' and '{context.Path}:OidcSub' go together: both, or none." );
        }
    }
}
