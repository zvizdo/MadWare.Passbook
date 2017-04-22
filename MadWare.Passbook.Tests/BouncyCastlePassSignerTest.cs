#if NETCOREAPP1_0

using MadWare.Passbook.PassSigner;
using System;
using System.IO;
using System.Text;
using Xunit;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;

namespace MadWare.Passbook.Tests
{
    public class BouncyCastlePassSignerTest
    {
        [Fact]
        public void BasicSign()
        {
            var sigener = new BouncyCastlePassSiger();
            byte[] TEST = Encoding.UTF8.GetBytes("{}");
            
            string path = typeof(BouncyCastlePassSignerTest).GetTypeInfo().Assembly.Location;
            var cwd = new FileInfo(path);
            path = cwd.Directory.Parent.Parent.Parent.FullName;

            var pass = Helpers.LoadCertificateFromBytes(File.ReadAllBytes(path + "\\resources\\pass.com.YOUR_CERT_PASSWORD.p12"), "YOUR_CERT_PASSWORD");
            var apple = Helpers.LoadCertificateFromBytes(File.ReadAllBytes(path + "\\resources\\AppleWWDRCA.cer"));

            var b = sigener.Sign(TEST, pass, apple);

        }
    }
}

# endif
