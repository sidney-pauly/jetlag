using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Smartin.Jetlag_Server.Models;

public class JWTOptions
{
    public string PrivateKeyPath { get; set; } = "";
    public string Issuer { get; set; } = "";
    public string Audience { get; set; } = "";
    public string KeyId { get; set; } = "key-1";
} 

public class JWTService
{

    RSA? Cert { get; set; }


    object CertLock = new();

    SigningCredentials? Creds {get; set;}

    object CredsLock = new();

    IOptions<JWTOptions> Options { get; init; }

    JsonWebTokenHandler JWTHandler = new();

    public JWTService(IOptions<JWTOptions> options)
    {
        Options = options;
    }

    private RSA GetOrLoadCert()
    {
        if (Cert == null)
        {
            lock (CertLock)
            {
                if (Cert == null)
                {
                    Cert = RSA.Create();   
                    Cert.ImportFromPem(File.ReadAllText(Options.Value.PrivateKeyPath));
                }
            }
        }

        return Cert;
    }

    private SigningCredentials GetOrLoadSigningCreds()
    {
        if (Creds == null)
        {
            lock (CredsLock)
            {
                if (Creds == null)
                {
                    var key = new RsaSecurityKey(GetOrLoadCert()) { KeyId = Options.Value.KeyId };
                    Creds = new SigningCredentials(key, SecurityAlgorithms.RsaSha256);
                }
            }
        }

        return Creds;
    }

    public string CreateJWTToken(UserModel user)
    {

        string jwt = JWTHandler.CreateToken(new SecurityTokenDescriptor
        {
            Issuer = "https://myserver",
            Audience = "my-client",
            Subject = new System.Security.Claims.ClaimsIdentity(new[]
            {
                new System.Security.Claims.Claim("name", user.DisplayName),
                new System.Security.Claims.Claim("email", user.Email),
            }),
            Expires = DateTime.UtcNow.AddHours(1),
            SigningCredentials = GetOrLoadSigningCreds(),
        });

        return jwt;
    }

}