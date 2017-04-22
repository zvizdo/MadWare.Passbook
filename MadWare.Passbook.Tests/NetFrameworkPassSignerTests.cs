#if NET46

using MadWare.Passbook.PassSigner;
using System;
using System.IO;
using System.Text;
using Xunit;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;

namespace MadWare.Passbook.Tests
{
    public class NetFrameworkPassSignerTests
    {
        [Fact]
        public void BasicSign()
        {
            var signer = new NetFrameworkPassSigner();
            byte[] testPass = Encoding.UTF8.GetBytes("{}");

            string path = AppDomain.CurrentDomain.BaseDirectory; //Assembly.GetExecutingAssembly().Location;
            var cwd = new DirectoryInfo(path).Parent.Parent.Parent;
            path = cwd.FullName;

            var pass = Helpers.LoadCertificateFromBytes(File.ReadAllBytes(path + "\\resources\\pass.com.YOUR_CERT_PASSWORD.p12"), "YOUR_CERT_PASSWORD");
            var apple = Helpers.LoadCertificateFromBytes(File.ReadAllBytes(path + "\\resources\\AppleWWDRCA.cer"));


            var b = signer.Sign(testPass, pass, apple);

        }
    }
}

# endif
